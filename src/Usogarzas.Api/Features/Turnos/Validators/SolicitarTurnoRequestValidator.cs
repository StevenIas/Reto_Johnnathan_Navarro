using FluentValidation;
using Usogarzas.Api.Common.Tiempo;
using Usogarzas.Api.Domain;
using Usogarzas.Api.Features.Turnos.Application.DTOs;

namespace Usogarzas.Api.Features.Turnos.Validators;

/// <summary>
/// Reglas que no dependen de datos: formato y rangos fijos del contrato.
/// El caudal máximo de la compuerta y la semana abierta se validan en el servicio (requieren el predio y el reloj).
/// </summary>
public sealed class SolicitarTurnoRequestValidator : AbstractValidator<SolicitarTurnoRequest>
{
    public SolicitarTurnoRequestValidator(ZonaNegocio zona)
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Predio)
            .NotEmpty().WithMessage("Indique el predio.")
            .MaximumLength(20).WithMessage("El código del predio no es válido.")
            .OverridePropertyName("predio");

        RuleFor(x => x.Inicio)
            .NotNull().WithMessage("Indique el día y la hora de inicio.")
            .Must(inicio => Calendario.EsHoraEnPunto(inicio!.Value, zona.Zona))
            .WithMessage("El inicio debe ser una hora en punto, por ejemplo 08:00.")
            .OverridePropertyName("inicio");

        RuleFor(x => x.Horas)
            .NotNull().WithMessage("Indique cuántas horas.")
            .InclusiveBetween(ReglasTurno.HorasMinimas, ReglasTurno.HorasMaximas)
            .WithMessage($"Las horas deben estar entre {ReglasTurno.HorasMinimas} y {ReglasTurno.HorasMaximas}.")
            .OverridePropertyName("horas");

        RuleFor(x => x.CaudalLps)
            .NotNull().WithMessage("Indique el caudal.")
            .GreaterThanOrEqualTo(ReglasTurno.CaudalMinimoLps)
            .WithMessage($"El caudal mínimo es {ReglasTurno.CaudalMinimoLps} L/s.")
            .OverridePropertyName("caudal_lps");
    }
}
