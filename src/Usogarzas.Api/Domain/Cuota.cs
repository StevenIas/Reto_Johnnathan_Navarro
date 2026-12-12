namespace Usogarzas.Api.Domain;

/// <summary>
/// Asignación mensual del predio: cuentan todos sus turnos programados en el mes calendario.
/// Un turno que cruza de mes reparte su volumen por las horas que caen en cada mes.
/// </summary>
public static class Cuota
{
    public static decimal VolumenUsado(IEnumerable<Turno> turnosPredio, DateTimeOffset inicioMes, DateTimeOffset finMes) =>
        turnosPredio.Sum(t => t.VolumenEntre(inicioMes, finMes));

    public static decimal VolumenDisponible(
        Predio predio, IEnumerable<Turno> turnosPredio, DateTimeOffset inicioMes, DateTimeOffset finMes) =>
        predio.AsignacionMensualM3 - VolumenUsado(turnosPredio, inicioMes, finMes);
}
