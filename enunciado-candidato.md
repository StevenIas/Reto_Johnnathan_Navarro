# Prueba técnica — Desarrollador de Software (full-stack) — DS-FS-20261119-lu8f

## 1. Antes de empezar

- Tienes 120 minutos desde que abres este documento. Registra en DECISIONES.md la hora de inicio, la hora en que terminaste la Parte 1 y la hora de fin.
- Lee todo el enunciado antes de empezar. Las tres partes son obligatorias.
- Tiempo sugerido: Parte 1 30 min · Parte 2 25 min · Parte 3 20 min · DECISIONES.md 12 min.
- Si el tiempo no alcanza, trabaja en este orden: Parte 1, Parte 2, Parte 3. Entrega lo que tengas y explica en DECISIONES.md qué faltó y cómo lo resolverías.
- No se espera: más de un corte vertical; diseño visual propio de alta fidelidad; despliegue en la nube; integración con proveedores reales de autenticación; más endpoints, pantallas o entidades de los indicados.
- Si algo es ambiguo, no preguntes: decide, documenta el supuesto en DECISIONES.md y sigue.
- Se valora la solución más adecuada para el contexto descrito: rendimiento, seguridad, mantenibilidad y buenas prácticas. Que funcione no basta.

## 2. Contexto de negocio

La Asociación de Usuarios del Distrito de Riego Valle de las Garzas (Usogarzas) reparte el agua del río entre 1.180 predios del sur del Tolima por 14 canales laterales. Cada usuario solicita turnos de riego desde su celular y los fontaneros abren y cierran las compuertas según la programación.

Cada lunes a las 06:00 se abre la solicitud de turnos de la semana siguiente; en temporada seca casi todos solicitan en los primeros minutos. Muchos usuarios usan el texto del celular en tamaño grande, pagan datos prepago y tienen señal 3G. Por conflictos entre vecinos, ningún usuario puede saber quién riega ni cuánto riegan los demás.

El corte nuevo reemplaza la aplicación actual (v1) y empieza por el lateral L-07.

## 3. Objetivo

Construir el corte vertical (API, persistencia y pantalla del celular) para consultar la disponibilidad y solicitar turnos de riego; analizar un incidente de la v1, registrar los riesgos y dejar el corte listo para que otros lo extiendan.

## 4. Datos iniciales y glosario

Estos son los únicos insumos de la prueba. No necesitas buscar información externa.

### 4.1 Datos de ejemplo

Distrito de riego Valle de las Garzas (Usogarzas), sur del Tolima: 1.180 predios, 14 laterales y unas 9.400 ha. Datos sintéticos. Todas las horas son de Colombia (America/Bogota).

Lateral L-07: 112 predios y capacidad de 300 L/s en la toma. Tramos (pueden ir como configuración):

| Tramo | Kilómetros | Factor de conducción |
|---|---|---|
| cabeza | 0 a 2 | 1.05 |
| medio | 2 a 5 | 1.10 |
| cola | 5 a 8 | 1.20 |

Predios de ejemplo:

| Predio | Usuario | Tramo | Área (ha) | Caudal máximo de la compuerta (L/s) | Asignación mensual (m³) |
|---|---|---|---|---|---|
| GA-0703 | U-12 | cabeza | 18.5 | 120 | 14000 |
| GA-0705 | U-27 | cabeza | 9.0 | 80 | 7000 |
| GA-0707 | U-31 | medio | 12.0 | 100 | 9500 |
| GA-0709 | U-31 | medio | 10.5 | 100 | 8500 |
| GA-0711 | U-44 | medio | 6.0 | 60 | 5400 |
| GA-0714 | U-52 | cola | 14.0 | 120 | 11000 |
| GA-0716 | U-58 | cola | 15.5 | 120 | 12000 |
| GA-0718 | U-63 | cola | 13.0 | 120 | 10500 |

El lunes 23 de noviembre de 2026 a las 06:00 se abrió la semana del 30 de noviembre al 6 de diciembre, que recibe solicitudes hasta el domingo 29 de noviembre a las 18:00. Estos son todos los turnos programados en L-07 para esa semana antes de las solicitudes de ejemplo:

