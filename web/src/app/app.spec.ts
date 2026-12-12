import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { App } from './app';
import { SesionService, USUARIOS_DE_PRUEBA } from './core/sesion/sesion.service';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [
        provideRouter([]),
        { provide: USUARIOS_DE_PRUEBA, useValue: [{ usuarioId: 'U-52', predios: ['GA-0714'] }] },
      ],
    }).compileComponents();
  });

  it('render_Inicial_MuestraTituloYRegionPrincipal', async () => {
    // Arrange
    const fixture = TestBed.createComponent(App);

    // Act
    await fixture.whenStable();
    const compiled = fixture.nativeElement as HTMLElement;

    // Assert
    expect(compiled.querySelector('h1')?.textContent).toContain('Turnos de riego');
    expect(compiled.querySelector('main')).not.toBeNull();
  });

  it('cambiarUsuario_EligeUsuario_IniciaLaSesionSoloEnMemoria', async () => {
    // Arrange
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    const select = (fixture.nativeElement as HTMLElement).querySelector<HTMLSelectElement>('#usuario')!;

    // Act
    select.value = 'U-52';
    select.dispatchEvent(new Event('change'));

    // Assert
    expect(TestBed.inject(SesionService).sesion()?.usuarioId).toBe('U-52');
    expect(localStorage.length).toBe(0);
    expect(sessionStorage.length).toBe(0);
  });
});
