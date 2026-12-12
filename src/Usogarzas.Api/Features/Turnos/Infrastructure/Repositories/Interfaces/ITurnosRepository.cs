using Usogarzas.Api.Domain;

namespace Usogarzas.Api.Features.Turnos.Infrastructure.Repositories.Interfaces;

public interface ITurnosRepository
{
    Task<Predio?> ObtenerPredioAsync(string codigo, CancellationToken ct);

    /// <summary>Turnos del lateral que se cruzan con [inicio, fin).</summary>
    Task<IReadOnlyList<Turno>> TurnosDelLateralAsync(string lateral, DateTimeOffset inicio, DateTimeOffset fin, CancellationToken ct);

    /// <summary>Turnos del predio que se cruzan con [inicio, fin).</summary>
    Task<IReadOnlyList<Turno>> TurnosDelPredioAsync(string predio, DateTimeOffset inicio, DateTimeOffset fin, CancellationToken ct);

    Task AgregarAsync(Turno turno, CancellationToken ct);

    /// <summary>
    /// Ejecuta <paramref name="operacion"/> en una transacción que serializa las escrituras:
    /// la lectura de la carga y la inserción del turno son atómicas frente a otras solicitudes.
    /// </summary>
    Task<T> EjecutarSerializadoAsync<T>(Func<CancellationToken, Task<T>> operacion, CancellationToken ct);
}
