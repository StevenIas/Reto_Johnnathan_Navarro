import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';

import { NumeroPipe } from '../../../../shared/pipes/numero.pipe';
import { Ajuste, ajustesPara, franjasInsuficientes } from '../../services/ajustes';
import { ResultadoSolicitud } from '../../services/turnos.store';
import { volumenM3 } from '../../validators/reglas-turno';

/** Muestra si el turno quedó programado o por qué no, qué cambió y los ajustes de un clic. */
@Component({
  selector: 'app-resultado-solicitud',
  imports: [NumeroPipe],
  templateUrl: './resultado-solicitud.component.html',
  styleUrl: './resultado-solicitud.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResultadoSolicitudComponent {
  readonly resultado = input.required<ResultadoSolicitud>();
  readonly ajustar = output<Ajuste['cambios']>();

  protected readonly rechazo = computed(() => {
    const r = this.resultado();
    return r.tipo === 'rechazado' ? r : null;
  });

  protected readonly cambios = computed(() => {
    const r = this.rechazo();
    return r && r.rechazo.motivo === 'CAPACIDAD' ? franjasInsuficientes(r.rechazo.disponibilidad, r.solicitud) : [];
  });

  protected readonly volumenPedido = computed(() => {
    const r = this.rechazo();
    return r ? volumenM3(r.solicitud.caudal_lps, r.solicitud.horas) : 0;
  });

  protected readonly ajustes = computed(() => {
    const r = this.rechazo();
    return r ? ajustesPara(r.rechazo, r.solicitud) : [];
  });

  protected hora(iso: string): string {
    return iso.slice(11, 16);
  }
}
