import { UsuarioDePrueba } from '../app/core/sesion/sesion.models';

/**
 * SOLO DESARROLLO: usuarios del enunciado (sección 4.1) para simular la sesión.
 * Representa lo que traería el token de cada usuario; no se incluye en el build de producción.
 */
export const environment = {
  production: false,
  usuariosDePrueba: [
    { usuarioId: 'U-12', predios: ['GA-0703'] },
    { usuarioId: 'U-27', predios: ['GA-0705'] },
    { usuarioId: 'U-31', predios: ['GA-0707', 'GA-0709'] },
    { usuarioId: 'U-44', predios: ['GA-0711'] },
    { usuarioId: 'U-52', predios: ['GA-0714'] },
    { usuarioId: 'U-58', predios: ['GA-0716'] },
    { usuarioId: 'U-63', predios: ['GA-0718'] },
  ] as readonly UsuarioDePrueba[],
};
