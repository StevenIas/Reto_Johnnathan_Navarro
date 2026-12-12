import { FormControl, FormGroup, Validators } from '@angular/forms';

import { MENSAJES, REGLAS_TURNO, volumenM3 } from './reglas-turno';
import { entero, mensajeDeError, terminaDentroDeSemana } from './turno.validators';

const SEMANA = ['2026-11-30', '2026-12-01', '2026-12-02', '2026-12-03', '2026-12-04', '2026-12-05', '2026-12-06'];

function horas(valor: number | null) {
  return new FormControl(valor, [
    Validators.required,
    Validators.min(REGLAS_TURNO.horasMinimas),
    Validators.max(REGLAS_TURNO.horasMaximas),
    entero,
  ]);
}

function caudal(valor: number | null) {
  return new FormControl(valor, [Validators.required, Validators.min(REGLAS_TURNO.caudalMinimoLps), entero]);
}

function grupo(dia: string, hora: number, h: number) {
  return new FormGroup(
    { dia: new FormControl(dia), hora: new FormControl(hora), horas: new FormControl(h) },
    { validators: terminaDentroDeSemana(() => SEMANA) },
  );
}

describe('validadores del turno (mismas reglas que la API)', () => {
  it.each([1, 24])('horas_%i_EsValida', (valor) => {
    expect(horas(valor).valid).toBe(true);
  });

  it.each([0, 25])('horas_%i_FueraDeRangoConMensajeDeLaApi', (valor) => {
    expect(mensajeDeError('horas', horas(valor).errors)).toBe('Las horas deben estar entre 1 y 24.');
  });

  it('horas_ConDecimales_PideEntero', () => {
    expect(mensajeDeError('horas', horas(4.5).errors)).toBe(MENSAJES.entero);
  });

  it('horas_Vacia_PideelValor', () => {
    expect(mensajeDeError('horas', horas(null).errors)).toBe(MENSAJES.horasRequeridas);
  });

  it('caudal_20_EsValido', () => {
    expect(caudal(20).valid).toBe(true);
  });

  it('caudal_19_MuestraElMismoMensajeQueLaApi', () => {
    expect(mensajeDeError('caudal_lps', caudal(19).errors)).toBe('El caudal mínimo es 20 L/s.');
  });

  it('terminaDentroDeSemana_DomingoA20Con4Horas_TerminaA24YEsValido', () => {
    expect(grupo('2026-12-06', 20, 4).hasError('fueraDeSemana')).toBe(false);
  });

  it('terminaDentroDeSemana_DomingoA20Con5Horas_FueraDeLaSemana', () => {
    expect(grupo('2026-12-06', 20, 5).hasError('fueraDeSemana')).toBe(true);
  });

  it('terminaDentroDeSemana_TurnoQuePasaLaMedianocheEntreSemana_EsValido', () => {
    expect(grupo('2026-12-01', 20, 8).hasError('fueraDeSemana')).toBe(false);
  });

  it('mensajeDeError_ErrorDelServidor_TienePrioridad', () => {
    expect(mensajeDeError('caudal_lps', { servidor: 'El caudal máximo de la compuerta del predio es 120 L/s.' }))
      .toBe('El caudal máximo de la compuerta del predio es 120 L/s.');
  });

  it('volumenM3_110Por4Horas_Es1584', () => {
    expect(volumenM3(110, 4)).toBe(1584);
    expect(volumenM3(97, 2)).toBe(698.4);
  });
});
