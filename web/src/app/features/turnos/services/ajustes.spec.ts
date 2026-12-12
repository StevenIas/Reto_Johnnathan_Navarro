import { disponibilidad, rechazo } from '../testing/datos-prueba';
import { ajustesPara, caudalMaximoEn, franjasInsuficientes, horasDeLaSolicitud } from './ajustes';

describe('ajustes tras un 409', () => {
  it('horasDeLaSolicitud_TurnoQuePasaLaMedianoche_SoloLasHorasDelDia', () => {
    const d = disponibilidad('2026-12-01');

    expect(horasDeLaSolicitud(d, { fecha: '2026-12-01', hora: 20, horas: 8 })).toEqual([20, 21, 22, 23]);
  });

  it('horasDeLaSolicitud_OtroDia_NoResaltaNada', () => {
    expect(horasDeLaSolicitud(disponibilidad('2026-12-01'), { fecha: '2026-12-02', hora: 8, horas: 2 })).toEqual([]);
  });

  it('caudalMaximoEn_VariasHoras_DevuelveElMenor', () => {
    const d = disponibilidad('2026-12-01', { porHora: { 12: 97, 13: 105 } });

    expect(caudalMaximoEn(d, [12, 13])).toBe(97);
  });

  it('ajustesPara_CapacidadS2_SugiereUsar97', () => {
    // S2: GA-0718 pide 100 L/s de 12:00 a 14:00; ahora solo caben 97.
    const d = disponibilidad('2026-12-01', { porHora: { 12: 97, 13: 97 } });
    const s = { fecha: '2026-12-01', hora: 12, horas: 2, caudal_lps: 100 };

    expect(ajustesPara(rechazo('CAPACIDAD', d), s)).toEqual([{ etiqueta: 'Usar 97 L/s', cambios: { caudal_lps: 97 } }]);
    expect(franjasInsuficientes(d, s).map((f) => f.hora)).toEqual(['12:00', '13:00']);
  });

  it('ajustesPara_CapacidadSinCaudalPedible_NoSugiereNada', () => {
    const d = disponibilidad('2026-12-01', { porHora: { 12: 0 } });

    expect(ajustesPara(rechazo('CAPACIDAD', d), { fecha: '2026-12-01', hora: 12, horas: 1, caudal_lps: 50 })).toEqual([]);
  });

  it('ajustesPara_CuotaS4_SugiereMenosHorasOMenosCaudal', () => {
    // S4: le quedan 720 m³; 30 L/s × 8 h = 864 m³. Caben 6 h a 30 L/s o 25 L/s por 8 h.
    const d = disponibilidad('2026-12-01', { volumen: 720 });

    expect(ajustesPara(rechazo('CUOTA', d), { fecha: '2026-12-01', hora: 20, horas: 8, caudal_lps: 30 })).toEqual([
      { etiqueta: 'Usar 6 horas', cambios: { horas: 6 } },
      { etiqueta: 'Usar 25 L/s', cambios: { caudal_lps: 25 } },
    ]);
  });

  it('ajustesPara_CuotaExacta_NoPierdePorPuntoFlotante', () => {
    // 720 m³ / (50 L/s × 3,6) = 4 h exactas.
    const d = disponibilidad('2026-12-01', { volumen: 720 });

    const ajustes = ajustesPara(rechazo('CUOTA', d), { fecha: '2026-12-01', hora: 8, horas: 5, caudal_lps: 50 });

    expect(ajustes[0]).toEqual({ etiqueta: 'Usar 4 horas', cambios: { horas: 4 } });
  });

  it('ajustesPara_SolapePredio_NoSugiereAjustes', () => {
    const d = disponibilidad('2026-12-01');

    expect(ajustesPara(rechazo('SOLAPE_PREDIO', d), { fecha: '2026-12-01', hora: 8, horas: 2, caudal_lps: 50 })).toEqual([]);
  });
});
