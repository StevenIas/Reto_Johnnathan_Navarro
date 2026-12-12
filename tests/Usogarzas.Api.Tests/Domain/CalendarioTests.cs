using Usogarzas.Api.Domain;
using Usogarzas.Api.Tests.Common;

namespace Usogarzas.Api.Tests.Domain;

public sealed class CalendarioTests
{
    [Theory]
    [InlineData("2026-12-01T08:00:00-05:00", true)]
    [InlineData("2026-12-01T13:00:00+00:00", true)]
    [InlineData("2026-12-01T08:30:00-05:00", false)]
    [InlineData("2026-12-01T08:00:01-05:00", false)]
    [InlineData("2026-12-01T08:00:00+05:30", false)]
    public void EsHoraEnPunto_SegunHoraDeBogota(string instante, bool esperado)
    {
        Calendario.EsHoraEnPunto(DateTimeOffset.Parse(instante), Datos.ZonaBogota).ShouldBe(esperado);
    }

    [Fact]
    public void MesesQueToca_TurnoDentroDeUnMes_DevuelveUnMes()
    {
        var meses = Calendario.MesesQueToca(Datos.Hora(1, 8), Datos.Hora(1, 12), Datos.ZonaBogota);

        meses.Count.ShouldBe(1);
        meses[0].Inicio.ShouldBe(Datos.Hora(1, 0));
    }

    [Fact]
    public void MesesQueToca_TurnoQueTerminaALaMedianocheDelMes_NoIncluyeElSiguiente()
    {
        var meses = Calendario.MesesQueToca(Datos.Hora(30, 20, mes: 11), Datos.Hora(1, 0), Datos.ZonaBogota);

        meses.Count.ShouldBe(1);
    }

    [Fact]
    public void MesesQueToca_TurnoQueCruzaDeMes_DevuelveAmbos()
    {
        var meses = Calendario.MesesQueToca(Datos.Hora(30, 22, mes: 11), Datos.Hora(1, 2), Datos.ZonaBogota);

        meses.Count.ShouldBe(2);
        meses[1].Inicio.ShouldBe(Datos.Hora(1, 0));
    }
}
