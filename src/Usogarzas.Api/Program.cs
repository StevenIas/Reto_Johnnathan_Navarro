using System.Text.Json;
using Usogarzas.Api.Common;
using Usogarzas.Api.Features.Turnos;
using Usogarzas.Api.Infrastructure;
using Usogarzas.Api.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower);
builder.Services.AddOpenApi();
builder.Services.AddCommon(builder.Configuration);
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddTurnosFeature();

var app = builder.Build();

app.UseResponseCompression();
app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    await app.Services.InicializarBaseDeDatosAsync();
}

app.MapControllers();

await app.RunAsync();

// Expuesto para WebApplicationFactory en las pruebas de integración.
public partial class Program;
