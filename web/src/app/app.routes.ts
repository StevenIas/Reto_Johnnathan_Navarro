import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', loadChildren: () => import('./features/turnos/turnos.routes').then((m) => m.TURNOS_ROUTES) },
  { path: '**', redirectTo: '' },
];
