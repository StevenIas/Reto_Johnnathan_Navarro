/**
 * Mismos límites que Domain/ReglasTurno.cs de la API. Si cambian allá, cambian aquí.
 * La API sigue siendo la autoridad; estas reglas solo evitan enviar lo que seguro será 400.
 */
export const REGLAS_TURNO = {
  horasMinimas: 1,
  horasMaximas: 24,
  caudalMinimoLps: 20,
  /** m³ por L/s·h ×10, para calcular volúmenes con enteros y no arrastrar errores de punto flotante. */
  decimasM3PorLpsHora: 36,
} as const;

/** Colombia no tiene horario de verano: el offset de America/Bogota es fijo. */
export const OFFSET_NEGOCIO = '-05:00';

export const MENSAJES = {
  diaRequerido: 'Elija el día.',
  horaRequerida: 'Elija la hora de inicio.',
  horasRequeridas: 'Indique cuántas horas.',
  horasRango: `Las horas deben estar entre ${REGLAS_TURNO.horasMinimas} y ${REGLAS_TURNO.horasMaximas}.`,
  caudalRequerido: 'Indique el caudal.',
  caudalMinimo: `El caudal mínimo es ${REGLAS_TURNO.caudalMinimoLps} L/s.`,
  entero: 'Use un número entero, sin decimales.',
  fueraDeSemana: 'El turno debe terminar dentro de la semana abierta (domingo a las 24:00).',
} as const;

/** Volumen en m³ con un decimal exacto: caudal × horas × 3,6. */
export function volumenM3(caudalLps: number, horas: number): number {
  return (caudalLps * horas * REGLAS_TURNO.decimasM3PorLpsHora) / 10;
}
