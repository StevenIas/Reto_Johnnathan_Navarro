import {
  ChangeDetectionStrategy,
  ChangeDetectorRef,
  Component,
  ElementRef,
  Injector,
  afterNextRender,
  computed,
  effect,
  inject,
  untracked,
} from '@angular/core';
import { takeUntilDestroyed, toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { map } from 'rxjs';

import { Sesion } from '../../../core/sesion/sesion.models';
import { SesionService } from '../../../core/sesion/sesion.service';
import { NumeroPipe } from '../../../shared/pipes/numero.pipe';
import { FranjasDiaComponent } from '../components/franjas-dia/franjas-dia.component';
import { ResultadoSolicitudComponent } from '../components/resultado-solicitud/resultado-solicitud.component';
import { Ajuste, SolicitudEnCurso, caudalMaximoEn, excedeCuota, horasDeLaSolicitud } from '../services/ajustes';
import { TurnosStore } from '../services/turnos.store';
import { MENSAJES, OFFSET_NEGOCIO, REGLAS_TURNO, volumenM3 } from '../validators/reglas-turno';
import { etiquetaDia } from '../validators/semana-abierta';
import { entero, mensajeDeError, terminaDentroDeSemana } from '../validators/turno.validators';

type CampoTurno = 'dia' | 'hora' | 'horas' | 'caudal_lps';

/** Campo de la API → control del formulario (el error de "inicio" se muestra en la hora). */
const CAMPO_API_A_CONTROL: Record<string, 'predio' | CampoTurno> = {
  predio: 'predio',
  inicio: 'hora',
  horas: 'horas',
  caudal_lps: 'caudal_lps',
};

const dosDigitos = (n: number) => n.toString().padStart(2, '0');

function hoyLocal(): string {
  const hoy = new Date();
  return `${hoy.getFullYear()}-${dosDigitos(hoy.getMonth() + 1)}-${dosDigitos(hoy.getDate())}`;
}

@Component({
  selector: 'app-turnos-page',
  imports: [ReactiveFormsModule, FranjasDiaComponent, ResultadoSolicitudComponent, NumeroPipe],
  providers: [TurnosStore],
  templateUrl: './turnos.page.html',
  styleUrl: './turnos.page.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TurnosPage {
  protected readonly store = inject(TurnosStore);
  protected readonly sesion = inject(SesionService);
  private readonly fb = inject(NonNullableFormBuilder);
  private readonly host = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly injector = inject(Injector);
  private readonly cdr = inject(ChangeDetectorRef);

  protected readonly reglas = REGLAS_TURNO;
  protected readonly horasDelDia = Array.from({ length: 24 }, (_, h) => h);
  protected readonly etiquetaDia = etiquetaDia;
  protected readonly dosDigitos = dosDigitos;

  readonly form = this.fb.group(
    {
      predio: this.fb.control<string | null>(null, Validators.required),
      dia: this.fb.control<string | null>(null, Validators.required),
      hora: this.fb.control<number | null>(null, Validators.required),
      horas: this.fb.control<number | null>(null, [
        Validators.required,
        Validators.min(REGLAS_TURNO.horasMinimas),
        Validators.max(REGLAS_TURNO.horasMaximas),
        entero,
      ]),
      caudal_lps: this.fb.control<number | null>(null, [
        Validators.required,
        Validators.min(REGLAS_TURNO.caudalMinimoLps),
        entero,
      ]),
    },
    { validators: terminaDentroDeSemana(() => this.store.semana()?.dias ?? []) },
  );

  private readonly valor = toSignal(this.form.valueChanges.pipe(map(() => this.form.getRawValue())), {
    initialValue: this.form.getRawValue(),
  });

  protected readonly horasResaltadas = computed(() => {
    const v = this.valor();
    return horasDeLaSolicitud(this.store.disponibilidad(), {
      fecha: v.dia ?? undefined,
      hora: v.hora ?? undefined,
      horas: v.horas ?? undefined,
    });
  });

  protected readonly volumenSolicitado = computed(() => {
    const v = this.valor();
    return v.caudal_lps && v.horas && Number.isInteger(v.caudal_lps) && Number.isInteger(v.horas)
      ? volumenM3(v.caudal_lps, v.horas)
      : null;
  });

  /** Aviso previo (no bloquea): con la disponibilidad mostrada, la solicitud no cabría. La API decide. */
  protected readonly avisos = computed(() => {
    const d = this.store.disponibilidad();
    const v = this.valor();
    if (!d || v.caudal_lps === null || v.horas === null || v.hora === null || !v.dia) {
      return [];
    }

    const avisos: string[] = [];
    const maximo = caudalMaximoEn(d, this.horasResaltadas());
    if (maximo !== null && v.caudal_lps > maximo) {
      avisos.push(
        maximo === 0
          ? 'Alguna de esas horas no está disponible; la solicitud será rechazada.'
          : `En esas horas puede pedir hasta ${maximo} L/s; con más caudal la solicitud será rechazada.`,
      );
    }
    const enCurso: SolicitudEnCurso = { fecha: v.dia, hora: v.hora, horas: v.horas, caudal_lps: v.caudal_lps };
    if (excedeCuota(d, enCurso)) {
      avisos.push('La solicitud supera el volumen que le queda este mes.');
    }
    return avisos;
  });

  constructor() {
    effect(() => {
      const sesion = this.sesion.sesion();
      untracked(() => this.iniciar(sesion));
    });

    this.form.controls.predio.valueChanges.pipe(takeUntilDestroyed()).subscribe((predio) => {
      if (predio) {
        void this.cambiarPredio(predio);
      }
    });

    this.form.controls.dia.valueChanges.pipe(takeUntilDestroyed()).subscribe((dia) => {
      const predio = this.form.controls.predio.value;
      if (predio && dia && dia !== this.store.disponibilidad()?.fecha) {
        void this.store.cargarDia(predio, dia);
      }
    });
  }

  protected error(campo: CampoTurno): string | null {
    const control = this.form.controls[campo];
    if (!control.touched) {
      return null;
    }
    const propio = mensajeDeError(campo, control.errors);
    if (propio) {
      return propio;
    }
    return campo === 'horas' && this.form.hasError('fueraDeSemana') ? MENSAJES.fueraDeSemana : null;
  }

  protected invalido(campo: CampoTurno): 'true' | null {
    return this.error(campo) ? 'true' : null;
  }

  protected caudalLibreA(hora: number): number | null {
    return this.store.disponibilidad()?.franjas[hora]?.caudal_libre_lps ?? null;
  }

  protected async solicitar(): Promise<void> {
    this.form.markAllAsTouched();
    if (this.form.invalid || this.store.enviando()) {
      this.enfocarPrimerError();
      return;
    }

    const v = this.form.getRawValue();
    const enCurso: SolicitudEnCurso = { fecha: v.dia!, hora: v.hora!, horas: v.horas!, caudal_lps: v.caudal_lps! };
    await this.store.solicitar(
      {
        predio: v.predio!,
        inicio: `${enCurso.fecha}T${dosDigitos(enCurso.hora)}:00:00${OFFSET_NEGOCIO}`,
        horas: enCurso.horas,
        caudal_lps: enCurso.caudal_lps,
      },
      enCurso,
    );

    this.aplicarErroresDelServidor();
    this.cdr.markForCheck();
  }

  /** Aplica un ajuste sugerido tras un 409 conservando el resto de la solicitud. */
  protected ajustar(cambios: Ajuste['cambios']): void {
    this.form.patchValue(cambios);
    const campo = cambios.caudal_lps !== undefined ? 'caudal' : 'horas';
    afterNextRender(() => this.host.nativeElement.querySelector<HTMLElement>(`#${campo}`)?.focus(), {
      injector: this.injector,
    });
  }

  private iniciar(sesion: Sesion | null): void {
    this.store.reiniciar();
    this.form.reset();
    if (sesion && sesion.predios.length > 0) {
      this.form.controls.predio.setValue(sesion.predios[0]);
    }
  }

  private async cambiarPredio(predio: string): Promise<void> {
    const semana = await this.store.seleccionarPredio(predio, hoyLocal());
    if (this.form.controls.predio.value !== predio) {
      return;
    }
    this.form.controls.dia.setValue(semana?.dias[0] ?? null);
    this.cdr.markForCheck();
  }

  private aplicarErroresDelServidor(): void {
    const errores = this.store.erroresServidor();
    if (errores.length === 0) {
      return;
    }

    for (const { campo, mensaje } of errores) {
      const control = this.form.get(CAMPO_API_A_CONTROL[campo] ?? '');
      if (control) {
        control.setErrors({ ...control.errors, servidor: mensaje });
        control.markAsTouched();
      }
    }
    this.enfocarPrimerError();
  }

  private enfocarPrimerError(): void {
    this.cdr.markForCheck();
    afterNextRender(
      () => this.host.nativeElement.querySelector<HTMLElement>('[aria-invalid="true"]')?.focus(),
      { injector: this.injector },
    );
  }
}
