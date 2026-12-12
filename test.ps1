# Ejecuta todas las pruebas del proyecto (backend + frontend)
$ErrorActionPreference = "Stop"

Write-Host "=== Pruebas backend (.NET) ===" -ForegroundColor Cyan
dotnet test
if ($LASTEXITCODE -ne 0) { Write-Host "Fallaron las pruebas de backend" -ForegroundColor Red; exit $LASTEXITCODE }

Write-Host "=== Pruebas frontend (Angular) ===" -ForegroundColor Cyan
Push-Location web
npx ng test --watch=false
$code = $LASTEXITCODE
Pop-Location
if ($code -ne 0) { Write-Host "Fallaron las pruebas de frontend" -ForegroundColor Red; exit $code }

Write-Host "Todas las pruebas pasaron" -ForegroundColor Green
