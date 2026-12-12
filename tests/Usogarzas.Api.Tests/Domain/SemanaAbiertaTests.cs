using Usogarzas.Api.Domain;
using Usogarzas.Api.Tests.Common;

namespace Usogarzas.Api.Tests.Domain;

public sealed class SemanaAbiertaTests
{
    [Fact]
    public void Vigente_LunesALas0600_AbreLaSemanaSiguiente()
    {
        // Act
        var semana = SemanaAbierta.Vigente(Datos.Apertura, Datos.ZonaBogota);

        // Assert
        semana.ShouldNotBeNull();
        semana.Inicio.ShouldBe(Datos.Hora(30, 0, mes: 11));
        semana.Fin.ShouldBe(Datos.Hora(7, 0));
        semana.Cierre.ShouldBe(Datos.Hora(29, 18, mes: 11));
    }

    [Fact]
    public void Vigente_LunesUnSegundoAntesDeLas0600_NoHaySemanaAbierta()
    {
        SemanaAbierta.Vigente(Datos.Apertura.AddSeconds(-1), Datos.ZonaBogota).ShouldBeNull();
    }

    [Fact]
    public void Vigente_DomingoUnSegundoAntesDeLas1800_SigueAbierta()
    {
        var semana = SemanaAbierta.Vigente(Datos.Hora(29, 18, mes: 11).AddSeconds(-1), Datos.ZonaBogota);

        semana.ShouldNotBeNull();
        semana.Inicio.ShouldBe(Datos.Hora(30, 0, mes: 11));
    }

    [Fact]
    public void Vigente_DomingoALas1800_QuedaCerrada()
    {
        SemanaAbierta.Vigente(Datos.Hora(29, 18, mes: 11), Datos.ZonaBogota).ShouldBeNull();
    }

    [Fact]
    public void Vigente_InstanteEnUtc_UsaLaHoraDeBogota()
    {
        // 11:00 UTC = 06:00 en Bogotá.
        var semana = SemanaAbierta.Vigente(new DateTimeOffset(2026, 11, 23, 11, 0, 0, TimeSpan.Zero), Datos.ZonaBogota);

        semana.ShouldNotBeNull();
    }

    [Fact]
    public void Contiene_TurnoQueTerminaElDomingoA24_LoAcepta()
    {
        var semana = SemanaAbierta.Vigente(Datos.Apertura, Datos.ZonaBogota)!;

        semana.Contiene(Datos.Hora(6, 20), Datos.Hora(7, 0)).ShouldBeTrue();
        semana.Contiene(Datos.Hora(6, 20), Datos.Hora(7, 1)).ShouldBeFalse();
        semana.Contiene(Datos.Hora(29, 23, mes: 11), Datos.Hora(30, 1, mes: 11)).ShouldBeFalse();
    }
}
