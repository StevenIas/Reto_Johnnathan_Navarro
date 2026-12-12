using Usogarzas.Api.Domain;

namespace Usogarzas.Api.Common.Configuracion;

/// <summary>Sección "Laterales" de configuración: código del lateral → capacidad y factores por tramo.</summary>
public sealed class LateralesOptions : Dictionary<string, LateralOptions>
{
    public const string Seccion = "Laterales";
}

public sealed class LateralOptions
{
    public decimal CapacidadLps { get; init; }
    public Dictionary<Tramo, decimal> Factores { get; init; } = [];
}