| Turno | Predio | Inicio | Horas | Caudal (L/s) |
|---|---|---|---|---|
| T-1 | GA-0703 | 2026-12-01 04:00 | 6 | 100 |
| T-2 | GA-0709 | 2026-12-01 06:00 | 2 | 80 |
| T-3 | GA-0716 | 2026-12-01 10:00 | 6 | 100 |
| T-4 | GA-0705 | 2026-12-01 12:00 | 2 | 60 |
| T-5 | GA-0711 | 2026-12-01 14:00 | 6 | 50 |
| T-6 | GA-0711 | 2026-12-03 04:00 | 20 | 50 |

Solicitudes de ejemplo, que llegan en este orden después de las 06:00 de ese lunes, cada una con la sesión del usuario indicado:

| Solicitud | Usuario de la sesión | Predio | Inicio | Horas | Caudal (L/s) |
|---|---|---|---|---|---|
| S1 | U-52 | GA-0714 | 2026-12-01 08:00 | 4 | 110 |
| S2 | U-63 | GA-0718 | 2026-12-01 12:00 | 2 | 100 |
| S3 | U-31 | GA-0707 | 2026-12-01 06:00 | 2 | 90 |
| S4 | U-44 | GA-0711 | 2026-12-01 20:00 | 8 | 30 |
| S5 | U-52 | GA-0714 | 2026-12-01 12:00 | 2 | 97 |
| S6 | U-12 | GA-0716 | 2026-12-01 16:00 | 2 | 50 |

Operación: el distrito acumula 60.000 turnos. En L-07 llegaron 11 solicitudes en los primeros 15 minutos de la apertura de abril, 34 en la de junio y 139 en la del 3 de agosto.

Funcionamiento de la v1: para cada solicitud, la API consulta los turnos del lateral que se cruzan con ella, calcula la carga máxima en la toma y, si la carga más la solicitud cabe en la capacidad, inserta el turno. Corre con 8 procesos de trabajo (w) sobre una base de datos relacional. Cada domingo a las 23:00, una tarea valida la programación de la semana siguiente.

Registros de la v1 en 2026 para el lateral L-07 (servidor «api», tarea semanal «tarea», aplicación del fontanero «fon-02» y medidores de caudal «aforo»; horas de Colombia y caudales en L/s):

```text
06-07 23:00:03.511 tarea  VALIDACION lateral=L-07 semana=2026-06-08 carga_max_toma=281.0 capacidad=300 OK
08-02 23:00:03.902 tarea  VALIDACION lateral=L-07 semana=2026-08-03 carga_max_toma=318.5 capacidad=300 EXCEDE dia=2026-08-05 franja=06:00-08:00 notificacion=sin_destinatario
08-09 23:00:03.774 tarea  VALIDACION lateral=L-07 semana=2026-08-10 carga_max_toma=296.0 capacidad=300 OK
08-10 05:59:00.004 tarea  RESUMEN lateral=L-07 solicitudes_primeros_15_min 2026-04-06=11 2026-06-08=34 2026-07-27=131 2026-08-03=139
08-10 06:00:00.002 api    INFO apertura semana=2026-08-17 lateral=L-07 zona_horaria=America/Bogota aislamiento_bd=READ_COMMITTED workers=8
08-10 06:00:01.204 api    POST /v1/turnos 201 dur=598ms predio=GA-0716 franja=2026-08-18T06:00/12:00 caudal=105 caudal_toma=126.0 carga_max_leida=0.0 w=2
08-10 06:00:01.887 api    POST /v1/turnos 201 dur=605ms predio=GA-0713 franja=2026-08-18T07:00/11:00 caudal=90 caudal_toma=108.0 carga_max_leida=126.0 w=5
08-10 06:00:02.114 api    POST /v1/turnos 201 dur=640ms predio=GA-0703 franja=2026-08-18T08:00/10:00 caudal=60 caudal_toma=63.0 carga_max_leida=234.0 w=3
08-10 06:00:02.131 api    POST /v1/turnos 201 dur=655ms predio=GA-0708 franja=2026-08-18T08:00/14:00 caudal=50 caudal_toma=55.0 carga_max_leida=234.0 w=7
08-10 06:00:02.402 api    POST /v1/turnos 201 dur=671ms predio=GA-0702 franja=2026-08-18T07:00/10:00 caudal=30 caudal_toma=31.5 carga_max_leida=234.0 w=1
08-10 06:01:00.000 api    METRICAS ultimo_minuto solicitudes=58 cpu=31% mem=44% pool_bd=17/20 p95_post=650ms errores_5xx=0
08-10 06:07:45.302 api    POST /v1/turnos 409 dur=94ms predio=GA-0715 franja=2026-08-18T08:00/12:00 caudal=50 caudal_toma=60.0 carga_max_leida=383.5 motivo=CAPACIDAD w=4
08-10 06:15:00.000 api    METRICAS ultimo_minuto solicitudes=6 cpu=7% mem=40% pool_bd=2/20 p95_post=96ms errores_5xx=0
08-10 07:12:09.881 api    POST /v1/turnos 409 dur=91ms predio=GA-0719 franja=2026-08-18T09:00/11:00 caudal=40 caudal_toma=48.0 carga_max_leida=383.5 motivo=CAPACIDAD w=6
08-16 23:00:04.017 tarea  VALIDACION lateral=L-07 semana=2026-08-17 carga_max_toma=383.5 capacidad=300 EXCEDE dia=2026-08-18 franja=08:00-10:00 notificacion=sin_destinatario
08-18 05:58:30.000 fon-02 INFO programacion descargada lateral=L-07 dia=2026-08-18 turnos=14
08-18 06:00:40.000 fon-02 INFO abre compuerta=GA-0716 programado=105
08-18 07:01:12.000 fon-02 INFO abre compuerta=GA-0713 programado=90
08-18 07:03:05.000 fon-02 INFO abre compuerta=GA-0702 programado=30
08-18 07:30:00.000 aforo  toma=L-07 medido=264 capacidad=300
08-18 08:00:31.000 fon-02 INFO abre compuerta=GA-0703 programado=60
08-18 08:02:10.000 fon-02 INFO abre compuerta=GA-0708 programado=50
08-18 08:30:00.000 aforo  toma=L-07 medido=300 capacidad=300
08-18 08:30:00.000 aforo  compuerta=GA-0702 medido=31 programado=30
08-18 08:30:00.000 aforo  compuerta=GA-0703 medido=61 programado=60
08-18 08:30:00.000 aforo  compuerta=GA-0708 medido=49 programado=50
08-18 08:30:00.000 aforo  compuerta=GA-0713 medido=50 programado=90
08-18 08:30:00.000 aforo  compuerta=GA-0716 medido=74 programado=105
08-18 09:45:12.000 fon-02 WARN usuarios de la cola reportan poca agua; aperturas segun programacion
08-18 10:30:00.000 aforo  compuerta=GA-0716 medido=104 programado=105
```

