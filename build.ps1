<#
.SYNOPSIS
    Build script para Driver Manager. Genera un .exe portable single-file.
.NOTES
    Requiere .NET 8 SDK instalado.
#>

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $MyInvocation.MyCommand.Definition
$artifactDir = Join-Path $root 'artifacts'

Write-Host "Limpiando artefactos previos..." -ForegroundColor Cyan
if (Test-Path $artifactDir) { Remove-Item $artifactDir -Recurse -Force }
New-Item -ItemType Directory -Path $artifactDir | Out-Null

Write-Host "Restaurando paquetes..." -ForegroundColor Cyan
dotnet restore

Write-Host "Ejecutando tests..." -ForegroundColor Cyan
dotnet test --configuration Release --no-restore

if ($LASTEXITCODE -ne 0) {
    throw "Tests fallaron. Build abortado."
}

Write-Host "Publicando single-file..." -ForegroundColor Cyan
dotnet publish src/DriverManager.App `
    --configuration Release `
    --runtime win-x64 `
    --self-contained `
    -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true `
    -p:EnableCompressionInSingleFile=true `
    --output $artifactDir

$exePath = Join-Path $artifactDir 'DriverManager.exe'
if (-not (Test-Path $exePath)) {
    throw "DriverManager.exe no encontrado tras publish."
}

$size = (Get-Item $exePath).Length / 1MB
Write-Host ""
Write-Host "Build completado." -ForegroundColor Green
Write-Host "  Archivo: $exePath"
Write-Host ("  Tamaño:  {0:F2} MB" -f $size)
