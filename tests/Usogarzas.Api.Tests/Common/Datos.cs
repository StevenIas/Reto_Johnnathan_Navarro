using Usogarzas.Api.Domain;

namespace Usogarzas.Api.Tests.Common;

/// <summary>Datos del enunciado (4.1) para pruebas unitarias.</summary>
public static class Datos
{
    public static readonly TimeSpan Bogota = TimeSpan.FromHours(-5);
    public static readonly TimeZoneInfo ZonaBogota = TimeZoneInfo.FindSystemTimeZoneById("America/Bogota");

    /// <summary>Lunes 23 de noviembre de 2026, 06:00: apertura de la semana del 30 nov al 6 dic.</summary>
    public static readonly DateTimeOffset Apertura = new(2026, 11, 23, 6, 0, 0, Bogota);

    public static readonly Lateral L07 = new("L-07", 300m, new Dictionary<Tramo, decimal>
    {
        [Tramo.Cabeza] = 1.05m,
        [Tramo.Medio] = 1.10m,
        [Tramo.Cola] = 1.20m,
    });

    public static Predio GA0703 => new("GA-0703", "U-12", "L-07", Tramo.Cabeza, 18.5m, 120, 14000m);
    public static Predio GA0705 => new("GA-0705", "U-27", "L-07", Tramo.Cabeza, 9.0m, 80, 7000m);
    public static Predio GA0707 => new("GA-0707", "U-31", "L-07", Tramo.Medio, 12.0m, 100, 9500m);
    public static Predio GA0709 => new("GA-0709", "U-31", "L-07", Tramo.Medio, 10.5m, 100, 8500m);
    public static Predio GA0711 => new("GA-0711", "U-44", "L-07", Tramo.Medio, 6.0m, 60, 5400m);
    public static Predio GA0714 => new("GA-0714", "U-52", "L-07", Tramo.Cola, 14.0m, 120, 11000m);
    public static Predio GA0716 => new("GA-0716", "U-58", "L-07", Tramo.Cola, 15.5m, 120, 12000m);
    public static Predio GA0718 => new("GA-0718", "U-63", "L-07", Tramo.Cola, 13.0m, 120, 10500m);

    public static DateTimeOffset Hora(int dia, int hora, int mes = 12) => new(2026, mes, dia, hora, 0, 0, Bogota);

    public static Turno Turno(Predio predio, DateTimeOffset inicio, int horas, int caudal) =>
        Usogarzas.Api.Domain.Turno.Programar(Guid.CreateVersion7(), predio, L07, inicio, horas, caudal, Apertura);

    /// <summary>T-1 a T-6: turnos programados en L-07 antes de las solicitudes de ejemplo.</summary>
    public static List<Turno> TurnosIniciales() =>
    [
        Turno(GA0703, Hora(1, 4), 6, 100),
        Turno(GA0709, Hora(1, 6), 2, 80),
        Turno(GA0716, Hora(1, 10), 6, 100),
        Turno(GA0705, Hora(1, 12), 2, 60),
        Turno(GA0711, Hora(1, 14), 6, 50),
        Turno(GA0711, Hora(3, 4), 20, 50),
    ];
}
