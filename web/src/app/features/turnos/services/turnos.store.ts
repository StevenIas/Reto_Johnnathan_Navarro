import { HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject, signal } from '@angular/core';
import { firstValueFrom } from 'rxjs';

import { ErrorCampo, erroresDeCampo, mensajeGeneral } from '../../../core/http/problem-details';
import { Disponibilidad, Rechazo, SolicitarTurnoRequest, Turno } from '../models/turno.models';
import { SemanaAbierta, calcularSemanaAbierta } from '../validators/semana-abierta';
import { SolicitudEnCurso } from './ajustes';
import { TurnosApiService } from './turnos-api.service';

export type ResultadoSolicitud =
  | { readonly tipo: 'programado'; readonly turno: Turno }
  | { readonly tipo: 'rechazado'; readonly rechazo: Rechazo; readonly solicitud: SolicitudEnCurso }
  | { readonly tipo: 'error'; readonly mensaje: string };

/**
 * Estado de la pantalla de turnos con signals. Se provee en la página: al salir de ella
 * (o al cambiar de usuario) el estado se descarta y no queda información del usuario anterior.
 */
@Injectable()
export class TurnosStore {
  private readonly api = inject(TurnosApiService);
  /** Descarta respuestas viejas si el usuario cambia de día o de predio antes de que lleguen (3G). */
  private consultaActual = 0;

  readonly semana = signal<SemanaAbierta | null>(null);
  readonly semanaCalculada = signal(false);
  readonly disponibilidad = signal<Disponibilidad | null>(null);
  readonly cargando = signal(false);
  readonly errorCarga = signal<string | null>(null);
  readonly enviando = signal(false);
  readonly resultado = signal<ResultadoSolicitud | null>(null);
  readonly erroresServidor = signal<readonly ErrorCampo[]>([]);

  reiniciar(): void {
    this.consultaActual++;
    this.semana.set(null);
    this.semanaCalculada.set(false);
    this.disponibilidad.set(null);
    this.cargando.set(false);
    this.errorCarga.set(null);
    this.resultado.set(null);
    this.erroresServidor.set([]);
  }

  /**
   * Primera consulta del predio: con la hora del servidor (calculado_en) se obtiene la semana abierta
   * y se carga su primer día. Devuelve la semana para que la página fije el día del formulario.
   */
  async seleccionarPredio(predio: string, hoy: string): Promise<SemanaAbierta | null> {
    this.reiniciar();
    const inicial = await this.consultar(predio, hoy);
    if (!inicial) {
      return null;
    }

    const semana = calcularSemanaAbierta(inicial.calculado_en);
    this.semana.set(semana);
    this.semanaCalculada.set(true);
    if (!semana) {
      return null;
    }

    if (inicial.fecha === semana.dias[0]) {
      this.disponibilidad.set(inicial);
    } else {
      await this.cargarDia(predio, semana.dias[0]);
    }
    return semana;
  }

  async cargarDia(predio: string, fecha: string): Promise<void> {
    const disponibilidad = await this.consultar(predio, fecha);
    if (disponibilidad) {
      this.disponibilidad.set(disponibilidad);
    }
  }

  async solicitar(solicitud: SolicitarTurnoRequest, enCurso: SolicitudEnCurso): Promise<void> {
    this.enviando.set(true);
    this.resultado.set(null);
    this.erroresServidor.set([]);

    try {
      const turno = await firstValueFrom(this.api.solicitar(solicitud));
      this.resultado.set({ tipo: 'programado', turno });
      await this.cargarDia(solicitud.predio, enCurso.fecha);
    } catch (e) {
      this.manejarErrorDeSolicitud(e, enCurso);
    } finally {
      this.enviando.set(false);
    }
  }

  private manejarErrorDeSolicitud(e: unknown, enCurso: SolicitudEnCurso): void {
    if (!(e instanceof HttpErrorResponse)) {
      this.resultado.set({ tipo: 'error', mensaje: 'No se pudo completar la operación. Intente de nuevo.' });
      return;
    }

    if (e.status === 409 && e.error?.motivo && e.error?.disponibilidad) {
      const rechazo = e.error as Rechazo;
      this.consultaActual++;
      this.disponibilidad.set(rechazo.disponibilidad);
      this.resultado.set({ tipo: 'rechazado', rechazo, solicitud: enCurso });
      return;
    }

    const errores = e.status === 400 ? erroresDeCampo(e) : [];
    if (errores.length > 0) {
      this.erroresServidor.set(errores);
      return;
    }

    this.resultado.set({ tipo: 'error', mensaje: mensajeGeneral(e) });
  }

  private async consultar(predio: string, fecha: string): Promise<Disponibilidad | null> {
    const consulta = ++this.consultaActual;
    this.cargando.set(true);
    this.errorCarga.set(null);

    try {
      const disponibilidad = await firstValueFrom(this.api.consultarDisponibilidad(predio, fecha));
      return consulta === this.consultaActual ? disponibilidad : null;
    } catch (e) {
      if (consulta === this.consultaActual) {
        this.errorCarga.set(
          e instanceof HttpErrorResponse ? mensajeGeneral(e) : 'No se pudo cargar la disponibilidad.',
        );
      }
      return null;
    } finally {
      if (consulta === this.consultaActual) {
        this.cargando.set(false);
      }
    }
  }
}
