import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

import { SesionService } from './sesion.service';

/** Agrega "Authorization: Bearer <usuario>" (sesión simulada) solo a las llamadas de la propia API. */
export const sesionInterceptor: HttpInterceptorFn = (req, next) => {
  const sesion = inject(SesionService).sesion();
  if (!sesion || !req.url.startsWith('/api/')) {
    return next(req);
  }

  return next(req.clone({ setHeaders: { Authorization: `Bearer ${sesion.usuarioId}` } }));
};
