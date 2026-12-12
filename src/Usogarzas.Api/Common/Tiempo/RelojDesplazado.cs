namespace Usogarzas.Api.Common.Tiempo;

/// <summary>
/// Reloj para demos: arranca en <paramref name="inicioSimulado"/> y avanza al ritmo real.
/// Solo se usa si Negocio:AhoraSimulado está configurado (appsettings.Development.json).
/// </summary>
public sealed class RelojDesplazado(DateTimeOffset inicioSimulado) : TimeProvider
{
    private readonly DateTimeOffset _arranqueReal = System.GetUtcNow();

    public override DateTimeOffset GetUtcNow() =>
        inicioSimulado.ToUniversalTime() + (System.GetUtcNow() - _arranqueReal);
}
