using Microsoft.EntityFrameworkCore;
using Usogarzas.Api.Domain;
using Usogarzas.Api.Features.Turnos.Infrastructure.Repositories.Interfaces;
using Usogarzas.Api.Infrastructure.Persistence;

namespace Usogarzas.Api.Features.Turnos.Infrastructure.Repositories;

public sealed class TurnosRepository(AppDbContext db) : ITurnosRepository
{
    public Task<Predio?> ObtenerPredioAsync(string codigo, CancellationToken ct) =>
        db.Predios.AsNoTracking().FirstOrDefaultAsync(p => p.Codigo == codigo, ct);

    public async Task<IReadOnlyList<Turno>> TurnosDelLateralAsync(
        string lateral, DateTimeOffset inicio, DateTimeOffset fin, CancellationToken ct)
    {
        // Un turno dura máximo 24 h: acotar Inicio por abajo convierte el cruce en un rango del índice (Lateral, Inicio).
        var desde = inicio - ReglasTurno.DuracionMaxima;
        return await db.Turnos.AsNoTracking()
            .Where(t => t.LateralCodigo == lateral && t.Inicio >= desde && t.Inicio < fin && t.Fin > inicio)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<Turno>> TurnosDelPredioAsync(
        string predio, DateTimeOffset inicio, DateTimeOffset fin, CancellationToken ct)
    {
        var desde = inicio - ReglasTurno.DuracionMaxima;
        return await db.Turnos.AsNoTracking()
            .Where(t => t.PredioCodigo == predio && t.Inicio >= desde && t.Inicio < fin && t.Fin > inicio)
            .OrderBy(t => t.Inicio)
            .ToListAsync(ct);
    }

    public async Task AgregarAsync(Turno turno, CancellationToken ct)
    {
        db.Turnos.Add(turno);
        await db.SaveChangesAsync(ct);
    }

    public async Task<T> EjecutarSerializadoAsync<T>(Func<CancellationToken, Task<T>> operacion, CancellationToken ct)
    {
        // En SQLite, BeginTransaction no diferido emite BEGIN IMMEDIATE: toma el bloqueo de escritura
        // antes de leer, así dos solicitudes no pueden leer la misma carga y ambas insertar (causa del incidente v1).
        // En un motor cliente-servidor el equivalente es SERIALIZABLE o bloquear la fila del lateral.
        await using var transaccion = await db.Database.BeginTransactionAsync(ct);
        var resultado = await operacion(ct);
        await transaccion.CommitAsync(ct);
        return resultado;
    }
}
