using Usogarzas.Api.Domain;
using Usogarzas.Api.Tests.Common;

namespace Usogarzas.Api.Tests.Domain;

public sealed class CalculadoraCargaTests
{
    [Theory]
    [InlineData(5, 105)]    // T-1
    [InlineData(6, 193)]    // T-1 + T-2
    [InlineData(10, 120)]   // T-3 (T-1 termina a las 10:00)
    [InlineData(12, 183)]   // T-3 + T-4
    [InlineData(14, 175)]   // T-3 + T-5
    [InlineData(20, 0)]     // T-5 termina a las 20:00
    public void CargaEnHora_TurnosIniciales_SumaCaudalesEnToma(int hora, decimal esperado)
    {
        CalculadoraCarga.CargaEnHora(Datos.TurnosIniciales(), Datos.Hora(1, hora)).ShouldBe(esperado);
    }

    [Fact]
    public void PrimeraHoraExcedida_CargaMasSolicitudIgualALaCapacidad_Cabe()
    {
        // Arrange: 12:00–14:00 tiene 183; 117 L/s en toma completan exactamente 300.
        var turnos = Datos.TurnosIniciales();

        // Act
        var hora = CalculadoraCarga.PrimeraHoraExcedida(turnos, Datos.Hora(1, 12), Datos.Hora(1, 14), 117m, 300m);

        // Assert
        hora.ShouldBeNull();
    }

    [Fact]
    public void PrimeraHoraExcedida_SolicitudS5_299ComaCuatroCabe()
    {
        // 97 L/s en la cola → 116,4 en toma; 183 + 116,4 = 299,4.
        var hora = CalculadoraCarga.PrimeraHoraExcedida(
            Datos.TurnosIniciales(), Datos.Hora(1, 12), Datos.Hora(1, 14), 97 * 1.20m, 300m);

        hora.ShouldBeNull();
    }

    [Fact]
    public void PrimeraHoraExcedida_SolicitudS2_DevuelveLaPrimeraHoraQueNoCabe()
    {
        // 100 L/s en la cola → 120 en toma; 183 + 120 = 303 > 300 desde las 12:00.
        var hora = CalculadoraCarga.PrimeraHoraExcedida(
            Datos.TurnosIniciales(), Datos.Hora(1, 11), Datos.Hora(1, 14), 120m, 300m);

        hora.ShouldBe(Datos.Hora(1, 12));
    }

    [Theory]
    [InlineData(183, 1.20, 120, 97)]   // (300-183)/1,2 = 97,5 → 97
    [InlineData(0, 1.20, 120, 120)]    // tope en el máximo de la compuerta
    [InlineData(277, 1.10, 100, 20)]   // (300-277)/1,1 = 20,9 → 20 (mínimo pedible)
    [InlineData(280, 1.10, 100, 0)]    // 18,18 → por debajo de 20 → 0
    [InlineData(318.5, 1.05, 120, 0)]  // carga ya excedida (datos v1) → 0
    public void CaudalLibre_RedondeaHaciaAbajoConTopes(decimal carga, decimal factor, int maximo, int esperado)
    {
        CalculadoraCarga.CaudalLibre(300m, carga, factor, maximo).ShouldBe(esperado);
    }

    [Fact]
    public void FranjasDelDia_PredioConTurnoEnLaHora_DevuelveCeroEnEsaHora()
    {
        // Arrange: GA-0711 tiene T-5 de 14:00 a 20:00.
        var turnos = Datos.TurnosIniciales();
        var semana = SemanaAbierta.Vigente(Datos.Apertura, Datos.ZonaBogota);

        // Act
        var franjas = CalculadoraCarga.FranjasDelDia(Datos.Hora(1, 0), Datos.L07, Datos.GA0711, turnos, semana);

        // Assert
        franjas.Count.ShouldBe(24);
        franjas[13].CaudalLibreLps.ShouldBe(60);
        franjas[14].CaudalLibreLps.ShouldBe(0);
        franjas[19].CaudalLibreLps.ShouldBe(0);
        franjas[20].CaudalLibreLps.ShouldBe(60);
    }

    [Fact]
    public void FranjasDelDia_SinSemanaAbierta_TodoEnCero()
    {
        var franjas = CalculadoraCarga.FranjasDelDia(Datos.Hora(1, 0), Datos.L07, Datos.GA0714, Datos.TurnosIniciales(), null);

        franjas.ShouldAllBe(f => f.CaudalLibreLps == 0);
    }
}
