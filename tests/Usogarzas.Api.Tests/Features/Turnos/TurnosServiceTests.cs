using Microsoft.Extensions.Options;
using NSubstitute;
using Usogarzas.Api.Common.Configuracion;
using Usogarzas.Api.Common.Tiempo;
using Usogarzas.Api.Domain;
using Usogarzas.Api.Features.Turnos.Application.DTOs;
using Usogarzas.Api.Features.Turnos.Application.Services;
using Usogarzas.Api.Features.Turnos.Infrastructure.Repositories.Interfaces;
using Usogarzas.Api.Features.Turnos.Validators;
using Usogarzas.Api.Tests.Common;

namespace Usogarzas.Api.Tests.Features.Turnos;

public sealed class TurnosServiceTests
{
    private readonly ITurnosRepository _repositorio = Substitute.For<ITurnosRepository>();
    private readonly RelojFijo _reloj = new(Datos.Apertura);
    private readonly TurnosService _servicio;

    public TurnosServiceTests()
    {
        var zona = new ZonaNegocio(Datos.ZonaBogota);
        var opciones = new LateralesOptions
        {
            ["L-07"] = new LateralOptions { CapacidadLps = 300m, Factores = new(Datos.L07.Factores) },
        };
        _servicio = new TurnosService(
            _repositorio,
            new SolicitarTurnoRequestValidator(zona),
            new CatalogoLaterales(Options.Create(opciones)),
            zona,
            _reloj);

        // La transacción serializada solo ejecuta la operación.
        _repositorio
            .EjecutarSerializadoAsync(Arg.Any<Func<CancellationToken, Task<ResultadoSolicitud>>>(), Arg.Any<CancellationToken>())
            .Returns(llamada => llamada.Arg<Func<CancellationToken, Task<ResultadoSolicitud>>>()(CancellationToken.None));
        _repositorio
            .TurnosDelLateralAsync(default!, default, default, default)
            .ReturnsForAnyArgs(Datos.TurnosIniciales());
        _repositorio
            .TurnosDelPredioAsync(default!, default, default, default)
            .ReturnsForAnyArgs([]);
    }

    private static SolicitarTurnoRequest Solicitud(string predio = "GA-0714", int dia = 1, int hora = 8, int horas = 4, int caudal = 110) =>
        new(predio, Datos.Hora(dia, hora), horas, caudal);

    private void ConPredio(Predio predio) =>
        _repositorio.ObtenerPredioAsync(predio.Codigo, Arg.Any<CancellationToken>()).Returns(predio);

    [Fact]
    public async Task SolicitarAsync_PredioDeOtroUsuario_DevuelveProhibido()
    {
        // Arrange
        ConPredio(Datos.GA0716);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-12", Solicitud("GA-0716"), CancellationToken.None);

        // Assert
        resultado.ShouldBeOfType<ResultadoSolicitud.Prohibido>();
        await _repositorio.DidNotReceiveWithAnyArgs().AgregarAsync(default!, default);
    }

    [Fact]
    public async Task SolicitarAsync_PredioInexistente_DevuelveProhibido()
    {
        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud("GA-9999"), CancellationToken.None);

