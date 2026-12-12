using System.Net.Http.Headers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace Usogarzas.Api.Tests.Common;

/// <summary>
/// Host de la API para pruebas de integración. Cada instancia usa su propio archivo SQLite temporal
/// (con los datos del enunciado) y un reloj fijo en la apertura del lunes 23 de noviembre a las 06:00.
/// Se usa archivo y no ":memory:" para probar la concurrencia real entre conexiones.
/// </summary>
public sealed class UsogarzasApiFactory : WebApplicationFactory<Program>
{
    private readonly string _archivoDb = Path.Combine(Path.GetTempPath(), $"usogarzas-test-{Guid.NewGuid():N}.db");

    public RelojFijo Reloj { get; } = new(Datos.Apertura.AddSeconds(4));

    public HttpClient ClienteDe(string usuarioId)
    {
        var cliente = CreateClient();
        cliente.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", usuarioId);
        return cliente;
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Usogarzas", $"Data Source={_archivoDb}");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<TimeProvider>();
            services.AddSingleton<TimeProvider>(Reloj);
        });
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        SqliteConnection.ClearAllPools();
        foreach (var sufijo in new[] { "", "-wal", "-shm" })
        {
            try
            {
                File.Delete(_archivoDb + sufijo);
            }
            catch (IOException)
            {
                // Archivo temporal: si sigue bloqueado, lo limpia el sistema.
            }
        }
    }
}
