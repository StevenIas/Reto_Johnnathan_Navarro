using Microsoft.Extensions.Options;
using Usogarzas.Api.Domain;

namespace Usogarzas.Api.Common.Configuracion;

public interface ICatalogoLaterales
{
    Lateral Obtener(string codigo);
}

public sealed class CatalogoLaterales(IOptions<LateralesOptions> options) : ICatalogoLaterales
{
    private readonly IReadOnlyDictionary<string, Lateral> _laterales = options.Value.ToDictionary(
        kv => kv.Key,
        kv => new Lateral(kv.Key, kv.Value.CapacidadLps, kv.Value.Factores),
        StringComparer.Ordinal);

    public Lateral Obtener(string codigo) =>
        _laterales.TryGetValue(codigo, out var lateral)
            ? lateral
            : throw new InvalidOperationException($"El lateral {codigo} no está configurado.");
}
