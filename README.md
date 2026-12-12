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

## Configuración

- Cadena de conexión SQLite: `ConnectionStrings:Usogarzas` en `src/Usogarzas.Api/appsettings.json` (archivo local `usogarzas.db`, ignorado por Git).
- Zona horaria de negocio: `America/Bogota` (`Negocio:ZonaHoraria`).
- Proxy de desarrollo: `web/proxy.conf.json`.
