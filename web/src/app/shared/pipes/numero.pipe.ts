import { Pipe, PipeTransform } from '@angular/core';

const formato = new Intl.NumberFormat('es-CO', { maximumFractionDigits: 1 });

/** Número con formato colombiano (1.584; 299,4) sin registrar los datos de locale de Angular. */
@Pipe({ name: 'numero' })
export class NumeroPipe implements PipeTransform {
  transform(valor: number | null | undefined): string {
    return valor == null ? '' : formato.format(valor);
  }
}
