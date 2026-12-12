import { Disponibilidad, Franja, Rechazo } from '../models/turno.models';
import { REGLAS_TURNO, volumenM3 } from '../validators/reglas-turno';

/** Lo que el usuario estaba pidiendo, para comparar con la disponibilidad nueva. */
export interface SolicitudEnCurso {
  readonly fecha: string;
  readonly hora: number;
  readonly horas: number;
  readonly caudal_lps: number;
}

export interface Ajuste {
  readonly etiqueta: string;
  readonly cambios: { readonly caudal_lps?: number; readonly horas?: number };
}

/** Índices (0–23) de las franjas del día que ocupa la solicitud; un turno que pasa la medianoche se corta. */
export function horasDeLaSolicitud(disponibilidad: Disponibilidad | null, s: Partial<SolicitudEnCurso>): number[] {
  if (!disponibilidad || s.fecha !== disponibilidad.fecha || s.hora == null || !s.horas || s.horas < 1) {
    return [];
  }

  const fin = Math.min(s.hora + Math.floor(s.horas), 24);
  return Array.from({ length: Math.max(fin - s.hora, 0) }, (_, i) => s.hora! + i);
}

/** Menor caudal libre entre las horas pedidas: el máximo que hoy cabe en todas. */
export function caudalMaximoEn(disponibilidad: Disponibilidad, horas: readonly number[]): number | null {
  if (horas.length === 0) {
    return null;
  }
  return Math.min(...horas.map((h) => disponibilidad.franjas[h]?.caudal_libre_lps ?? 0));
}

/** Franjas donde ya no alcanza el caudal pedido ("qué cambió"). */
export function franjasInsuficientes(disponibilidad: Disponibilidad, s: SolicitudEnCurso): Franja[] {
  return horasDeLaSolicitud(disponibilidad, s)
    .map((h) => disponibilidad.franjas[h])
    .filter((f): f is Franja => !!f && f.caudal_libre_lps < s.caudal_lps);
}

/** Ajustes de un clic para un 409, calculados con la disponibilidad que devolvió la API. */
export function ajustesPara(rechazo: Rechazo, s: SolicitudEnCurso): Ajuste[] {
  const d = rechazo.disponibilidad;

  if (rechazo.motivo === 'CAPACIDAD') {
    const maximo = caudalMaximoEn(d, horasDeLaSolicitud(d, s));
    return maximo !== null && maximo >= REGLAS_TURNO.caudalMinimoLps && maximo < s.caudal_lps
      ? [{ etiqueta: `Usar ${maximo} L/s`, cambios: { caudal_lps: maximo } }]
      : [];
  }

  if (rechazo.motivo === 'CUOTA') {
    // Décimas de m³ en enteros: 720 m³ → 7200; 1 L/s·h → 36.
    const disponibleDecimas = Math.round(d.volumen_disponible_mes_m3 * 10);
    const ajustes: Ajuste[] = [];

    const horasPosibles = Math.floor(disponibleDecimas / (s.caudal_lps * REGLAS_TURNO.decimasM3PorLpsHora));
    if (horasPosibles >= REGLAS_TURNO.horasMinimas && horasPosibles < s.horas) {
      ajustes.push({ etiqueta: `Usar ${horasPosibles} horas`, cambios: { horas: horasPosibles } });
    }

    const caudalPosible = Math.floor(disponibleDecimas / (s.horas * REGLAS_TURNO.decimasM3PorLpsHora));
    if (caudalPosible >= REGLAS_TURNO.caudalMinimoLps && caudalPosible < s.caudal_lps) {
      ajustes.push({ etiqueta: `Usar ${caudalPosible} L/s`, cambios: { caudal_lps: caudalPosible } });
    }

    return ajustes;
  }

  return [];
}

/** Volumen pedido frente al disponible del mes, para el aviso previo al envío. */
export function excedeCuota(disponibilidad: Disponibilidad, s: SolicitudEnCurso): boolean {
  return volumenM3(s.caudal_lps, s.horas) > disponibilidad.volumen_disponible_mes_m3;
}
