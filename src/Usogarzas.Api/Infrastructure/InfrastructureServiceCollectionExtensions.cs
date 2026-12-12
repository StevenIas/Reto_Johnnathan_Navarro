using Microsoft.EntityFrameworkCore;
using Usogarzas.Api.Infrastructure.Persistence;

namespace Usogarzas.Api.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    /// <summary>
    /// Registra la persistencia (EF Core + SQLite). La cadena de conexión se lee de configuración.
    /// </summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Usogarzas")
            ?? throw new InvalidOperationException("Falta la cadena de conexión 'ConnectionStrings:Usogarzas'.");

        services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));

        return services;
    }
}