### 4.2 Contrato de API o sistema bajo prueba

Cada petición lleva el token de sesión (Authorization: Bearer), que identifica al usuario. Solo existen estos dos endpoints.

```text
POST /api/v1/turnos                                   solo para un predio del usuario de la sesión
Cuerpo:
{
  "predio": "GA-0714",
  "inicio": "2026-12-01T08:00:00-05:00",     hora en punto, dentro de la semana abierta
  "horas": 4,                                entero de 1 a 24; el turno termina dentro de la semana abierta
  "caudal_lps": 110                          entero, de 20 al caudal máximo de la compuerta del predio
}
201: Turno
400: { "errores": [ { "campo": "caudal_lps", "mensaje": "..." } ] }
403: el predio no es del usuario de la sesión
409: { "motivo": "CAPACIDAD | CUOTA | SOLAPE_PREDIO", "mensaje": "...", "disponibilidad": Disponibilidad }
     la disponibilidad es la del día de inicio

GET /api/v1/predios/{predio}/disponibilidad?fecha=2026-12-01      solo para un predio del usuario
200: Disponibilidad
403: el predio no es del usuario de la sesión

Turno:
{
  "id": "...",
  "predio": "GA-0714",
  "inicio": "...",
  "fin": "...",
  "caudal_lps": 110,
  "volumen_m3": ...,
  "estado": "PROGRAMADO",
  "registrado_en": "..."
}

Disponibilidad:
{
  "predio": "GA-0714",
  "lateral": "L-07",
  "fecha": "2026-12-01",
  "calculado_en": "2026-11-23T06:00:04-05:00",
  "franjas": [ { "hora": "08:00", "caudal_libre_lps": ... } ],   24 franjas de una hora: caudal que el predio aún puede pedir en su compuerta
  "mis_turnos": [ Turno ],                                       turnos del predio que tocan la fecha
  "volumen_disponible_mes_m3": ...                               del mes de la fecha
}
```

### 4.3 Glosario del dominio

