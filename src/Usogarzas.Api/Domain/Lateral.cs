namespace Usogarzas.Api.Domain;

/// <summary>
/// Canal lateral con su capacidad en la toma y el factor de conducción de cada tramo.
/// Se carga desde configuración; no se persiste.
/// </summary>
public sealed record Lateral(string Codigo, decimal CapacidadLps, IReadOnlyDictionary<Tramo, decimal> Factores)
{
    public decimal FactorDe(Tramo tramo) =>
        Factores.TryGetValue(tramo, out var factor)
            ? factor
            : throw new InvalidOperationException($"El lateral {Codigo} no tiene factor para el tramo {tramo}.");

    /// <summary>Caudal que el lateral debe tomar para entregar <paramref name="caudalCompuertaLps"/> en la compuerta.</summary>
    public decimal CaudalEnToma(Tramo tramo, int caudalCompuertaLps) => caudalCompuertaLps * FactorDe(tramo);
}
