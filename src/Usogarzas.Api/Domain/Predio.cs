namespace Usogarzas.Api.Domain;

public sealed class Predio
{
    public string Codigo { get; private set; } = null!;
    public string UsuarioId { get; private set; } = null!;
    public string LateralCodigo { get; private set; } = null!;
    public Tramo Tramo { get; private set; }
    public decimal AreaHa { get; private set; }
    public int CaudalMaxLps { get; private set; }
    public decimal AsignacionMensualM3 { get; private set; }

    private Predio()
    {
        // Para EF Core.
    }

    public Predio(
        string codigo,
        string usuarioId,
        string lateralCodigo,
        Tramo tramo,
        decimal areaHa,
        int caudalMaxLps,
        decimal asignacionMensualM3)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(codigo);
        ArgumentException.ThrowIfNullOrWhiteSpace(usuarioId);
        ArgumentException.ThrowIfNullOrWhiteSpace(lateralCodigo);
        ArgumentOutOfRangeException.ThrowIfLessThan(caudalMaxLps, ReglasTurno.CaudalMinimoLps);
        ArgumentOutOfRangeException.ThrowIfNegative(asignacionMensualM3);

        Codigo = codigo;
        UsuarioId = usuarioId;
        LateralCodigo = lateralCodigo;
        Tramo = tramo;
        AreaHa = areaHa;
        CaudalMaxLps = caudalMaxLps;
        AsignacionMensualM3 = asignacionMensualM3;
    }

    public bool PerteneceA(string usuarioId) => string.Equals(UsuarioId, usuarioId, StringComparison.Ordinal);
}
