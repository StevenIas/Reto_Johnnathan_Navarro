import { HttpErrorResponse } from '@angular/common/http';

/** Error de validación por campo que devuelve la API en 400: { "errores": [ { campo, mensaje } ] }. */
export interface ErrorCampo {
  readonly campo: string;
  readonly mensaje: string;
}

export function erroresDeCampo(error: HttpErrorResponse): ErrorCampo[] {
  const errores: unknown = error.error?.errores;
  if (!Array.isArray(errores)) {
    return [];
  }

  return errores.filter(
    (e): e is ErrorCampo => typeof e?.campo === 'string' && typeof e?.mensaje === 'string',
  );
}

/** Mensaje general para errores sin detalle por campo. Nunca muestra el cuerpo crudo del servidor. */
export function mensajeGeneral(error: HttpErrorResponse): string {
  switch (error.status) {
    case 0:
      return 'Sin conexión. Sus datos siguen en el formulario; intente de nuevo cuando tenga señal.';
    case 401:
      return 'Su sesión no es válida. Vuelva a iniciar sesión.';
    case 403:
      return 'Solo puede operar los predios de su sesión.';
    default:
      return 'No se pudo completar la operación. Intente de nuevo.';
  }
}
