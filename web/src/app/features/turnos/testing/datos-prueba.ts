import { Disponibilidad, Franja, Rechazo, Turno } from '../models/turno.models';

const dosDigitos = (n: number) => n.toString().padStart(2, '0');

/** Disponibilidad de prueba: 24 franjas con `libre` por defecto y valores puntuales por hora. */
export function disponibilidad(
  fecha: string,
  opciones: { libre?: number; porHora?: Record<number, number>; volumen?: number; turnos?: Turno[] } = {},
): Disponibilidad {
  const franjas: Franja[] = Array.from({ length: 24 }, (_, h) => ({
    hora: `${dosDigitos(h)}:00`,
    caudal_libre_lps: opciones.porHora?.[h] ?? opciones.libre ?? 120,
  }));

  return {
    predio: 'GA-0714',
    lateral: 'L-07',
    fecha,
    calculado_en: '2026-11-23T06:00:04-05:00',
    franjas,
    mis_turnos: opciones.turnos ?? [],
    volumen_disponible_mes_m3: opciones.volumen ?? 11000,
  };
}

export function turno(inicio: string, fin: string, caudal: number, volumen: number): Turno {
  return {
    id: '01a26aa0-87eb-705b-a67b-daa21dc81ad6',
    predio: 'GA-0714',
    inicio,
    fin,
    caudal_lps: caudal,
    volumen_m3: volumen,
    estado: 'PROGRAMADO',
    registrado_en: '2026-11-23T06:00:05-05:00',
  };
}

export function rechazo(motivo: Rechazo['motivo'], d: Disponibilidad, mensaje = 'No cabe.'): Rechazo {
  return { motivo, mensaje, disponibilidad: d };
}
