using Usogarzas.Api.Domain;
using Usogarzas.Api.Tests.Common;

namespace Usogarzas.Api.Tests.Domain;

public sealed class CuotaTests
{
    private static readonly (DateTimeOffset Inicio, DateTimeOffset Fin) Diciembre = Calendario.Mes(2026, 12, Datos.ZonaBogota);

    [Fact]
    public void VolumenDisponible_GA0711ConT5YT6_Quedan720()
    {
        // 5.400 − (50×6×3,6 + 50×20×3,6) = 5.400 − 4.680 = 720. S4 pide 864 → CUOTA.
        var disponible = Cuota.VolumenDisponible(Datos.GA0711, Datos.TurnosIniciales().Where(t => t.PredioCodigo == "GA-0711"),
            Diciembre.Inicio, Diciembre.Fin);

        disponible.ShouldBe(720m);
    }

    [Fact]
    public void VolumenDisponible_TurnoDelMesAnterior_NoCuenta()
    {
        var turnos = new[] { Datos.Turno(Datos.GA0714, Datos.Hora(30, 10, mes: 11), 4, 100) };

        Cuota.VolumenDisponible(Datos.GA0714, turnos, Diciembre.Inicio, Diciembre.Fin).ShouldBe(11000m);
    }

    [Fact]
    public void VolumenDisponible_TurnoQueCruzaDeMes_CuentaSoloLasHorasDelMes()
    {
        // 30 nov 22:00 + 4 h, 100 L/s → 2 h en diciembre = 720 m³.
        var turnos = new[] { Datos.Turno(Datos.GA0714, Datos.Hora(30, 22, mes: 11), 4, 100) };

        Cuota.VolumenDisponible(Datos.GA0714, turnos, Diciembre.Inicio, Diciembre.Fin).ShouldBe(11000m - 720m);
    }
}
