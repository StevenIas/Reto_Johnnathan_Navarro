namespace Usogarzas.Api.Common.Sesion;

/// <summary>Usuario de la sesión actual; null si la petición no trae sesión.</summary>
public interface ISesionUsuario
{
    string? UsuarioId { get; }
}
