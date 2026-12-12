namespace Usogarzas.Api.Features.Turnos.Application.DTOs;

/// <summary>
/// Disponibilidad de un predio en una fecha. No incluye turnos, caudales ni datos de otros predios:
/// cada franja solo dice cuánto puede pedir ESTA compuerta (con tope en su caudal máximo).
/// </summary>
public sealed record DisponibilidadResponse(
    string Predio,
    string Lateral,
    DateOnly Fecha,
    DateTimeOffset CalculadoEn,
    IReadOnlyList<FranjaResponse> Franjas,
    IReadOnlyList<TurnoResponse> MisTurnos,
    decimal VolumenDisponibleMesM3);

public sealed record FranjaResponse(string Hora, int CaudalLibreLps);