- Lateral: canal que toma agua del canal principal y la reparte a los predios por compuertas. L-07 mide 8 km y se divide en tres tramos: cabeza, medio y cola.
- Toma: punto donde el lateral recibe el agua del canal principal.
- Capacidad del lateral: caudal máximo que el lateral puede llevar en su toma. En ningún momento la suma de los caudales en la toma de los turnos en curso puede superarla; si la supera, el agua no alcanza a los predios del final del lateral.
- Factor de conducción: por las pérdidas del canal, para entregar un caudal en la compuerta de un predio el lateral debe tomar ese caudal multiplicado por el factor de su tramo.
- Compuerta: cada predio tiene una, que entrega un solo turno a la vez y hasta su caudal máximo.
- Turno de riego: horas completas durante las cuales la compuerta de un predio entrega un caudal constante. Un turno que empieza a las 06:00 con 2 horas riega de 06:00 a 08:00: a las 08:00 ya no lleva agua.
- Volumen del turno: caudal (L/s) × horas × 3,6 = metros cúbicos entregados en la compuerta.
- Asignación mensual: volumen máximo que el predio puede recibir en un mes calendario según su concesión de agua; cuentan todos sus turnos programados en ese mes.
- Semana abierta: desde el lunes a las 06:00 se reciben solicitudes para la semana siguiente (lunes 00:00 a domingo 24:00), hasta el domingo anterior a las 18:00.
- Programación: turnos del día de un lateral, que el fontanero descarga para abrir y cerrar las compuertas.
- Fontanero: operario que abre y cierra las compuertas según la programación.
- Aforo: medición del caudal real en la toma o en una compuerta.
- Temporada seca: de diciembre a marzo y de julio a septiembre; más predios riegan a la vez.


## 5. Lo que debes resolver

### 5.1 Parte 1: Corte vertical: API y persistencia (30 min)

Construir desde cero los 2 endpoints y las 2 entidades descritos, con sus reglas de negocio y pruebas.

La API programa un turno solo si cabe en la capacidad del lateral y en la asignación del predio, y devuelve la disponibilidad hora por hora de un predio (datos en 4.1). Las pruebas cubren las 6 solicitudes de ejemplo, en su orden, y sus bordes.

Entregables de esta parte: código del servidor, pruebas del servidor, README.md.

### 5.2 Parte 2: Corte vertical: interfaz (25 min)

Construir la pantalla y el formulario que consumen tu API, con validación coherente en cliente y servidor, accesibilidad WCAG 2.2 AA y protección de los datos sensibles en ambas capas.

El usuario elige un predio y ve, hora por hora, el caudal que aún puede pedir en la semana abierta; debajo, el formulario del turno (predio, día y hora de inicio, horas y caudal). Al solicitar ve si quedó programado y su volumen; si el caudal o la asignación ya no alcanzan, ve qué cambió y ajusta la solicitud sin volver a digitarla. Los errores indican qué campo corregir.

Entregables de esta parte: código del cliente, pruebas del cliente.

### 5.3 Parte 3: Incidente, riesgos y extensión (20 min)

Analizar el incidente descrito, que cruza cliente y servidor, registrar los riesgos técnicos y dejar una guía para que un desarrollador junior extienda el corte.

El martes 18 de agosto, de 08:00 a 10:00, los predios GA-0713 y GA-0716, en la cola de L-07, recibieron poco más de la mitad del caudal programado y se afectaron 29 ha de arroz en floración. Los usuarios de la cola culpan al fontanero de favorecer a la cabeza; la junta sospecha robo de agua; el fontanero dice que abrió según la programación; infraestructura, que el servidor no tuvo errores, y desarrollo propone cambiar la comparación de intervalos. La v1 y sus registros están en 4.1.

En INCIDENTE.md documenta hipótesis, evidencia con que descartaste cada una, causa raíz, capa y cómo tu corte evita que se repita; en RIESGOS.md, riesgos técnicos con probabilidad, impacto y mitigación. Por El Niño, la junta podrá declarar racionamiento en un lateral por un periodo, reduciendo en un porcentaje su capacidad y la asignación de sus predios: GUIA-EXTENSION.md debe permitir a un desarrollador recién llegado agregarlo en ambas capas sin ayuda.

Entregables de esta parte: INCIDENTE.md, RIESGOS.md, GUIA-EXTENSION.md.


## 6. Requisitos no funcionales y restricciones

