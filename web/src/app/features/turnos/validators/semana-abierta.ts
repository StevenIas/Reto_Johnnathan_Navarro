/**
 * Misma regla que Domain/SemanaAbierta.cs: el lunes a las 06:00 se abre la semana siguiente
 * (lunes a domingo) y se cierra el domingo anterior a las 18:00.
 * Se calcula con la hora del SERVIDOR (calculado_en), no con el reloj del celular.
 */
export interface SemanaAbierta {
  /** Fechas AAAA-MM-DD de lunes a domingo. */
  readonly dias: readonly string[];
}

const HORA_MS = 3_600_000;
const DIA_MS = 24 * HORA_MS;

/**
 * @param calculadoEn instante ISO con offset de Bogotá, ej. "2026-11-23T06:00:04-05:00".
 * Se usa la hora de reloj local que trae el texto, sin convertir a la zona del navegador.
 */
export function calcularSemanaAbierta(calculadoEn: string): SemanaAbierta | null {
  const coincide = /^(\d{4})-(\d{2})-(\d{2})T(\d{2}):(\d{2})/.exec(calculadoEn);
  if (!coincide) {
    return null;
  }

  const [, anio, mes, dia, hora, minuto] = coincide.map(Number);
  const ahora = Date.UTC(anio, mes - 1, dia, hora, minuto);
  const diasDesdeLunes = (new Date(ahora).getUTCDay() + 6) % 7;

  let apertura = Date.UTC(anio, mes - 1, dia - diasDesdeLunes, 6);
  if (ahora < apertura) {
    apertura -= 7 * DIA_MS;
  }

  const inicioSemana = apertura - 6 * HORA_MS + 7 * DIA_MS;
  const cierre = inicioSemana - 6 * HORA_MS;
  if (ahora >= cierre) {
    return null;
  }

  return {
    dias: Array.from({ length: 7 }, (_, i) => new Date(inicioSemana + i * DIA_MS).toISOString().slice(0, 10)),
  };
}

const formatoDia = new Intl.DateTimeFormat('es-CO', {
  weekday: 'short',
  day: 'numeric',
  month: 'short',
  timeZone: 'UTC',
});

/** "lun, 30 nov" para una fecha AAAA-MM-DD. */
export function etiquetaDia(fecha: string): string {
  return formatoDia.format(new Date(`${fecha}T00:00:00Z`));
}
