import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';

import { MENSAJES } from './reglas-turno';

/** Rechaza valores con decimales (la API exige enteros en horas y caudal_lps). */
export const entero: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  const valor = control.value;
  return valor === null || valor === '' || Number.isInteger(valor) ? null : { entero: true };
};

/**
 * Validador de grupo: el turno debe terminar dentro de la semana abierta.
 * @param dias días de la semana abierta (se leen en cada validación porque llegan después de la primera consulta).
 */
export function terminaDentroDeSemana(dias: () => readonly string[]): ValidatorFn {
  return (grupo: AbstractControl): ValidationErrors | null => {
    const dia: string | null = grupo.get('dia')?.value ?? null;
    const hora: number | null = grupo.get('hora')?.value ?? null;
    const horas: number | null = grupo.get('horas')?.value ?? null;
    const semana = dias();
    const indice = dia ? semana.indexOf(dia) : -1;

    if (indice < 0 || hora === null || horas === null || !Number.isInteger(horas)) {
      return null;
    }

    return indice * 24 + hora + horas > semana.length * 24 ? { fueraDeSemana: true } : null;
  };
}

/** Mensaje del primer error de un control, con los mismos textos que la API. */
export function mensajeDeError(campo: 'dia' | 'hora' | 'horas' | 'caudal_lps', errores: ValidationErrors | null): string | null {
  if (!errores) {
    return null;
  }
  if (errores['servidor']) {
    return errores['servidor'] as string;
  }
  if (errores['entero']) {
    return MENSAJES.entero;
  }

  switch (campo) {
    case 'dia':
      return errores['required'] ? MENSAJES.diaRequerido : null;
    case 'hora':
      return errores['required'] ? MENSAJES.horaRequerida : null;
    case 'horas':
      if (errores['required']) return MENSAJES.horasRequeridas;
      if (errores['min'] || errores['max']) return MENSAJES.horasRango;
      return null;
    case 'caudal_lps':
      if (errores['required']) return MENSAJES.caudalRequerido;
      if (errores['min']) return MENSAJES.caudalMinimo;
      return null;
  }
}
