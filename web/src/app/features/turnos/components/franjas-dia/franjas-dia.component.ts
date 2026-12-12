import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';

import { Franja } from '../../models/turno.models';

/** Tabla de 24 franjas con el caudal que el predio aún puede pedir; resalta las horas de la solicitud. */
@Component({
  selector: 'app-franjas-dia',
  templateUrl: './franjas-dia.component.html',
  styleUrl: './franjas-dia.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class FranjasDiaComponent {
  readonly franjas = input.required<readonly Franja[]>();
  readonly titulo = input.required<string>();
  readonly horasSeleccionadas = input<readonly number[]>([]);
  readonly caudalPedido = input<number | null>(null);

  private readonly seleccion = computed(() => new Set(this.horasSeleccionadas()));

  protected seleccionada(indice: number): boolean {
    return this.seleccion().has(indice);
  }

  protected insuficiente(indice: number, franja: Franja): boolean {
    const pedido = this.caudalPedido();
    return this.seleccionada(indice) && pedido !== null && franja.caudal_libre_lps < pedido;
  }
}
