using Microsoft.AspNetCore.Mvc;

namespace Usogarzas.Api.Common.Errors;

/// <summary>
/// Convierte los errores de enlace de modelo (JSON mal formado, tipos incorrectos, fecha inválida)
/// al formato { "errores": [...] }. No reenvía el mensaje del serializador, que expone tipos internos.
/// </summary>
public static class ModelStateErrores
{
    public static IActionResult CrearRespuesta(ActionContext context)
    {
        var claves = context.ModelState
            .Where(kv => kv.Value is { Errors.Count: > 0 })
            .Select(kv => kv.Key)
            .ToList();

        // Si hay errores con ruta JSON ($.campo), el error genérico del parámetro sobra.
        if (claves.Any(c => c.StartsWith('$')))
        {
            claves = claves.Where(c => c.StartsWith('$')).ToList();
        }

        var errores = claves
            .Select(NormalizarCampo)
            .Distinct()
            .Select(campo => new ErrorCampo(campo, MensajePara(campo)))
            .ToList();

        return RespuestasProblema.Validacion(context.HttpContext, errores);
    }

    private static string NormalizarCampo(string clave)
    {
        var campo = clave.TrimStart('$', '.');
        return string.IsNullOrEmpty(campo) || campo == "request" ? "cuerpo" : campo;
    }

    private static string MensajePara(string campo) => campo switch
    {
        "cuerpo" => "El cuerpo de la solicitud no es un JSON válido.",
        "fecha" => "La fecha debe tener el formato AAAA-MM-DD.",
        "inicio" => "El inicio debe ser una fecha y hora con zona, por ejemplo 2026-12-01T08:00:00-05:00.",
        _ => $"El valor de '{campo}' no tiene el formato esperado.",
    };
}
