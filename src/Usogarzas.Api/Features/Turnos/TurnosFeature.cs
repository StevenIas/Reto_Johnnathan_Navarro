using FluentValidation;
using Usogarzas.Api.Features.Turnos.Application.DTOs;
using Usogarzas.Api.Features.Turnos.Application.Interfaces;
using Usogarzas.Api.Features.Turnos.Application.Services;
using Usogarzas.Api.Features.Turnos.Infrastructure.Repositories;
using Usogarzas.Api.Features.Turnos.Infrastructure.Repositories.Interfaces;
using Usogarzas.Api.Features.Turnos.Validators;

namespace Usogarzas.Api.Features.Turnos;

public static class TurnosFeature
{
    public static IServiceCollection AddTurnosFeature(this IServiceCollection services)
    {
        services.AddScoped<ITurnosService, TurnosService>();
        services.AddScoped<ITurnosRepository, TurnosRepository>();
        services.AddSingleton<IValidator<SolicitarTurnoRequest>, SolicitarTurnoRequestValidator>();
        return services;
    }
}
