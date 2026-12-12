namespace Usogarzas.Api.Features.Turnos.Application.DTOs;

/// <summary>
/// Cuerpo de POST /api/v1/turnos. Los campos son anulables para distinguir "no enviado"
/// de un valor inválido y responder 400 con el campo exacto.
/// </summary>
public sealed record SolicitarTurnoRequest(
    string? Predio,
    DateTimeOffset? Inicio,
    int? Horas,
    int? CaudalLps);