- Rendimiento: POST /turnos con p95 ≤ 400 ms y 60 solicitudes concurrentes al mismo lateral; GET de disponibilidad con p95 ≤ 200 ms con 60.000 turnos.
- Datos móviles: tras la primera carga de la aplicación, consultar la disponibilidad y solicitar un turno no puede transferir más de 40 KB.
- Privacidad (Ley 1581 de 2012): nadie ve turnos, consumos ni datos de predios ajenos, ni deduce quién riega; ninguna respuesta incluye nombres ni cédulas.
- Acceso: cada usuario opera solo sus predios. Simula la sesión y explica en DECISIONES.md cómo se integraría la identidad corporativa.
- Trazabilidad: un turno programado no se modifica ni se elimina.
- Cliente: Android de gama baja, 360 × 800, Chrome y texto del sistema al 200 %; la oficina usa Edge y Firefox. WCAG 2.2 AA.
- Tecnología: a tu elección entre las aprobadas por IAS, ejecutable localmente.

## 7. Verificación y calidad

Tu entrega debe incluir pruebas automatizadas que se ejecuten con un solo comando documentado en el README, y al menos una verificación no funcional: una medición de rendimiento del endpoint más exigido y una revisión automática de accesibilidad de la pantalla. Indica en DECISIONES.md qué probaste, qué no y por qué.

## 8. Registro de decisiones

DECISIONES.md es obligatorio y se evalúa tanto como la solución. Registra cada decisión que tomes, no solo las grandes: tecnología, arquitectura, patrones, diseño, datos, seguridad, rendimiento, pruebas y lo que decidiste no hacer. Para cada una explica qué alternativas consideraste y por qué elegiste la tuya en este contexto. En la sustentación tendrás que defender cada decisión registrada.

```markdown
# Registro de decisiones — DS-FS-20261119-lu8f
Inicio: <hora> · Fin de la Parte 1: <hora> · Fin: <hora>

## Supuestos
| # | Supuesto | Por qué lo asumí | Qué cambiaría si es falso |
|---|---|---|---|

## Decisiones
### D-01 <Título corto>
- **Tema:** stack | arquitectura | patrón | diseño | datos | seguridad | rendimiento | pruebas | operación | proceso | otro
- **Contexto:** qué problema o restricción obliga a decidir.
- **Alternativas consideradas:** al menos dos, con pros y contras en este contexto.
- **Decisión:** qué elegí.
- **Por qué:** la razón determinante, con datos del enunciado si aplica.
- **Consecuencias y trade-offs:** qué gano, qué sacrifico, qué deuda acepto.
- **Dónde se ve:** archivo, componente, commit o artefacto.

(Una entrada por cada decisión: no solo las grandes. Incluye lo que decidiste no hacer.)

## Lo que dejé fuera y por qué

## Si tuviera más tiempo
```

## 9. Uso de IA

Puedes usar asistentes de IA durante la prueba. No necesitas entregar tus conversaciones con la IA.
Ten presente que la evaluación no termina con la entrega. En una sustentación de 30 minutos, sin asistencia de IA, tendrás que:
- explicar tu solución de memoria y recorrerla sin ayuda;
- defender cada decisión de DECISIONES.md y las alternativas que descartaste;
- adaptar tu solución en vivo a un cambio que se te planteará;
- responder por cualquier parte de lo que entregaste.

Lo que no puedas explicar o defender en la sustentación no cuenta como evidencia, aunque esté en la entrega. Usa la IA como apoyo, pero toma tú cada decisión y asegúrate de entender todo lo que entregas.

## 10. Criterio de completitud

Tu prueba está completa cuando se cumple todo lo siguiente:
- Parte 1: Los endpoints responden según las reglas de negocio y sus pruebas pasan con un solo comando.
- Parte 2: La pantalla y el formulario funcionan contra tu API, la validación es coherente en ambas capas y las pruebas pasan.
- Parte 3: INCIDENTE.md ubica la causa raíz en la capa correcta con evidencia y GUIA-EXTENSION.md permite extender el corte sin ayuda.
- DECISIONES.md registra cada decisión con sus alternativas y las tres horas.

Una parte incompleta se evalúa por lo que muestra; lo que no alcanzaste a hacer se explorará en la sustentación.

## 11. Entrega

Entrega un repositorio Git con commits pequeños y descriptivos (la historia de commits se revisa) y un README con los comandos para instalar, ejecutar y probar.

Archivos obligatorios:
- `README.md`
- `DECISIONES.md`
- `INCIDENTE.md`
- `RIESGOS.md`
- `GUIA-EXTENSION.md`
