using Usogarzas.Api.Common.Errors;

namespace Usogarzas.Api.Features.Turnos.Application.DTOs;

/// <summary>Motivos de 409 del contrato.</summary>
public static class MotivoRechazo
{
    public const string Capacidad = "CAPACIDAD";
    public const string Cuota = "CUOTA";
    public const string SolapePredio = "SOLAPE_PREDIO";
}

/// <summary>Resultado del caso de uso "solicitar turno"; el controller lo traduce a HTTP.</summary>
public abstract record ResultadoSolicitud
{
    public sealed record Programado(TurnoResponse Turno) : ResultadoSolicitud;

    public sealed record Invalido(IReadOnlyList<ErrorCampo> Errores) : ResultadoSolicitud;

    public sealed record Prohibido : ResultadoSolicitud;

    public sealed record Rechazado(string Motivo, string Mensaje, DisponibilidadResponse Disponibilidad)
        : ResultadoSolicitud;
}

/// <summary>Resultado del caso de uso "consultar disponibilidad".</summary>
public abstract record ResultadoDisponibilidad
{
    public sealed record Encontrada(DisponibilidadResponse Disponibilidad) : ResultadoDisponibilidad;

    public sealed record Invalido(IReadOnlyList<ErrorCampo> Errores) : ResultadoDisponibilidad;

    public sealed record Prohibido : ResultadoDisponibilidad;
}