        resultado.ShouldBeOfType<ResultadoSolicitud.Prohibido>();
    }

    [Fact]
    public async Task SolicitarAsync_CaudalMayorAlDeLaCompuerta_DevuelveInvalidoEnCaudal()
    {
        // Arrange
        ConPredio(Datos.GA0714);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud(caudal: 121), CancellationToken.None);

        // Assert
        var invalido = resultado.ShouldBeOfType<ResultadoSolicitud.Invalido>();
        invalido.Errores.ShouldHaveSingleItem().Campo.ShouldBe("caudal_lps");
    }

    [Fact]
    public async Task SolicitarAsync_ErrorDeFormatoEnPredioAjeno_ValidaAntesDeComprobarPropiedad()
    {
        // Arrange: horas fuera de rango → 400 sin consultar el predio.
        var solicitud = Solicitud("GA-0716", horas: 25);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-12", solicitud, CancellationToken.None);

        // Assert
        resultado.ShouldBeOfType<ResultadoSolicitud.Invalido>().Errores.ShouldHaveSingleItem().Campo.ShouldBe("horas");
        await _repositorio.DidNotReceiveWithAnyArgs().ObtenerPredioAsync(default!, default);
    }

    [Fact]
    public async Task SolicitarAsync_InicioFueraDeLaSemanaAbierta_DevuelveInvalidoEnInicio()
    {
        ConPredio(Datos.GA0714);

        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud(dia: 7, hora: 0, horas: 1), CancellationToken.None);

        resultado.ShouldBeOfType<ResultadoSolicitud.Invalido>().Errores.ShouldHaveSingleItem().Campo.ShouldBe("inicio");
    }

    [Fact]
    public async Task SolicitarAsync_TurnoQueTerminaDespuesDeLaSemana_DevuelveInvalidoEnHoras()
    {
        ConPredio(Datos.GA0714);

        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud(dia: 6, hora: 20, horas: 5, caudal: 50), CancellationToken.None);

        resultado.ShouldBeOfType<ResultadoSolicitud.Invalido>().Errores.ShouldHaveSingleItem().Campo.ShouldBe("horas");
    }

    [Fact]
    public async Task SolicitarAsync_SemanaCerrada_DevuelveInvalidoEnInicio()
    {
        // Arrange: domingo 29 de noviembre a las 18:00.
        ConPredio(Datos.GA0714);
        _reloj.Ahora = Datos.Hora(29, 18, mes: 11);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud(), CancellationToken.None);

        // Assert
        resultado.ShouldBeOfType<ResultadoSolicitud.Invalido>().Errores.ShouldHaveSingleItem().Campo.ShouldBe("inicio");
    }

    [Fact]
    public async Task SolicitarAsync_CabeEnTodo_ProgramaYGuarda()
    {
        ConPredio(Datos.GA0714);

        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud(), CancellationToken.None);

        var programado = resultado.ShouldBeOfType<ResultadoSolicitud.Programado>();
        programado.Turno.VolumenM3.ShouldBe(1584m);
        programado.Turno.Inicio.Offset.ShouldBe(Datos.Bogota);
        await _repositorio.Received(1).AgregarAsync(Arg.Any<Turno>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task SolicitarAsync_ReintentoDeUnTurnoYaProgramado_DevuelveElMismoSinDuplicar()
    {
        // Arrange
        ConPredio(Datos.GA0714);
        var existente = Datos.Turno(Datos.GA0714, Datos.Hora(1, 8), 4, 110);
        _repositorio.TurnosDelPredioAsync(default!, default, default, default).ReturnsForAnyArgs([existente]);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud(), CancellationToken.None);

        // Assert
        resultado.ShouldBeOfType<ResultadoSolicitud.Programado>().Turno.Id.ShouldBe(existente.Id.ToString());
        await _repositorio.DidNotReceiveWithAnyArgs().AgregarAsync(default!, default);
    }

    [Fact]
    public async Task SolicitarAsync_SeCruzaConOtroTurnoDelPredio_RechazaPorSolape()
    {
        // Arrange
        ConPredio(Datos.GA0714);
        var existente = Datos.Turno(Datos.GA0714, Datos.Hora(1, 10), 2, 50);
        _repositorio.TurnosDelPredioAsync(default!, default, default, default).ReturnsForAnyArgs([existente]);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-52", Solicitud(), CancellationToken.None);

        // Assert
        var rechazo = resultado.ShouldBeOfType<ResultadoSolicitud.Rechazado>();
        rechazo.Motivo.ShouldBe(MotivoRechazo.SolapePredio);
        rechazo.Disponibilidad.Fecha.ShouldBe(new DateOnly(2026, 12, 1));
        await _repositorio.DidNotReceiveWithAnyArgs().AgregarAsync(default!, default);
    }

    [Fact]
    public async Task SolicitarAsync_VolumenIgualAlDisponible_LoPrograma()
    {
        // Arrange: GA-0711 tiene 720 m³ libres en diciembre; 50 L/s × 4 h × 3,6 = 720.
        ConPredio(Datos.GA0711);
        var turnosPredio = Datos.TurnosIniciales().Where(t => t.PredioCodigo == "GA-0711").ToList();
        _repositorio.TurnosDelPredioAsync(default!, default, default, default).ReturnsForAnyArgs(turnosPredio);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-44", Solicitud("GA-0711", dia: 2, hora: 8, horas: 4, caudal: 50), CancellationToken.None);

        // Assert
        resultado.ShouldBeOfType<ResultadoSolicitud.Programado>();
    }

    [Fact]
    public async Task SolicitarAsync_VolumenUnM3PorEncimaDelDisponible_RechazaPorCuota()
    {
        // Arrange: 720 + 1 hora de 20 L/s (72 m³) supera lo disponible.
        ConPredio(Datos.GA0711);
        var turnosPredio = Datos.TurnosIniciales().Where(t => t.PredioCodigo == "GA-0711").ToList();
        turnosPredio.Add(Datos.Turno(Datos.GA0711, Datos.Hora(2, 1), 1, 20));
        _repositorio.TurnosDelPredioAsync(default!, default, default, default).ReturnsForAnyArgs(turnosPredio);

        // Act
        var resultado = await _servicio.SolicitarAsync("U-44", Solicitud("GA-0711", dia: 2, hora: 8, horas: 4, caudal: 50), CancellationToken.None);

        // Assert
        resultado.ShouldBeOfType<ResultadoSolicitud.Rechazado>().Motivo.ShouldBe(MotivoRechazo.Cuota);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("01-12-2026")]
    [InlineData("2026-13-01")]
    [InlineData("2026-12-1")]
    public async Task ConsultarDisponibilidadAsync_FechaAusenteOMalFormada_DevuelveInvalidoEnFecha(string? fecha)
    {
        var resultado = await _servicio.ConsultarDisponibilidadAsync("U-52", "GA-0714", fecha, CancellationToken.None);

        resultado.ShouldBeOfType<ResultadoDisponibilidad.Invalido>().Errores.ShouldHaveSingleItem().Campo.ShouldBe("fecha");
        await _repositorio.DidNotReceiveWithAnyArgs().ObtenerPredioAsync(default!, default);
    }

    [Fact]
    public async Task ConsultarDisponibilidadAsync_PredioDeOtroUsuario_DevuelveProhibido()
    {
        ConPredio(Datos.GA0716);

        var resultado = await _servicio.ConsultarDisponibilidadAsync("U-12", "GA-0716", "2026-12-01", CancellationToken.None);

        resultado.ShouldBeOfType<ResultadoDisponibilidad.Prohibido>();
    }
}
