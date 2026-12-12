import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';

import { SesionService } from './core/sesion/sesion.service';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class App {
  protected readonly sesion = inject(SesionService);

  protected cambiarUsuario(evento: Event): void {
    const usuarioId = (evento.target as HTMLSelectElement).value;
    if (usuarioId) {
      this.sesion.iniciar(usuarioId);
    } else {
      this.sesion.cerrar();
    }
  }
}
