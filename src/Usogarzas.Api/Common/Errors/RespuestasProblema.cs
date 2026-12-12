using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace Usogarzas.Api.Common.Errors;

/// <summary>
/// Respuestas de error en ProblemDetails (application/problem+json) con las extensiones
/// que pide el contrato: "errores" en 400 y "motivo"/"mensaje"/"disponibilidad" en 409.
/// </summary>
public static class RespuestasProblema
{
    private const string ProblemJson = "application/problem+json";

    public static ObjectResult Validacion(HttpContext httpContext, IEnumerable<ErrorCampo> errores) =>
        Crear(httpContext, StatusCodes.Status400BadRequest, "Solicitud no válida",
            "Corrija los campos indicados.",
            new Dictionary<string, object?> { ["errores"] = errores.ToList() });

    public static ObjectResult SinSesion(HttpContext httpContext) =>
        Crear(httpContext, StatusCodes.Status401Unauthorized, "Sesión requerida",
            "Inicie sesión para continuar.");

    public static ObjectResult Prohibido(HttpContext httpContext) =>
        Crear(httpContext, StatusCodes.Status403Forbidden, "Acceso denegado",
            "Solo puede operar los predios de su sesión.");

    public static ObjectResult Conflicto(HttpContext httpContext, string motivo, string mensaje, object disponibilidad) =>
        Crear(httpContext, StatusCodes.Status409Conflict, "Turno no programado", mensaje,
            new Dictionary<string, object?>
            {
                ["motivo"] = motivo,
                ["mensaje"] = mensaje,
                ["disponibilidad"] = disponibilidad,
            });

    private static ObjectResult Crear(
        HttpContext httpContext,
        int status,
        string titulo,
        string detalle,
        IDictionary<string, object?>? extensiones = null)
    {
        var factory = httpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
        var problema = factory.CreateProblemDetails(httpContext, status, titulo, detail: detalle);
        if (extensiones is not null)
        {
            foreach (var (clave, valor) in extensiones)
            {
                problema.Extensions[clave] = valor;
            }
        }

        var resultado = new ObjectResult(problema) { StatusCode = status };
        resultado.ContentTypes.Add(ProblemJson);
        return resultado;
    }
}
