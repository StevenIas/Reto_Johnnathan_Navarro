using Microsoft.Net.Http.Headers;

namespace Usogarzas.Api.Common.Sesion;

/// <summary>
/// SIMULACIÓN, sin autenticación: toma el valor de "Authorization: Bearer &lt;usuario&gt;" como código
/// de usuario (ej. "Bearer U-52") sin validarlo. Se reemplaza por la identidad corporativa
/// leyendo el claim del usuario del token validado; el resto del código depende solo de <see cref="ISesionUsuario"/>.
/// </summary>
public sealed class SesionDesdeEncabezado(IHttpContextAccessor accessor) : ISesionUsuario
{
    private const string Esquema = "Bearer ";
    private const int LongitudMaxima = 20;

    public string? UsuarioId
    {
        get
        {
            var valor = accessor.HttpContext?.Request.Headers[HeaderNames.Authorization].ToString();
            if (string.IsNullOrEmpty(valor) || !valor.StartsWith(Esquema, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            var usuario = valor[Esquema.Length..].Trim();
            return usuario.Length is > 0 and <= LongitudMaxima ? usuario : null;
        }
    }
}
