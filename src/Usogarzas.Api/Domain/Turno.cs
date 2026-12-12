namespace Usogarzas.Api.Domain;

public enum EstadoTurno
{
    Programado,
}

/// <summary>
/// Turno de riego: horas completas en las que la compuerta del predio entrega un caudal constante.
/// Intervalo semiabierto [Inicio, Fin): a la hora de fin ya no lleva agua.
/// Inmutable: un turno programado no se modifica ni se elimina (trazabilidad).
/// </summary>
public sealed class Turno
{
    public Guid Id { get; private set; }
    public string PredioCodigo { get; private set; } = null!;
    public string LateralCodigo { get; private set; } = null!;
    public DateTimeOffset Inicio { get; private set; }
    public DateTimeOffset Fin { get; private set; }
    public int CaudalLps { get; private set; }

    /// <summary>Caudal que el turno ocupa en la toma (caudal × factor del tramo), fijado al programarlo.</summary>
    public decimal CaudalTomaLps { get; private set; }

    public decimal VolumenM3 { get; private set; }
    public EstadoTurno Estado { get; private set; }
    public DateTimeOffset RegistradoEn { get; private set; }

    private Turno()
    {
        // Para EF Core.
    }

    public static Turno Programar(
        Guid id,
        Predio predio,
        Lateral lateral,
        DateTimeOffset inicio,
        int horas,
        int caudalLps,
        DateTimeOffset registradoEn)
    {
        ArgumentNullException.ThrowIfNull(predio);
        ArgumentNullException.ThrowIfNull(lateral);
        ArgumentOutOfRangeException.ThrowIfLessThan(horas, ReglasTurno.HorasMinimas);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(horas, ReglasTurno.HorasMaximas);
        ArgumentOutOfRangeException.ThrowIfLessThan(caudalLps, ReglasTurno.CaudalMinimoLps);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(caudalLps, predio.CaudalMaxLps);
        if (inicio.UtcTicks % TimeSpan.TicksPerHour != 0)
        {
            throw new ArgumentException("El inicio debe ser una hora en punto.", nameof(inicio));
        }
        if (predio.LateralCodigo != lateral.Codigo)
        {
            throw new ArgumentException("El predio no pertenece al lateral indicado.", nameof(lateral));
        }

        var inicioUtc = inicio.ToUniversalTime();
        return new Turno
        {
            Id = id,
            PredioCodigo = predio.Codigo,
            LateralCodigo = lateral.Codigo,
            Inicio = inicioUtc,
            Fin = inicioUtc.AddHours(horas),
            CaudalLps = caudalLps,
            CaudalTomaLps = lateral.CaudalEnToma(predio.Tramo, caudalLps),
            VolumenM3 = Volumen.Calcular(caudalLps, horas),
            Estado = EstadoTurno.Programado,
            RegistradoEn = registradoEn.ToUniversalTime(),
        };
    }

    public bool SeCruzaCon(DateTimeOffset inicio, DateTimeOffset fin) => Inicio < fin && inicio < Fin;

    public bool EsIgualA(DateTimeOffset inicio, DateTimeOffset fin, int caudalLps) =>
        Inicio == inicio && Fin == fin && CaudalLps == caudalLps;

    /// <summary>Volumen entregado dentro de [inicio, fin); sirve para prorratear entre meses.</summary>
    public decimal VolumenEntre(DateTimeOffset inicio, DateTimeOffset fin)
    {
        var desde = Inicio > inicio ? Inicio : inicio;
        var hasta = Fin < fin ? Fin : fin;
        if (hasta <= desde)
        {
            return 0m;
        }

        var horas = (decimal)(hasta - desde).Ticks / TimeSpan.TicksPerHour;
        return Volumen.Calcular(CaudalLps, horas);
    }
}
