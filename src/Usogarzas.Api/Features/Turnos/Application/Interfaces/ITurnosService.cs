using Usogarzas.Api.Features.Turnos.Application.DTOs;

namespace Usogarzas.Api.Features.Turnos.Application.Interfaces;

public interface ITurnosService
{
    Task<ResultadoSolicitud> SolicitarAsync(string usuarioId, SolicitarTurnoRequest request, CancellationToken ct);

    Task<ResultadoDisponibilidad> ConsultarDisponibilidadAsync(
        string usuarioId, string predio, string? fecha, CancellationToken ct);
}
