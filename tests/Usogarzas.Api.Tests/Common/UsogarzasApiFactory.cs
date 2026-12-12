using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Usogarzas.Api.Tests.Common;

/// <summary>
/// Host de la API para pruebas de integración. Usa SQLite en memoria para no tocar el archivo local.
/// </summary>
public sealed class UsogarzasApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("ConnectionStrings:Usogarzas", "Data Source=:memory:");
    }
}
