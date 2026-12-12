namespace Usogarzas.Api.Domain;

public static class Volumen
{
    /// <summary>Volumen en la compuerta: caudal (L/s) × horas × 3,6 = m³.</summary>
    public static decimal Calcular(int caudalLps, decimal horas) => caudalLps * horas * ReglasTurno.M3PorLpsHora;
}
