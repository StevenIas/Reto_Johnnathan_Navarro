import { UsuarioDePrueba } from '../app/core/sesion/sesion.models';

/**
 * Producción: no hay usuarios de prueba. La sesión y los predios del usuario
 * deben venir de la identidad corporativa (claims del token).
 */
export const environment = {
  production: true,
  usuariosDePrueba: [] as readonly UsuarioDePrueba[],
};
