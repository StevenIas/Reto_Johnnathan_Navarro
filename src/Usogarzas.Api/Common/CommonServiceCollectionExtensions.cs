using Usogarzas.Api.Common.Errors;

namespace Usogarzas.Api.Common;

public static class CommonServiceCollectionExtensions
{
    /// <summary>
    /// Servicios transversales: ProblemDetails y manejo global de errores.
    /// </summary>
    public static IServiceCollection AddCommon(this IServiceCollection services)
    {
        services.AddProblemDetails(options =>
        {
            // Solo se agrega el traceId para correlacionar con el log; nada de datos internos.
            options.CustomizeProblemDetails = context =>
                context.ProblemDetails.Extensions["traceId"] = context.HttpContext.TraceIdentifier;
        });
        services.AddExceptionHandler<GlobalExceptionHandler>();

        return services;
    }
}
