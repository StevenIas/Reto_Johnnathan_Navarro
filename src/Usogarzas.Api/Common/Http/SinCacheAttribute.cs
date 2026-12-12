using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Net.Http.Headers;

namespace Usogarzas.Api.Common.Http;

/// <summary>
/// Marca la respuesta como no almacenable (también los errores): en un celular compartido,
/// otra persona no debe poder ver turnos ni disponibilidad desde la caché del navegador o de un proxy.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public sealed class SinCacheAttribute : ResultFilterAttribute
{
    public override void OnResultExecuting(ResultExecutingContext context)
    {
        context.HttpContext.Response.Headers[HeaderNames.CacheControl] = "no-store";
        base.OnResultExecuting(context);
    }
}
