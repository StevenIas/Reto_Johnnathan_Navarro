namespace Usogarzas.Api.Common.Tiempo;

/// <summary>Zona horaria de negocio (Negocio:ZonaHoraria, por defecto America/Bogota).</summary>
public sealed class ZonaNegocio(TimeZoneInfo zona)
{
    public TimeZoneInfo Zona { get; } = zona;

    public DateTimeOffset ALocal(DateTimeOffset instante) => TimeZoneInfo.ConvertTime(instante, Zona);
}
