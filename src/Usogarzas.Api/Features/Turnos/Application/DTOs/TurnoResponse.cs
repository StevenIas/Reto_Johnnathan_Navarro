namespace Usogarzas.Api.Features.Turnos.Application.DTOs;

/// <summary>Turno tal como lo ve su dueño. Las fechas van en hora de Colombia (-05:00).</summary>
public sealed record TurnoResponse(
    string Id,
    string Predio,
    DateTimeOffset Inicio,
    DateTimeOffset Fin,
    int CaudalLps,
    decimal VolumenM3,
    string Estado,
    DateTimeOffset RegistradoEn);
