namespace Usogarzas.Api.Domain;

/// <summary>
/// Operaciones de fecha en la zona horaria de negocio (America/Bogota).
/// Las fechas se guardan en UTC; los días, meses y semanas se cortan en hora local.
/// </summary>
public static class Calendario
{
    public static DateTimeOffset ALocal(DateTimeOffset instante, TimeZoneInfo zona) =>
        TimeZoneInfo.ConvertTime(instante, zona);

    public static bool EsHoraEnPunto(DateTimeOffset instante, TimeZoneInfo zona) =>
        ALocal(instante, zona).Ticks % TimeSpan.TicksPerHour == 0;

    public static DateOnly FechaLocal(DateTimeOffset instante, TimeZoneInfo zona) =>
        DateOnly.FromDateTime(ALocal(instante, zona).DateTime);

    /// <summary>Convierte una hora de reloj local (sin zona) en un instante con el offset de la zona.</summary>
    public static DateTimeOffset DesdeHoraLocal(DateTime horaLocal, TimeZoneInfo zona)
    {
        var sinZona = DateTime.SpecifyKind(horaLocal, DateTimeKind.Unspecified);
        return new DateTimeOffset(sinZona, zona.GetUtcOffset(sinZona));
    }

    public static (DateTimeOffset Inicio, DateTimeOffset Fin) Dia(DateOnly fecha, TimeZoneInfo zona) =>
        (DesdeHoraLocal(fecha.ToDateTime(TimeOnly.MinValue), zona),
         DesdeHoraLocal(fecha.AddDays(1).ToDateTime(TimeOnly.MinValue), zona));

    public static (DateTimeOffset Inicio, DateTimeOffset Fin) Mes(int anio, int mes, TimeZoneInfo zona)
    {
        var primerDia = new DateTime(anio, mes, 1);
        return (DesdeHoraLocal(primerDia, zona), DesdeHoraLocal(primerDia.AddMonths(1), zona));
    }

    /// <summary>Meses calendario (en hora local) que toca el intervalo [inicio, fin).</summary>
    public static IReadOnlyList<(DateTimeOffset Inicio, DateTimeOffset Fin)> MesesQueToca(
        DateTimeOffset inicio, DateTimeOffset fin, TimeZoneInfo zona)
    {
        var local = ALocal(inicio, zona);
        var meses = new List<(DateTimeOffset, DateTimeOffset)>();
        var mes = Mes(local.Year, local.Month, zona);
        while (mes.Inicio < fin)
        {
            meses.Add(mes);
            var siguiente = ALocal(mes.Fin, zona);
            mes = Mes(siguiente.Year, siguiente.Month, zona);
        }

        return meses;
    }
}
