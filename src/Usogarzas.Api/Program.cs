using Usogarzas.Api.Common;
using Usogarzas.Api.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddCommon();
builder.Services.AddInfrastructure(builder.Configuration);
// Cada feature registra sus dependencias aquí: builder.Services.Add<Feature>Feature();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.MapControllers();

app.Run();

// Expuesto para WebApplicationFactory en las pruebas de integración.
public partial class Program;
