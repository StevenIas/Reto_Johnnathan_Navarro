using Usogarzas.Api.Domain;
using Usogarzas.Api.Tests.Common;

namespace Usogarzas.Api.Tests.Domain;

public sealed class TurnoTests
{
    [Fact]
    public void Programar_SolicitudS1_CalculaFinVolumenYCaudalEnToma()
    {
        // Arrange
        var inicio = Datos.Hora(1, 8);

        // Act
        var turno = Datos.Turno(Datos.GA0714, inicio, 4, 110);

        // Assert
        turno.Fin.ShouldBe(Datos.Hora(1, 12));
        turno.VolumenM3.ShouldBe(1584m);
        turno.CaudalTomaLps.ShouldBe(132m);
        turno.Estado.ShouldBe(EstadoTurno.Programado);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(24)]
    public void Programar_HorasEnLimite_LoAcepta(int horas)
    {
        Should.NotThrow(() => Datos.Turno(Datos.GA0714, Datos.Hora(1, 0), horas, 50));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(25)]
    public void Programar_HorasFueraDeRango_Lanza(int horas)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Datos.Turno(Datos.GA0714, Datos.Hora(1, 0), horas, 50));
    }

    [Theory]
    [InlineData(20)]
    [InlineData(120)]
    public void Programar_CaudalEnLimite_LoAcepta(int caudal)
    {
        Should.NotThrow(() => Datos.Turno(Datos.GA0714, Datos.Hora(1, 0), 1, caudal));
    }

    [Theory]
    [InlineData(19)]
    [InlineData(121)]
    public void Programar_CaudalFueraDeRango_Lanza(int caudal)
    {
        Should.Throw<ArgumentOutOfRangeException>(() => Datos.Turno(Datos.GA0714, Datos.Hora(1, 0), 1, caudal));
    }

    [Fact]
    public void Programar_InicioNoEnPunto_Lanza()
    {
        Should.Throw<ArgumentException>(() => Datos.Turno(Datos.GA0714, Datos.Hora(1, 8).AddMinutes(30), 1, 50));
    }

    [Fact]
    public void SeCruzaCon_TurnoQueEmpiezaCuandoOtroTermina_NoSeCruza()
    {
        // Arrange: 06:00 + 2 h riega de 06:00 a 08:00; a las 08:00 ya no lleva agua.
        var turno = Datos.Turno(Datos.GA0714, Datos.Hora(1, 6), 2, 50);

        // Act / Assert
        turno.SeCruzaCon(Datos.Hora(1, 8), Datos.Hora(1, 9)).ShouldBeFalse();
        turno.SeCruzaCon(Datos.Hora(1, 4), Datos.Hora(1, 6)).ShouldBeFalse();
        turno.SeCruzaCon(Datos.Hora(1, 7), Datos.Hora(1, 8)).ShouldBeTrue();
    }

    [Fact]
    public void VolumenEntre_TurnoQueCruzaDeMes_ReparteLasHoras()
    {
        // Arrange: 30 nov 22:00 por 4 h → 2 h en noviembre y 2 h en diciembre.
        var turno = Datos.Turno(Datos.GA0714, Datos.Hora(30, 22, mes: 11), 4, 100);
        var (inicioNov, finNov) = Calendario.Mes(2026, 11, Datos.ZonaBogota);
        var (inicioDic, finDic) = Calendario.Mes(2026, 12, Datos.ZonaBogota);

        // Act
        var noviembre = turno.VolumenEntre(inicioNov, finNov);
        var diciembre = turno.VolumenEntre(inicioDic, finDic);

        // Assert
        noviembre.ShouldBe(720m);
        diciembre.ShouldBe(720m);
        (noviembre + diciembre).ShouldBe(turno.VolumenM3);
    }
}
