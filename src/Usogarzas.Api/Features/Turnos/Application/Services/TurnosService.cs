using System.Globalization;
using FluentValidation;
using Usogarzas.Api.Common.Configuracion;
using Usogarzas.Api.Common.Errors;
using Usogarzas.Api.Common.Tiempo;
using Usogarzas.Api.Domain;
using Usogarzas.Api.Features.Turnos.Application.DTOs;
using Usogarzas.Api.Features.Turnos.Application.Interfaces;
using Usogarzas.Api.Features.Turnos.Infrastructure.Repositories.Interfaces;

namespace Usogarzas.Api.Features.Turnos.Application.Services;

/// <summary>
/// Casos de uso de turnos. Orden de comprobación:
/// 400 reglas fijas → 403 propiedad del predio → 400 reglas con datos del predio
/// → 409 SOLAPE_PREDIO → CUOTA → CAPACIDAD.
/// Comprobar la propiedad antes de usar datos del predio evita revelar datos de predios ajenos.
/// </summary>
public sealed class TurnosService(
    ITurnosRepository repositorio,
    IValidator<SolicitarTurnoRequest> validador,
    ICatalogoLaterales laterales,
    ZonaNegocio zona,
    TimeProvider reloj) : ITurnosService
{
    private const string EstadoProgramado = "PROGRAMADO";
    private static readonly CultureInfo Cultura = CultureInfo.GetCultureInfo("es-CO");

    public async Task<ResultadoSolicitud> SolicitarAsync(
        string usuarioId, SolicitarTurnoRequest request, CancellationToken ct)
    {
        var validacion = await validador.ValidateAsync(request, ct);
        if (!validacion.IsValid)
        {
            return new ResultadoSolicitud.Invalido(
                validacion.Errors.Select(e => new ErrorCampo(e.PropertyName, e.ErrorMessage)).ToList());
        }

        var predio = await repositorio.ObtenerPredioAsync(request.Predio!, ct);
        if (predio is null || !predio.PerteneceA(usuarioId))
        {
            return new ResultadoSolicitud.Prohibido();
        }

        var inicio = request.Inicio!.Value.ToUniversalTime();
        var horas = request.Horas!.Value;
        var caudal = request.CaudalLps!.Value;
        var fin = inicio.AddHours(horas);
        var ahora = reloj.GetUtcNow();

        var errores = ValidarContraPredioYSemana(predio, inicio, fin, caudal, ahora);
        if (errores.Count > 0)
        {
            return new ResultadoSolicitud.Invalido(errores);
        }

        var lateral = laterales.Obtener(predio.LateralCodigo);
        var candidato = Turno.Programar(Guid.CreateVersion7(), predio, lateral, inicio, horas, caudal, ahora);

        return await repositorio.EjecutarSerializadoAsync(
            token => ProgramarSiCabeAsync(predio, lateral, candidato, ahora, token), ct);
    }

    public async Task<ResultadoDisponibilidad> ConsultarDisponibilidadAsync(
        string usuarioId, string predioCodigo, string? fecha, CancellationToken ct)
    {
        // Formato exacto: "01-12-2026" no debe aceptarse en silencio como 12 de enero.
        if (!DateOnly.TryParseExact(fecha, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dia))
        {
            return new ResultadoDisponibilidad.Invalido([new ErrorCampo("fecha", "La fecha debe tener el formato AAAA-MM-DD.")]);
        }

        var predio = await repositorio.ObtenerPredioAsync(predioCodigo, ct);
        if (predio is null || !predio.PerteneceA(usuarioId))
        {
            return new ResultadoDisponibilidad.Prohibido();
        }

        var lateral = laterales.Obtener(predio.LateralCodigo);
        var disponibilidad = await CalcularDisponibilidadAsync(predio, lateral, dia, reloj.GetUtcNow(), ct);
        return new ResultadoDisponibilidad.Encontrada(disponibilidad);
    }

    private List<ErrorCampo> ValidarContraPredioYSemana(
        Predio predio, DateTimeOffset inicio, DateTimeOffset fin, int caudal, DateTimeOffset ahora)
    {
        var errores = new List<ErrorCampo>();

        if (caudal > predio.CaudalMaxLps)
        {
            errores.Add(new ErrorCampo("caudal_lps",
                $"El caudal máximo de la compuerta del predio es {predio.CaudalMaxLps} L/s."));
        }

        var semana = SemanaAbierta.Vigente(ahora, zona.Zona);
        if (semana is null)
        {
            errores.Add(new ErrorCampo("inicio", "No hay una semana abierta para solicitar turnos."));
        }
        else if (!semana.Contiene(inicio))
        {
            errores.Add(new ErrorCampo("inicio",
                $"El turno debe empezar dentro de la semana abierta ({DescribirSemana(semana)})."));
        }
        else if (fin > semana.Fin)
        {
            errores.Add(new ErrorCampo("horas",
                $"El turno debe terminar dentro de la semana abierta ({DescribirSemana(semana)})."));
        }

        return errores;
    }

    private async Task<ResultadoSolicitud> ProgramarSiCabeAsync(
        Predio predio, Lateral lateral, Turno candidato, DateTimeOffset ahora, CancellationToken ct)
    {
        var meses = Calendario.MesesQueToca(candidato.Inicio, candidato.Fin, zona.Zona);
        var turnosPredio = await repositorio.TurnosDelPredioAsync(predio.Codigo, meses[0].Inicio, meses[^1].Fin, ct);

        // Reintento de la misma solicitud (red 3G): devolver el turno ya programado en vez de un falso SOLAPE_PREDIO.
        var existente = turnosPredio.FirstOrDefault(t => t.EsIgualA(candidato.Inicio, candidato.Fin, candidato.CaudalLps));
        if (existente is not null)
        {
            return new ResultadoSolicitud.Programado(Mapear(existente));
        }

        var solapado = turnosPredio.FirstOrDefault(t => t.SeCruzaCon(candidato.Inicio, candidato.Fin));
        if (solapado is not null)
        {
            return await RechazarAsync(MotivoRechazo.SolapePredio,
                $"El predio ya tiene un turno de {Hora(solapado.Inicio)} a {Hora(solapado.Fin)} que se cruza con esta solicitud.",
                predio, lateral, candidato, ahora, ct);
        }

        foreach (var (inicioMes, finMes) in meses)
        {
            var disponible = Cuota.VolumenDisponible(predio, turnosPredio, inicioMes, finMes);
            var solicitado = candidato.VolumenEntre(inicioMes, finMes);
            if (solicitado > disponible)
            {
                return await RechazarAsync(MotivoRechazo.Cuota,
                    $"La solicitud necesita {M3(solicitado)} m³ y al predio le quedan {M3(Math.Max(disponible, 0))} m³ " +
                    $"de su asignación de {NombreMes(inicioMes)}.",
                    predio, lateral, candidato, ahora, ct);
            }
        }

        var turnosLateral = await repositorio.TurnosDelLateralAsync(lateral.Codigo, candidato.Inicio, candidato.Fin, ct);
        var horaExcedida = CalculadoraCarga.PrimeraHoraExcedida(
            turnosLateral, candidato.Inicio, candidato.Fin, candidato.CaudalTomaLps, lateral.CapacidadLps);
        if (horaExcedida is { } hora)
        {
            return await RechazarAsync(MotivoRechazo.Capacidad,
                $"El lateral no tiene caudal suficiente para {candidato.CaudalLps} L/s a las {Hora(hora)}. " +
                "Revise la disponibilidad y ajuste el caudal o el horario.",
                predio, lateral, candidato, ahora, ct);
        }

        await repositorio.AgregarAsync(candidato, ct);
        return new ResultadoSolicitud.Programado(Mapear(candidato));
    }

    private async Task<ResultadoSolicitud> RechazarAsync(
        string motivo, string mensaje, Predio predio, Lateral lateral, Turno candidato, DateTimeOffset ahora, CancellationToken ct)
    {
        var diaInicio = Calendario.FechaLocal(candidato.Inicio, zona.Zona);
        var disponibilidad = await CalcularDisponibilidadAsync(predio, lateral, diaInicio, ahora, ct);
        return new ResultadoSolicitud.Rechazado(motivo, mensaje, disponibilidad);
    }

    private async Task<DisponibilidadResponse> CalcularDisponibilidadAsync(
        Predio predio, Lateral lateral, DateOnly fecha, DateTimeOffset ahora, CancellationToken ct)
    {
        var (inicioDia, finDia) = Calendario.Dia(fecha, zona.Zona);
        var (inicioMes, finMes) = Calendario.Mes(fecha.Year, fecha.Month, zona.Zona);

        var turnosLateralDia = await repositorio.TurnosDelLateralAsync(lateral.Codigo, inicioDia, finDia, ct);
        var turnosPredioMes = await repositorio.TurnosDelPredioAsync(predio.Codigo, inicioMes, finMes, ct);

        var semana = SemanaAbierta.Vigente(ahora, zona.Zona);
        var franjas = CalculadoraCarga
            .FranjasDelDia(inicioDia, lateral, predio, turnosLateralDia, semana)
            .Select(f => new FranjaResponse(Hora(f.Hora), f.CaudalLibreLps))
            .ToList();

        var misTurnos = turnosPredioMes
            .Where(t => t.SeCruzaCon(inicioDia, finDia))
            .Select(Mapear)
            .ToList();

        return new DisponibilidadResponse(
            predio.Codigo,
            lateral.Codigo,
            fecha,
            zona.ALocal(ahora),
            franjas,
            misTurnos,
            Cuota.VolumenDisponible(predio, turnosPredioMes, inicioMes, finMes));
    }

    private TurnoResponse Mapear(Turno turno) => new(
        turno.Id.ToString(),
        turno.PredioCodigo,
        zona.ALocal(turno.Inicio),
        zona.ALocal(turno.Fin),
        turno.CaudalLps,
        turno.VolumenM3,
        EstadoProgramado,
        zona.ALocal(turno.RegistradoEn));

    private string Hora(DateTimeOffset instante) =>
        zona.ALocal(instante).ToString("HH:mm", CultureInfo.InvariantCulture);

    private string DescribirSemana(SemanaAbierta semana) =>
        $"del {zona.ALocal(semana.Inicio).ToString("d 'de' MMMM", Cultura)} " +
        $"al {zona.ALocal(semana.Fin.AddDays(-1)).ToString("d 'de' MMMM", Cultura)}";

    private string NombreMes(DateTimeOffset inicioMes) =>
        zona.ALocal(inicioMes).ToString("MMMM", Cultura);

    private static string M3(decimal valor) => valor.ToString("0.##", Cultura);
}
