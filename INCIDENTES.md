# Incidente: Usuarios  GA-0713 y GA-0716 reportan menos caudal del programado

## Síntoma reportado
Usuarios informan que recibieron menos caudal del programado, recibieron poco más de la mitad del caudal programado y se vieron afectados los usuarios de los predios GA-0713 y GA-0716

La hipotesis del problema puede ser en la temporada seca los lunes pueden solicitar mas caudal, por lo tanto al martes no se ha recuperado completamente el caudal, ademas que se puede deber a un error de la api al cual pueda crear duplicados de turnos.

La idea es validar desde la API que un usuario solo pueda crear un solo turno, ademas de validar por bd la existencia del turno por usuario, si no tiene asignado un turno, permitir un registro, si existe duplicidad por concurrencia, el sistema solo permite el primer turno de dicho usuario en la fecha estipulada.