using Microsoft.AspNetCore.Mvc;
using Usogarzas.Api.Common.Errors;
using Usogarzas.Api.Common.Http;
using Usogarzas.Api.Common.Sesion;
using Usogarzas.Api.Features.Turnos.Application.DTOs;
using Usogarzas.Api.Features.Turnos.Application.Interfaces;

namespace Usogarzas.Api.Features.Turnos.WebApi;

[ApiController]
[Route("api/v1")]
[SinCache]
public sealed class TurnosController(ITurnosService servicio, ISesionUsuario sesion) : ControllerBase
{
    [HttpPost("turnos")]
    [ProducesResponseType<TurnoResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Solicitar([FromBody] SolicitarTurnoRequest request, CancellationToken ct)
    {
        if (sesion.UsuarioId is not { } usuarioId)
        {
            return RespuestasProblema.SinSesion(HttpContext);
        }

        var resultado = await servicio.SolicitarAsync(usuarioId, request, ct);
        return resultado switch
        {
            ResultadoSolicitud.Programado p => StatusCode(StatusCodes.Status201Created, p.Turno),
            ResultadoSolicitud.Invalido i => RespuestasProblema.Validacion(HttpContext, i.Errores),
            ResultadoSolicitud.Prohibido => RespuestasProblema.Prohibido(HttpContext),
            ResultadoSolicitud.Rechazado r => RespuestasProblema.Conflicto(HttpContext, r.Motivo, r.Mensaje, r.Disponibilidad),
            _ => throw new InvalidOperationException($"Resultado no soportado: {resultado.GetType().Name}"),
        };
    }

    [HttpGet("predios/{predio}/disponibilidad")]
    [ProducesResponseType<DisponibilidadResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> ConsultarDisponibilidad(
        [FromRoute] string predio, [FromQuery] string? fecha, CancellationToken ct)
    {
        if (sesion.UsuarioId is not { } usuarioId)
        {
            return RespuestasProblema.SinSesion(HttpContext);
        }

        var resultado = await servicio.ConsultarDisponibilidadAsync(usuarioId, predio, fecha, ct);
        return resultado switch
        {
            ResultadoDisponibilidad.Encontrada e => Ok(e.Disponibilidad),
            ResultadoDisponibilidad.Invalido i => RespuestasProblema.Validacion(HttpContext, i.Errores),
            ResultadoDisponibilidad.Prohibido => RespuestasProblema.Prohibido(HttpContext),
            _ => throw new InvalidOperationException($"Resultado no soportado: {resultado.GetType().Name}"),
        };
    }
}
