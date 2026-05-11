# Driver Manager

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4)
![Windows](https://img.shields.io/badge/Windows-10%2F11-0078D6)
![License](https://img.shields.io/badge/License-MIT-green)

Aplicación de escritorio para Windows 10/11 que permite ver, diagnosticar e
instalar drivers del equipo. Pensada para usarse desde un USB o desde cualquier
carpeta: no requiere instalador y todos los datos (backups, logs, exports) se
guardan junto al `.exe`.

**[Descargar el ejecutable portable (Windows x64)](https://github.com/guiruamur/driver-manager/releases/latest/download/DriverManager.exe)**

## Qué resuelve

Windows trae el Administrador de Dispositivos pero no es práctico para tres
cosas:

- Ver qué archivo `.inf` está usando cada dispositivo (esa información está
  enterrada en propiedades por dispositivo, una a una).
- Identificar de un vistazo cuál hardware funciona, cuál tiene problemas y
  cuál no tiene driver.
- Limpiar paquetes duplicados que se acumulan en el Driver Store con
  actualizaciones sucesivas (típico con drivers de GPU).

Driver Manager presenta toda esa información en pestañas filtrables, con
colores claros en la pestaña principal (verde / rojo / blanco) para que el
diagnóstico sea inmediato.

## Capturas

La pestaña "Dispositivos" empareja cada dispositivo del equipo con el driver
que lo gobierna y colorea las filas según estado:

- **Verde**: en ejecución, sin problemas, con driver identificado.
- **Rojo**: el dispositivo tiene un problem code asignado (lo que en el
  Administrador de Dispositivos aparece con el signo amarillo).
- **Blanco**: el dispositivo no está ni claramente bien ni mal (parado, sin
  INF identificable, etc.).

Otras pestañas: Dashboard de salud, Driver Store con detección de duplicados,
servicios de kernel, impresoras, visor de eventos del sistema filtrado a
drivers, y un historial de cambios realizados desde la app.

## Funciones principales

- Inventario completo de drivers en cuatro categorías (PnP, Driver Store,
  kernel, impresoras).
- Detección automática de cuatro tipos de problema: dispositivos con error,
  paquetes duplicados, drivers sin firma válida y conflictos de recursos
  hardware.
- Instalación de drivers desde `.inf`, `.zip` o carpeta, con drag & drop.
- Desinstalación segura: backup automático del paquete antes de borrarlo. Si
  el backup falla, la desinstalación se aborta.
- Restaurar desde un backup previo (reinstala el paquete).
- Crear puntos de restauración de Windows desde la propia app.
- Exportar el inventario completo a CSV y JSON.
- Lectura del Visor de eventos filtrada a los providers relacionados con
  drivers, sin tener que abrir `eventvwr.msc`.

## Compilar desde el código

Requiere .NET 8 SDK (x64). Desde la raíz del repo:

```powershell
.\build.ps1
```

El script restaura paquetes, ejecuta los tests y publica un `.exe` portable
en `artifacts/DriverManager.exe`. Tarda 1-3 minutos.

Para iterar sin publicar:

```powershell
dotnet run --project src/DriverManager.App
```

## Cómo está organizado

Tres proyectos con dependencias hacia abajo:

```
DriverManager.App   WPF + ViewModels + composition root (DI)
       │
       ▼
DriverManager.Core  Modelos + servicios de dominio + lógica pura
       │
       ▼
DriverManager.Os    Adaptadores a Windows (P/Invoke, WMI, subprocesos)
```

Cada servicio del SO está detrás de una interfaz, lo que permite probar el
dominio con fakes sin necesidad de Windows. Los servicios devuelven
`Result<T>` en lugar de lanzar excepciones para fallos previsibles.

Más detalle en [doc/arquitectura.md](doc/arquitectura.md).

## Documentación

- [doc/arquitectura.md](doc/arquitectura.md) — cómo está dividido el código y
  las decisiones de diseño.
- [doc/funcionalidades.md](doc/funcionalidades.md) — qué hace cada pestaña y
  cada botón.
- [doc/desarrollo.md](doc/desarrollo.md) — guía práctica para añadir
  pestañas, columnas, adaptadores nuevos, tests.

## Licencia

[MIT](LICENSE)
