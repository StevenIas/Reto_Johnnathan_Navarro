import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, TestRequest, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import axe from 'axe-core';

import { sesionInterceptor } from '../../../core/sesion/sesion.interceptor';
import { SesionService, USUARIOS_DE_PRUEBA } from '../../../core/sesion/sesion.service';
import { Disponibilidad } from '../models/turno.models';
import { disponibilidad, rechazo, turno } from '../testing/datos-prueba';
import { TurnosPage } from './turnos.page';

const URL_DISPONIBILIDAD = '/api/v1/predios/GA-0714/disponibilidad';

describe('TurnosPage', () => {
  let fixture: ComponentFixture<TurnosPage>;
  let http: HttpTestingController;
  let elemento: HTMLElement;

  /** Deja correr las promesas pendientes (respuestas HTTP ya resueltas) y re-renderiza. */
  async function esperar(): Promise<void> {
    await new Promise((resolver) => setTimeout(resolver));
    fixture.detectChanges();
    await fixture.whenStable();
  }

  function pendienteDisponibilidad(): TestRequest {
    return http.expectOne((r) => r.url === URL_DISPONIBILIDAD);
  }

  async function responder(peticion: TestRequest, cuerpo: Disponibilidad): Promise<void> {
    peticion.flush(cuerpo);
    await esperar();
  }

  function escribir(selector: string, valor: string): void {
    const input = elemento.querySelector<HTMLInputElement>(selector)!;
    input.value = valor;
    input.dispatchEvent(new Event('input'));
  }

  function texto(): string {
    return elemento.textContent ?? '';
  }

  async function enviar(): Promise<void> {
    elemento.querySelector<HTMLButtonElement>('button[type="submit"]')!.click();
    await esperar();
  }

  /** Inicia sesión como U-52 y responde la consulta inicial (hoy) y la del primer día de la semana. */
  async function abrirPantalla(primerDia: Disponibilidad = disponibilidad('2026-11-30')): Promise<void> {
    TestBed.inject(SesionService).iniciar('U-52');
    await esperar();

    const inicial = pendienteDisponibilidad();
    expect(inicial.request.headers.get('Authorization')).toBe('Bearer U-52');
    await responder(inicial, disponibilidad('2026-12-12'));

    const dia = pendienteDisponibilidad();
    expect(dia.request.params.get('fecha')).toBe('2026-11-30');
    await responder(dia, primerDia);
  }

  /** Elige el 1 de diciembre (carga su disponibilidad) y llena hora, horas y caudal. */
  async function llenarSolicitud(hora: number, horas: string, caudal: string, d1 = disponibilidad('2026-12-01')) {
    elemento.querySelector<HTMLInputElement>('#dia-2026-12-01')!.click();
    await esperar();
    await responder(pendienteDisponibilidad(), d1);

    fixture.componentInstance.form.controls.hora.setValue(hora);
    escribir('#horas', horas);
    escribir('#caudal', caudal);
    await esperar();
  }

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TurnosPage],
      providers: [
        provideHttpClient(withInterceptors([sesionInterceptor])),
        provideHttpClientTesting(),
        { provide: USUARIOS_DE_PRUEBA, useValue: [{ usuarioId: 'U-52', predios: ['GA-0714'] }] },
      ],
    }).compileComponents();

    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(TurnosPage);
    elemento = fixture.nativeElement as HTMLElement;
    document.body.appendChild(elemento);
    await esperar();
  });

  afterEach(() => {
    http.verify();
    elemento.remove();
  });

  it('sinSesion_MuestraEstadoVacioYNoLlamaALaApi', () => {
    expect(texto()).toContain('Elija su usuario');
    http.expectNone(() => true);
  });

  it('abrir_ConSesion_MuestraLos7DiasYLas24Franjas', async () => {
    await abrirPantalla(disponibilidad('2026-11-30', { porHora: { 8: 97 } }));

    expect(elemento.querySelectorAll('input[type="radio"]').length).toBe(7);
    expect(elemento.querySelectorAll('tbody tr').length).toBe(24);
    expect(texto()).toContain('97 L/s');
    expect(texto()).toContain('11.000 m³');
  });

  it('solicitar_ConCamposInvalidos_MuestraErrorPorCampoYNoEnvia', async () => {
    // Arrange
    await abrirPantalla();
    await llenarSolicitud(8, '25', '19');

    // Act
    await enviar();

    // Assert
    expect(texto()).toContain('Las horas deben estar entre 1 y 24.');
    expect(texto()).toContain('El caudal mínimo es 20 L/s.');
    expect(elemento.querySelector('#horas')!.getAttribute('aria-invalid')).toBe('true');
    expect(elemento.querySelector('#horas')!.getAttribute('aria-describedby')).toBe('error-horas');
    expect(document.activeElement?.id).toBe('horas');
    http.expectNone({ method: 'POST' });
  });

  it('solicitar_Programado_MuestraVolumenYRecargaLaDisponibilidad', async () => {
    // Arrange
    await abrirPantalla();
    await llenarSolicitud(8, '4', '110');

    // Act
    await enviar();
    const post = http.expectOne({ method: 'POST', url: '/api/v1/turnos' });
    expect(post.request.body).toEqual({
      predio: 'GA-0714',
      inicio: '2026-12-01T08:00:00-05:00',
      horas: 4,
      caudal_lps: 110,
    });
    post.flush(turno('2026-12-01T08:00:00-05:00', '2026-12-01T12:00:00-05:00', 110, 1584), {
      status: 201,
      statusText: 'Created',
    });
    await esperar();
    await responder(pendienteDisponibilidad(), disponibilidad('2026-12-01', {
      turnos: [turno('2026-12-01T08:00:00-05:00', '2026-12-01T12:00:00-05:00', 110, 1584)],
    }));

    // Assert
    expect(texto()).toContain('Turno programado');
    expect(texto()).toContain('1.584 m³');
    expect(texto()).toContain('08:00–12:00');
  });

  it('solicitar_RechazoPorCapacidad_ConservaLosDatosYPermiteAjustarConUnClic', async () => {
    // Arrange: S2, la franja de 12:00 bajó a 97 L/s.
    await abrirPantalla();
    await llenarSolicitud(12, '2', '100');

    // Act
    await enviar();
    http.expectOne({ method: 'POST' }).flush(
      rechazo('CAPACIDAD', disponibilidad('2026-12-01', { porHora: { 12: 97, 13: 97 } }), 'El lateral no tiene caudal suficiente.'),
      { status: 409, statusText: 'Conflict' },
    );
    await esperar();

    // Assert: ve qué cambió y la solicitud sigue escrita.
    expect(texto()).toContain('El lateral no tiene caudal suficiente.');
    expect(texto()).toContain('A las 12:00 ahora puede pedir 97 L/s');
    expect(fixture.componentInstance.form.controls.caudal_lps.value).toBe(100);
    expect(fixture.componentInstance.form.controls.horas.value).toBe(2);

    // Act: ajuste de un clic.
    const ajustar = [...elemento.querySelectorAll('button')].find((b) => b.textContent?.includes('Usar 97 L/s'))!;
    ajustar.click();
    await esperar();

    // Assert
    expect(fixture.componentInstance.form.controls.caudal_lps.value).toBe(97);
    expect(fixture.componentInstance.form.controls.hora.value).toBe(12);
  });

  it('solicitar_ErrorDeValidacionDelServidor_LoMuestraJuntoAlCampo', async () => {
    // Arrange
    await abrirPantalla();
    await llenarSolicitud(8, '4', '121');

    // Act
    await enviar();
    http.expectOne({ method: 'POST' }).flush(
      { errores: [{ campo: 'caudal_lps', mensaje: 'El caudal máximo de la compuerta del predio es 120 L/s.' }] },
      { status: 400, statusText: 'Bad Request' },
    );
    await esperar();

    // Assert
    expect(elemento.querySelector('#error-caudal')?.textContent).toContain('El caudal máximo de la compuerta del predio es 120 L/s.');
    expect(elemento.querySelector('#caudal')!.getAttribute('aria-invalid')).toBe('true');
  });

  it('solicitar_SinConexion_AvisaYConservaLosDatos', async () => {
    await abrirPantalla();
    await llenarSolicitud(8, '4', '110');

    await enviar();
    http.expectOne({ method: 'POST' }).error(new ProgressEvent('error'), { status: 0 });
    await esperar();

    expect(texto()).toContain('Sin conexión');
    expect(fixture.componentInstance.form.controls.caudal_lps.value).toBe(110);
  });

  it('accesibilidad_PantallaConDatosYErrores_SinViolacionesAxe', async () => {
    // Arrange: pantalla con tabla, errores visibles y resultado de rechazo.
    await abrirPantalla();
    await llenarSolicitud(12, '2', '100');
    await enviar();
    http.expectOne({ method: 'POST' }).flush(
      rechazo('CAPACIDAD', disponibilidad('2026-12-01', { porHora: { 12: 97 } })),
      { status: 409, statusText: 'Conflict' },
    );
    await esperar();

    // Act: color-contrast no se puede medir en jsdom (no renderiza); los colores se eligieron ≥ 4,5:1.
    const resultado = await axe.run(elemento, {
      runOnly: { type: 'tag', values: ['wcag2a', 'wcag2aa', 'wcag21a', 'wcag21aa', 'wcag22aa'] },
      rules: { 'color-contrast': { enabled: false } },
    });

    // Assert
    expect(resultado.violations.map((v) => `${v.id}: ${v.help}`)).toEqual([]);
  });
});
