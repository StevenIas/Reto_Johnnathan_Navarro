import { calcularSemanaAbierta, etiquetaDia } from './semana-abierta';

describe('calcularSemanaAbierta', () => {
  it('calcularSemanaAbierta_LunesALas0600_AbreLaSemanaSiguiente', () => {
    const semana = calcularSemanaAbierta('2026-11-23T06:00:04-05:00');

    expect(semana?.dias).toEqual([
      '2026-11-30', '2026-12-01', '2026-12-02', '2026-12-03', '2026-12-04', '2026-12-05', '2026-12-06',
    ]);
  });

  it('calcularSemanaAbierta_LunesALas0559_NoHaySemanaAbierta', () => {
    expect(calcularSemanaAbierta('2026-11-23T05:59:59-05:00')).toBeNull();
  });

  it('calcularSemanaAbierta_DomingoALas1759_SigueAbierta', () => {
    expect(calcularSemanaAbierta('2026-11-29T17:59:00-05:00')?.dias[0]).toBe('2026-11-30');
  });

  it('calcularSemanaAbierta_DomingoALas1800_QuedaCerrada', () => {
    expect(calcularSemanaAbierta('2026-11-29T18:00:00-05:00')).toBeNull();
  });

  it('calcularSemanaAbierta_TextoInvalido_DevuelveNull', () => {
    expect(calcularSemanaAbierta('no es fecha')).toBeNull();
  });

  it('etiquetaDia_FechaIso_MuestraDiaEnEspanol', () => {
    expect(etiquetaDia('2026-11-30')).toMatch(/lun.*30.*nov/i);
  });
});
