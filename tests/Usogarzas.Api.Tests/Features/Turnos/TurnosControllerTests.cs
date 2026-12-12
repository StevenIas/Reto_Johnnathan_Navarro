using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Usogarzas.Api.Tests.Common;

namespace Usogarzas.Api.Tests.Features.Turnos;

/// <summary>Integración de los dos endpoints con la base SQLite y los datos del enunciado.</summary>
public sealed class TurnosControllerTests : IDisposable
{
    private readonly UsogarzasApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    private static object Solicitud(string predio, string inicio, int horas, int caudal) =>
        new { predio, inicio, horas, caudal_lps = caudal };

    private static async Task<JsonElement> LeerJson(HttpResponseMessage respuesta) =>
        JsonDocument.Parse(await respuesta.Content.ReadAsStringAsync()).RootElement;

    private static int CaudalLibreA(JsonElement disponibilidad, string hora) =>
        disponibilidad.GetProperty("franjas").EnumerateArray()
            .Single(f => f.GetProperty("hora").GetString() == hora)
            .GetProperty("caudal_libre_lps").GetInt32();

    [Fact]
    public async Task Post_SolicitudesDeEjemploEnOrden_ProducenLosResultadosEsperados()
    {
        // S1: U-52 GA-0714 08:00 4 h 110 → 120 + 132 = 252 ≤ 300 → 201.
        var s1 = await _factory.ClienteDe("U-52").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0714", "2026-12-01T08:00:00-05:00", 4, 110));
        s1.StatusCode.ShouldBe(HttpStatusCode.Created);
        var turno1 = await LeerJson(s1);
        turno1.GetProperty("volumen_m3").GetDecimal().ShouldBe(1584m);
        turno1.GetProperty("fin").GetString().ShouldBe("2026-12-01T12:00:00-05:00");
        turno1.GetProperty("estado").GetString().ShouldBe("PROGRAMADO");

        // S2: U-63 GA-0718 12:00 2 h 100 → 183 + 120 = 303 > 300 → 409 CAPACIDAD con la disponibilidad del día.
        var s2 = await _factory.ClienteDe("U-63").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0718", "2026-12-01T12:00:00-05:00", 2, 100));
        s2.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var rechazo2 = await LeerJson(s2);
        rechazo2.GetProperty("motivo").GetString().ShouldBe("CAPACIDAD");
        rechazo2.GetProperty("mensaje").GetString().ShouldNotBeNullOrWhiteSpace();
        var disponibilidad2 = rechazo2.GetProperty("disponibilidad");
        disponibilidad2.GetProperty("fecha").GetString().ShouldBe("2026-12-01");
        CaudalLibreA(disponibilidad2, "12:00").ShouldBe(97); // (300 − 183) / 1,2 = 97,5 → 97

        // S3: U-31 GA-0707 06:00 2 h 90 → 193 + 99 = 292 → 201 (GA-0709 del mismo usuario es otra compuerta).
        var s3 = await _factory.ClienteDe("U-31").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0707", "2026-12-01T06:00:00-05:00", 2, 90));
        s3.StatusCode.ShouldBe(HttpStatusCode.Created);

        // S4: U-44 GA-0711 20:00 8 h 30 → no se cruza con T-5; 4.680 + 864 = 5.544 > 5.400 → 409 CUOTA.
        var s4 = await _factory.ClienteDe("U-44").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0711", "2026-12-01T20:00:00-05:00", 8, 30));
        s4.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        var rechazo4 = await LeerJson(s4);
        rechazo4.GetProperty("motivo").GetString().ShouldBe("CUOTA");
        rechazo4.GetProperty("disponibilidad").GetProperty("volumen_disponible_mes_m3").GetDecimal().ShouldBe(720m);

        // S5: U-52 GA-0714 12:00 2 h 97 → no se cruza con S1; 183 + 116,4 = 299,4 → 201.
        var s5 = await _factory.ClienteDe("U-52").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0714", "2026-12-01T12:00:00-05:00", 2, 97));
        s5.StatusCode.ShouldBe(HttpStatusCode.Created);

        // S6: U-12 pide GA-0716, que es de U-58 → 403.
        var s6 = await _factory.ClienteDe("U-12").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0716", "2026-12-01T16:00:00-05:00", 2, 50));
        s6.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Get_DisponibilidadDePredioPropio_Devuelve24FranjasYSusTurnos()
    {
        // Act
        var respuesta = await _factory.ClienteDe("U-44").GetAsync("/api/v1/predios/GA-0711/disponibilidad?fecha=2026-12-01");

        // Assert
        respuesta.StatusCode.ShouldBe(HttpStatusCode.OK);
        var cuerpo = await LeerJson(respuesta);
        cuerpo.GetProperty("predio").GetString().ShouldBe("GA-0711");
        cuerpo.GetProperty("lateral").GetString().ShouldBe("L-07");
        cuerpo.GetProperty("calculado_en").GetString()!.ShouldEndWith("-05:00");
        cuerpo.GetProperty("franjas").GetArrayLength().ShouldBe(24);
        CaudalLibreA(cuerpo, "14:00").ShouldBe(0);  // su compuerta ya riega (T-5)
        CaudalLibreA(cuerpo, "13:00").ShouldBe(60); // tope en el máximo de su compuerta
        cuerpo.GetProperty("mis_turnos").GetArrayLength().ShouldBe(1);
        cuerpo.GetProperty("volumen_disponible_mes_m3").GetDecimal().ShouldBe(720m);
    }

    [Fact]
    public async Task Get_Disponibilidad_NoExponeDatosDeOtrosPredios()
    {
        var respuesta = await _factory.ClienteDe("U-52").GetAsync("/api/v1/predios/GA-0714/disponibilidad?fecha=2026-12-01");

        var texto = await respuesta.Content.ReadAsStringAsync();
        texto.ShouldNotContain("GA-0716");
        texto.ShouldNotContain("U-58");
        texto.ShouldNotContain("GA-0703");
    }

    [Fact]
    public async Task Get_Disponibilidad_NoSeGuardaEnCacheYSeComprime()
    {
        // Arrange
        var cliente = _factory.ClienteDe("U-52");
        cliente.DefaultRequestHeaders.AcceptEncoding.ParseAdd("br, gzip");

        // Act
        var respuesta = await cliente.GetAsync("/api/v1/predios/GA-0714/disponibilidad?fecha=2026-12-01");

        // Assert
        respuesta.Headers.CacheControl?.NoStore.ShouldBeTrue();
        respuesta.Content.Headers.ContentEncoding.ShouldContain("br");
    }

    [Fact]
    public async Task Post_Rechazado_NoSeGuardaEnCache()
    {
        var respuesta = await _factory.ClienteDe("U-12").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0716", "2026-12-01T16:00:00-05:00", 2, 50));

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
        respuesta.Headers.CacheControl?.NoStore.ShouldBeTrue();
    }

    [Fact]
    public async Task Get_DisponibilidadDePredioAjeno_Devuelve403()
    {
        var respuesta = await _factory.ClienteDe("U-12").GetAsync("/api/v1/predios/GA-0716/disponibilidad?fecha=2026-12-01");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Get_DisponibilidadDePredioInexistente_Devuelve403()
    {
        var respuesta = await _factory.ClienteDe("U-12").GetAsync("/api/v1/predios/GA-9999/disponibilidad?fecha=2026-12-01");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Forbidden);
    }

    [Fact]
    public async Task Get_FechaMalFormada_Devuelve400ConErrorEnFecha()
    {
        var respuesta = await _factory.ClienteDe("U-52").GetAsync("/api/v1/predios/GA-0714/disponibilidad?fecha=01-12-2026");

        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        (await LeerJson(respuesta)).GetProperty("errores")[0].GetProperty("campo").GetString().ShouldBe("fecha");
    }

    [Fact]
    public async Task Post_SinSesion_Devuelve401()
    {
        var respuesta = await _factory.CreateClient().PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0714", "2026-12-01T08:00:00-05:00", 4, 110));

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Post_CaudalBajoElMinimo_Devuelve400ConCampoYMensaje()
    {
        // Act
        var respuesta = await _factory.ClienteDe("U-52").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0714", "2026-12-01T08:00:00-05:00", 4, 19));

        // Assert
        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        respuesta.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        var error = (await LeerJson(respuesta)).GetProperty("errores").EnumerateArray().ShouldHaveSingleItem();
        error.GetProperty("campo").GetString().ShouldBe("caudal_lps");
        error.GetProperty("mensaje").GetString().ShouldBe("El caudal mínimo es 20 L/s.");
    }

    [Fact]
    public async Task Post_HorasConDecimales_Devuelve400SinDetallesInternos()
    {
        // Arrange
        var cuerpo = """{"predio":"GA-0714","inicio":"2026-12-01T08:00:00-05:00","horas":4.5,"caudal_lps":110}""";

        // Act
        var respuesta = await _factory.ClienteDe("U-52").PostAsync("/api/v1/turnos",
            new StringContent(cuerpo, Encoding.UTF8, "application/json"));

        // Assert
        respuesta.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        var texto = await respuesta.Content.ReadAsStringAsync();
        texto.ShouldContain("\"campo\":\"horas\"");
        texto.ShouldNotContain("System.");
    }

    [Fact]
    public async Task Post_MismoTurnoDosVeces_NoDuplicaYDevuelveElMismoId()
    {
        // Arrange
        var cliente = _factory.ClienteDe("U-52");
        var solicitud = Solicitud("GA-0714", "2026-12-02T08:00:00-05:00", 2, 50);

        // Act
        var primera = await LeerJson(await cliente.PostAsJsonAsync("/api/v1/turnos", solicitud));
        var reintento = await cliente.PostAsJsonAsync("/api/v1/turnos", solicitud);

        // Assert
        reintento.StatusCode.ShouldBe(HttpStatusCode.Created);
        (await LeerJson(reintento)).GetProperty("id").GetString().ShouldBe(primera.GetProperty("id").GetString());
    }

    [Fact]
    public async Task Post_SeCruzaConTurnoDelMismoPredio_Devuelve409SolapePredio()
    {
        // GA-0711 ya tiene T-5 de 14:00 a 20:00.
        var respuesta = await _factory.ClienteDe("U-44").PostAsJsonAsync("/api/v1/turnos",
            Solicitud("GA-0711", "2026-12-01T19:00:00-05:00", 1, 20));

        respuesta.StatusCode.ShouldBe(HttpStatusCode.Conflict);
        (await LeerJson(respuesta)).GetProperty("motivo").GetString().ShouldBe("SOLAPE_PREDIO");
    }

    [Fact]
    public async Task Post_SolicitudesConcurrentesAlMismoLateral_NuncaSuperanLaCapacidad()
    {
        // Arrange: 60 solicitudes simultáneas para la misma hora desde los 8 predios.
        // Repite el patrón del incidente v1: muchas lecturas de carga antes de cualquier inserción.
        var predios = new (string Predio, string Usuario, int Caudal)[]
        {
            ("GA-0703", "U-12", 120), ("GA-0705", "U-27", 80), ("GA-0707", "U-31", 100), ("GA-0709", "U-31", 100),
            ("GA-0711", "U-44", 60), ("GA-0714", "U-52", 120), ("GA-0716", "U-58", 120), ("GA-0718", "U-63", 120),
        };
        var tareas = Enumerable.Range(0, 60).Select(i =>
        {
            var (predio, usuario, caudal) = predios[i % predios.Length];
            var caudalPedido = Math.Max(20, caudal - i / predios.Length);
            return _factory.ClienteDe(usuario).PostAsJsonAsync("/api/v1/turnos",
                Solicitud(predio, "2026-12-02T08:00:00-05:00", 1, caudalPedido));
        });

        // Act
        var respuestas = await Task.WhenAll(tareas);

        // Assert
        respuestas.ShouldAllBe(r => r.StatusCode == HttpStatusCode.Created || r.StatusCode == HttpStatusCode.Conflict);
        var cargaTotal = 0m;
        var detalle = new StringBuilder();
        foreach (var (predio, usuario, _) in predios)
        {
            var disponibilidad = await LeerJson(await _factory.ClienteDe(usuario)
                .GetAsync($"/api/v1/predios/{predio}/disponibilidad?fecha=2026-12-02"));
            var factor = predio is "GA-0703" or "GA-0705" ? 1.05m : predio is "GA-0714" or "GA-0716" or "GA-0718" ? 1.20m : 1.10m;
            foreach (var turno in disponibilidad.GetProperty("mis_turnos").EnumerateArray())
            {
                cargaTotal += turno.GetProperty("caudal_lps").GetInt32() * factor;
                detalle.Append($"{predio} {turno.GetProperty("inicio")} {turno.GetProperty("caudal_lps")}; ");
            }
        }

        cargaTotal.ShouldBeGreaterThan(0m);
        cargaTotal.ShouldBeLessThanOrEqualTo(300m, detalle.ToString());
    }
}
