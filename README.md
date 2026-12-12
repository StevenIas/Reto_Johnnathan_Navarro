# Usogarzas · Turnos de riego (corte vertical L-07)

API y pantalla móvil para consultar disponibilidad y solicitar turnos de riego del lateral L-07.

## Requisitos

| Herramienta | Versión |
|---|---|
| .NET SDK | 10.0.405 (fijado en `global.json`; no usar el SDK 11) |
| Node.js | 22 o superior (probado con 26.15) |
| npm | el que trae Node (probado con 12.2) |

## Estructura

```
global.json              SDK .NET fijado
Usogarzas.slnx           solución (API + pruebas)
src/Usogarzas.Api/       ASP.NET Core Web API, Vertical Slice por features
tests/Usogarzas.Api.Tests/  xUnit + Shouldly + NSubstitute + WebApplicationFactory
web/                     Angular 22 (standalone, Vitest)
test.ps1                 ejecuta todas las pruebas
```

## Instalar

```powershell
dotnet restore
cd web; npm install; cd ..
```

## Ejecutar

En dos terminales:

```powershell
# API en http://localhost:5185
dotnet run --project src/Usogarzas.Api --launch-profile http
```

```powershell
# Front en http://localhost:4200 (el proxy reenvía /api a la API)
cd web; npm start
```

## Probar

Desde la raíz, un solo comando:

```powershell
.\test.ps1
```

## Endpoints

| Método | Ruta | Respuestas |
|---|---|---|
| POST | `/api/v1/turnos` | 201 Turno · 400 `errores` · 401 · 403 · 409 `motivo` (CAPACIDAD, CUOTA, SOLAPE_PREDIO) + disponibilidad del día de inicio |
| GET | `/api/v1/predios/{predio}/disponibilidad?fecha=AAAA-MM-DD` | 200 Disponibilidad · 400 · 401 · 403 |

**Sesión simulada (sin autenticación real):** el valor de `Authorization: Bearer <usuario>` se toma como código de usuario, por ejemplo `Bearer U-52`. Se reemplaza en `Common/Sesion/SesionDesdeEncabezado.cs`.

```powershell
$h = @{ Authorization = 'Bearer U-52' }
Invoke-RestMethod "http://localhost:5185/api/v1/predios/GA-0714/disponibilidad?fecha=2026-12-01" -Headers $h
Invoke-RestMethod -Method Post http://localhost:5185/api/v1/turnos -Headers $h -ContentType 'application/json' `
  -Body '{"predio":"GA-0714","inicio":"2026-12-01T08:00:00-05:00","horas":4,"caudal_lps":110}'
```

En Development la base se crea con migraciones y se carga con los predios y los turnos T-1 a T-6 del enunciado. El reloj arranca en `2026-11-23T06:00-05:00` (`Negocio:AhoraSimulado`) para que la semana del 30 de noviembre esté abierta. Para empezar de cero, borre `src/Usogarzas.Api/usogarzas.db*`.

## Pantalla (http://localhost:4200)

1. Arriba, elija un **usuario (sesión simulada)**. La lista sale de `web/src/environments/environment.development.ts` y no existe en el build de producción. La sesión vive solo en memoria: al recargar la página se pierde.
2. Elija el **predio** y el **día** de la semana abierta. La tabla muestra, hora por hora, el caudal que aún puede pedir.
3. Llene hora de inicio, horas y caudal, y pulse **Solicitar turno**. Si la API rechaza la solicitud (409), la pantalla muestra qué cambió y ofrece un ajuste de un clic. Los demás datos de la solicitud se conservan.

Las pruebas del cliente (Vitest) incluyen una revisión automática de accesibilidad con `axe-core` (WCAG 2.2 AA). La regla de contraste se desactiva porque jsdom no renderiza colores.

## Configuración

- Cadena de conexión SQLite: `ConnectionStrings:Usogarzas` en `src/Usogarzas.Api/appsettings.json` (archivo local `usogarzas.db`, ignorado por Git).
- Zona horaria de negocio: `America/Bogota` (`Negocio:ZonaHoraria`).
- Lateral L-07: capacidad y factores por tramo en la sección `Laterales`.
- Migraciones: `dotnet tool restore` y luego `dotnet ef migrations add <Nombre> --project src/Usogarzas.Api`.
- Proxy de desarrollo: `web/proxy.conf.json`.
