namespace Usogarzas.Api.Domain;

/// <summary>
/// Límites del contrato de un turno. Los usan el validador de entrada y las invariantes de <see cref="Turno"/>.
/// </summary>
public static class ReglasTurno
{
    public const int HorasMinimas = 1;
    public const int HorasMaximas = 24;
    public const int CaudalMinimoLps = 20;

    /// <summary>m³ por cada L/s sostenido durante una hora (3.600 s / 1.000 L).</summary>
    public const decimal M3PorLpsHora = 3.6m;

    public static readonly TimeSpan DuracionMaxima = TimeSpan.FromHours(HorasMaximas);
}
