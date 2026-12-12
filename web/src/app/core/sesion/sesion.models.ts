export interface UsuarioDePrueba {
  readonly usuarioId: string;
  readonly predios: readonly string[];
}

/** Sesión activa: el usuario y los predios que puede operar. */
export type Sesion = UsuarioDePrueba;
