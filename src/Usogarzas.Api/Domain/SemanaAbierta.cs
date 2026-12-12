namespace Usogarzas.Api.Domain;

/// <summary>
/// Semana que recibe solicitudes: el lunes a las 06:00 se abre la semana siguiente
/// (lunes 00:00 a domingo 24:00) y se cierra el domingo anterior a las 18:00.
/// </summary>
public sealed record SemanaAbierta(DateTimeOffset Inicio, DateTimeOffset Fin, DateTimeOffset Cierre)
{
    public static readonly TimeSpan HoraApertura = TimeSpan.FromHours(6);
    public static readonly TimeSpan HoraCierre = TimeSpan.FromHours(18);

    /// <summary>Semana abierta en <paramref name="ahora"/>, o null si no hay ninguna recibiendo solicitudes.</summary>
    public static SemanaAbierta? Vigente(DateTimeOffset ahora, TimeZoneInfo zona)
    {
        var local = Calendario.ALocal(ahora, zona).DateTime;
        var diasDesdeLunes = ((int)local.DayOfWeek + 6) % 7;
        var apertura = local.Date.AddDays(-diasDesdeLunes).Add(HoraApertura);
        if (local < apertura)
        {
            apertura = apertura.AddDays(-7);
        }

        var inicioSemana = apertura.Date.AddDays(7);
        var cierre = inicioSemana.AddDays(-1).Add(HoraCierre);
        if (local >= cierre)
        {
            return null;
        }

        return new SemanaAbierta(
            Calendario.DesdeHoraLocal(inicioSemana, zona),
            Calendario.DesdeHoraLocal(inicioSemana.AddDays(7), zona),
            Calendario.DesdeHoraLocal(cierre, zona));
    }

    public bool Contiene(DateTimeOffset instante) => instante >= Inicio && instante < Fin;

    public bool Contiene(DateTimeOffset inicio, DateTimeOffset fin) => inicio >= Inicio && fin <= Fin;
}
