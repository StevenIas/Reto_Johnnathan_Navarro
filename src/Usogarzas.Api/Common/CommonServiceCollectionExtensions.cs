using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.ResponseCompression;
using Usogarzas.Api.Common.Configuracion;
using Usogarzas.Api.Common.Errors;
using Usogarzas.Api.Common.Sesion;
using Usogarzas.Api.Common.Tiempo;

namespace Usogarzas.Api.Common;

public static class CommonServiceCollectionExtensions
{
    /// <summary>
    /// Servicios transversales: ProblemDetails, errores de enlace en formato del contrato,
    /// sesión, reloj, zona horaria de negocio y catálogo de laterales.
    /// </summary>
    public static IServiceCollection AddCommon(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();
        services.Configure<ApiBehaviorOptions>(options =>
            options.InvalidModelStateResponseFactory = ModelStateErrores.CrearRespuesta);

        // Datos prepago en 3G: Brotli/Gzip reducen el JSON de disponibilidad (24 franjas muy repetitivas).
        // Las respuestas no reflejan secretos de la petición, así que habilitarla en HTTPS no expone a BREACH.
        services.AddResponseCompression(options =>
        {
            options.EnableForHttps = true;
            options.MimeTypes = ResponseCompressionDefaults.MimeTypes.Append("application/problem+json");
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ISesionUsuario, SesionDesdeEncabezado>();

        var zonaId = configuration["Negocio:ZonaHoraria"] ?? "America/Bogota";
        services.AddSingleton(new ZonaNegocio(TimeZoneInfo.FindSystemTimeZoneById(zonaId)));

        var ahoraSimulado = configuration.GetValue<DateTimeOffset?>("Negocio:AhoraSimulado");
        services.AddSingleton<TimeProvider>(ahoraSimulado is { } inicio
            ? new RelojDesplazado(inicio)
            : TimeProvider.System);

        services.Configure<LateralesOptions>(configuration.GetSection(LateralesOptions.Seccion));
        services.AddSingleton<ICatalogoLaterales, CatalogoLaterales>();

        return services;
    }
}
