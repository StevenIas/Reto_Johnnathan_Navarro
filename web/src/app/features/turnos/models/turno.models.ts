/** Reflejan los DTOs de la API (Features/Turnos/Application/DTOs) con sus nombres snake_case. */

export type EstadoTurno = 'PROGRAMADO';

export interface Turno {
  readonly id: string;
  readonly predio: string;
  readonly inicio: string;
  readonly fin: string;
  readonly caudal_lps: number;
  readonly volumen_m3: number;
  readonly estado: EstadoTurno;
  readonly registrado_en: string;
}

export interface Franja {
  readonly hora: string;
  readonly caudal_libre_lps: number;
}

export interface Disponibilidad {
  readonly predio: string;
  readonly lateral: string;
  readonly fecha: string;
  readonly calculado_en: string;
  readonly franjas: readonly Franja[];
  readonly mis_turnos: readonly Turno[];
  readonly volumen_disponible_mes_m3: number;
}

export interface SolicitarTurnoRequest {
  readonly predio: string;
  readonly inicio: string;
  readonly horas: number;
  readonly caudal_lps: number;
}

export type MotivoRechazo = 'CAPACIDAD' | 'CUOTA' | 'SOLAPE_PREDIO';

/** Cuerpo de 409: motivo, mensaje y la disponibilidad del día de inicio. */
export interface Rechazo {
  readonly motivo: MotivoRechazo;
  readonly mensaje: string;
  readonly disponibilidad: Disponibilidad;
}
