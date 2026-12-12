namespace Usogarzas.Api.Tests.Common;

/// <summary>Reloj controlable para pruebas (evita depender de Microsoft.Extensions.TimeProvider.Testing).</summary>
public sealed class RelojFijo(DateTimeOffset ahora) : TimeProvider
{
    public DateTimeOffset Ahora { get; set; } = ahora;

    public override DateTimeOffset GetUtcNow() => Ahora.ToUniversalTime();
}
