import { Injectable, InjectionToken, inject, signal } from '@angular/core';

import { environment } from '../../../environments/environment';
import { Sesion, UsuarioDePrueba } from './sesion.models';

export const USUARIOS_DE_PRUEBA = new InjectionToken<readonly UsuarioDePrueba[]>('USUARIOS_DE_PRUEBA', {
  providedIn: 'root',
  factory: () => environment.usuariosDePrueba,
});

/**
 * Sesión SIMULADA. Vive solo en memoria (signal): no se guarda en localStorage ni sessionStorage,
 * así al cerrar o recargar la pestaña en un celular compartido no queda rastro del usuario.
 * Con identidad corporativa, `iniciar` se reemplaza por el flujo de login y los predios salen del token.
 */
@Injectable({ providedIn: 'root' })
export class SesionService {
  readonly usuariosDePrueba = inject(USUARIOS_DE_PRUEBA);

  private readonly _sesion = signal<Sesion | null>(null);
  readonly sesion = this._sesion.asReadonly();

  iniciar(usuarioId: string): void {
    const usuario = this.usuariosDePrueba.find((u) => u.usuarioId === usuarioId) ?? null;
    this._sesion.set(usuario);
  }

  cerrar(): void {
    this._sesion.set(null);
  }
}
