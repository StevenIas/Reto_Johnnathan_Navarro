namespace Usogarzas.Api.Domain;

/// <summary>
/// Carga en la toma de un lateral: suma de los caudales en toma de los turnos en curso.
/// Los turnos empiezan y terminan en hora en punto, así que basta evaluar cada hora.
/// </summary>
public static class CalculadoraCarga
{
    private static readonly TimeSpan UnaHora = TimeSpan.FromHours(1);

    public static decimal CargaEnHora(IEnumerable<Turno> turnosLateral, DateTimeOffset hora) =>
        turnosLateral.Where(t => t.Inicio <= hora && hora < t.Fin).Sum(t => t.CaudalTomaLps);

    /// <summary>
    /// Primera hora de [inicio, fin) en la que sumar <paramref name="caudalTomaLps"/> supera la capacidad,
    /// o null si cabe en todas.
    /// </summary>
    public static DateTimeOffset? PrimeraHoraExcedida(
        IReadOnlyCollection<Turno> turnosLateral,
        DateTimeOffset inicio,
        DateTimeOffset fin,
        decimal caudalTomaLps,
        decimal capacidadLps)
    {
        for (var hora = inicio; hora < fin; hora += UnaHora)
        {
            if (CargaEnHora(turnosLateral, hora) + caudalTomaLps > capacidadLps)
            {
                return hora;
            }
        }

        return null;
    }

    /// <summary>
    /// Caudal entero que aún puede pedir una compuerta con la carga dada: se redondea hacia abajo,
    /// se limita al máximo de la compuerta y es 0 si queda por debajo del mínimo pedible.
    /// </summary>
    public static int CaudalLibre(decimal capacidadLps, decimal cargaLps, decimal factor, int caudalMaxCompuertaLps)
    {
        var libre = Math.Floor((capacidadLps - cargaLps) / factor);
        var tope = Math.Min(libre, caudalMaxCompuertaLps);
        return tope < ReglasTurno.CaudalMinimoLps ? 0 : (int)tope;
    }

    /// <summary>24 franjas de una hora desde <paramref name="inicioDia"/> con el caudal que el predio aún puede pedir.</summary>
    public static IReadOnlyList<(DateTimeOffset Hora, int CaudalLibreLps)> FranjasDelDia(
        DateTimeOffset inicioDia,
        Lateral lateral,
        Predio predio,
        IReadOnlyCollection<Turno> turnosLateral,
        SemanaAbierta? semana)
    {
        var factor = lateral.FactorDe(predio.Tramo);
        var franjas = new List<(DateTimeOffset, int)>(24);

        for (var i = 0; i < 24; i++)
        {
            var hora = inicioDia.AddHours(i);
            var finHora = hora + UnaHora;
            var pedible = semana is not null && semana.Contiene(hora, finHora);
            var compuertaOcupada = turnosLateral.Any(t =>
                t.PredioCodigo == predio.Codigo && t.SeCruzaCon(hora, finHora));

            var libre = pedible && !compuertaOcupada
                ? CaudalLibre(lateral.CapacidadLps, CargaEnHora(turnosLateral, hora), factor, predio.CaudalMaxLps)
                : 0;

            franjas.Add((hora, libre));
        }

        return franjas;
    }
}
