using Microsoft.EntityFrameworkCore;
using Usogarzas.Api.Common.Configuracion;
using Usogarzas.Api.Domain;

namespace Usogarzas.Api.Infrastructure.Persistence;

/// <summary>
/// Aplica migraciones y carga los datos de ejemplo del enunciado (sección 4.1).
/// Solo se invoca en Development y Testing; nunca en producción.
/// </summary>
public static class InicializadorBaseDatos
{
    private static readonly DateTimeOffset RegistroSemilla = new(2026, 11, 23, 6, 0, 0, TimeSpan.FromHours(-5));

    public static async Task InicializarBaseDeDatosAsync(this IServiceProvider services, CancellationToken ct = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var laterales = scope.ServiceProvider.GetRequiredService<ICatalogoLaterales>();

        await db.Database.MigrateAsync(ct);
        // WAL: las lecturas (GET disponibilidad) no esperan a la escritura serializada de un POST.
        await db.Database.ExecuteSqlRawAsync("PRAGMA journal_mode=WAL;", ct);

        if (await db.Predios.AnyAsync(ct))
        {
            return;
        }

        var predios = Predios().ToDictionary(p => p.Codigo);
        db.Predios.AddRange(predios.Values);

        var l07 = laterales.Obtener("L-07");
        foreach (var (predio, inicio, horas, caudal) in TurnosProgramados())
        {
            db.Turnos.Add(Turno.Programar(Guid.CreateVersion7(), predios[predio], l07, inicio, horas, caudal, RegistroSemilla));
        }

        await db.SaveChangesAsync(ct);
    }

    private static IEnumerable<Predio> Predios() =>
    [
        new("GA-0703", "U-12", "L-07", Tramo.Cabeza, 18.5m, 120, 14000m),
        new("GA-0705", "U-27", "L-07", Tramo.Cabeza, 9.0m, 80, 7000m),
        new("GA-0707", "U-31", "L-07", Tramo.Medio, 12.0m, 100, 9500m),
        new("GA-0709", "U-31", "L-07", Tramo.Medio, 10.5m, 100, 8500m),
        new("GA-0711", "U-44", "L-07", Tramo.Medio, 6.0m, 60, 5400m),
        new("GA-0714", "U-52", "L-07", Tramo.Cola, 14.0m, 120, 11000m),
        new("GA-0716", "U-58", "L-07", Tramo.Cola, 15.5m, 120, 12000m),
        new("GA-0718", "U-63", "L-07", Tramo.Cola, 13.0m, 120, 10500m),
    ];

    private static IEnumerable<(string Predio, DateTimeOffset Inicio, int Horas, int Caudal)> TurnosProgramados()
    {
        var bogota = TimeSpan.FromHours(-5);
        return
        [
            ("GA-0703", new DateTimeOffset(2026, 12, 1, 4, 0, 0, bogota), 6, 100),
            ("GA-0709", new DateTimeOffset(2026, 12, 1, 6, 0, 0, bogota), 2, 80),
            ("GA-0716", new DateTimeOffset(2026, 12, 1, 10, 0, 0, bogota), 6, 100),
            ("GA-0705", new DateTimeOffset(2026, 12, 1, 12, 0, 0, bogota), 2, 60),
            ("GA-0711", new DateTimeOffset(2026, 12, 1, 14, 0, 0, bogota), 6, 50),
            ("GA-0711", new DateTimeOffset(2026, 12, 3, 4, 0, 0, bogota), 20, 50),
        ];
    }
}
