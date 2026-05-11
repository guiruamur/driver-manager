# Funcionalidades

La app abre una sola ventana con una barra de herramientas arriba, varias
pestañas en el centro y una status bar abajo. Cada pestaña es independiente
y puede recargarse por su cuenta.

## Barra de herramientas

Tres botones globales:

- **Instalar driver...** abre un diálogo modal con una zona grande para
  arrastrar un `.inf`, un `.zip` o una carpeta. También tiene botones de
  Examinar para los tres tipos. Tras cargar el origen, la lista inferior
  muestra los `.inf` encontrados con un checkbox por cada uno; el usuario
  selecciona los que quiere instalar y pulsa el botón inferior.
- **Backups** abre una ventana que lista todas las carpetas de backup creadas
  hasta la fecha, leyendo el `manifest.json` de cada una. Permite restaurar
  un backup (reinstala los `.inf` que contenga) o eliminarlo.
- **Exportar** vuelca el inventario completo a `data/exports/`: un CSV con
  los drivers PnP, otro CSV con los paquetes del Driver Store, y un JSON con
  todo (PnP + Store + Kernel + impresoras + timestamp).

## Pestañas

### Dashboard

Vista de resumen. Ocho tarjetas con totales: drivers PnP, paquetes en el
Driver Store, drivers kernel, impresoras, errores PnP, drivers sin firma,
duplicados, conflictos de recursos. Pasar el ratón sobre cada tarjeta muestra
una descripción detallada de qué cuenta y cómo se obtiene.

Debajo, una tabla "Problemas detectados" con los conflictos concretos
agregados por `ConflictAnalysisService`: dispositivos con problem code,
paquetes duplicados marcados para limpieza, drivers sin firma, conflictos de
recursos. Cada fila incluye una recomendación de acción.

Dos botones: "Analizar / Recargar" y "Crear punto de restauración". El
segundo invoca `Checkpoint-Computer` por PowerShell — útil antes de hacer
cambios masivos.

### Dispositivos

La pestaña pensada para responder rápido a "¿está todo bien con los drivers
del equipo?". Una fila por dispositivo presente en el equipo (lo que
SetupAPI devuelve con `DIGCF_ALLCLASSES | DIGCF_PRESENT`), enriquecida con
el `.inf` que el dispositivo está usando según `Win32_PnPSignedDriver`.

Columnas: Dispositivo, Driver (INF), Versión, Fecha, Fabricante driver,
Clase, Estado, Problem code.

Las filas se colorean según un campo calculado `Health`:

- **Verde claro** si el dispositivo está Running, sin problema, y tiene un
  INF asociado. Es lo deseable.
- **Rojo claro** si el dispositivo tiene un problem code distinto de None.
  Aquí salen los típicos "el sistema no encuentra driver", "el driver no
  arrancó", etc. — el equivalente al signo amarillo del Administrador de
  Dispositivos.
- **Blanco** para el resto: parado pero sin error, dispositivo de sistema
  sin INF identificable, etc.

Dos filtros además del search box: "Solo con problema" deja únicamente las
filas rojas, "Solo sin driver" muestra los dispositivos para los que no se
identificó un INF instalado.

### Dispositivos PnP

Es la vista cruda, sin enriquecer con driver info. Misma fuente que
"Dispositivos" pero sin la unión con WMI. Útil para diagnóstico cuando el
join WMI falla por algún motivo (lo cual no debería ocurrir, pero pasa).

### Driver Store

Lista los paquetes `oem*.inf` que viven en
`C:\Windows\System32\DriverStore`. Cada paquete viene con su INF original,
fabricante, versión, fecha y estado de firma. Si el `DuplicateDetector`
encuentra varios paquetes del mismo INF original + clase, los marca todos
como duplicados y todos menos el más reciente como "candidato a limpiar".

Tres acciones por fila (operan sobre la selección):

- **Backup** copia el paquete completo a `data/backups/` con un
  `manifest.json` que recoge fabricante, versión y motivo. Útil para crear un
  kit propio de drivers o antes de mover el equipo a otra instalación.
- **Desinstalar** dispara una confirmación con el resumen del paquete y, si
  se acepta, hace el backup automático y luego invoca
  `pnputil /delete-driver /uninstall /force`. Si el backup falla, la
  desinstalación se aborta sin tocar nada.

El checkbox "Solo duplicados" deja únicamente las filas marcadas como
duplicadas — la forma rápida de identificar candidatos a limpiar.

### Kernel/Servicios

Los drivers en modo kernel del sistema, leídos de WMI
(`Win32_SystemDriver`). Columnas: Nombre interno, Display Name, Tipo,
Estado, Modo de inicio, Path al `.sys`. Es solo lectura en v1 y muestra un
banner naranja en la parte superior advirtiendo de que tocar estos drivers
puede impedir que el equipo arranque.

### Impresoras

Drivers de impresora registrados, con o sin impresora física asociada.
Columnas: Driver, Versión, Entorno, Fabricante, número de impresoras que lo
usan. Útil para identificar drivers de impresora antiguos que han quedado
huérfanos.

### Visor de eventos

Lee el Event Log de Windows filtrado a los providers que importan para
drivers: `Microsoft-Windows-Kernel-PnP`,
`Microsoft-Windows-DriverFrameworks-UserMode` y `Service Control Manager`.

Por defecto trae eventos de los últimos 7 días, niveles Critical, Error y
Warning. Los filtros (checkboxes de nivel y date pickers) son ajustables.
Al pulsar "Consultar" se muestra la lista; al seleccionar una fila aparece
el mensaje completo del evento en un panel debajo.

A diferencia de las otras pestañas, esta NO se carga automáticamente al
arrancar — leer el Event Log es lento, así que el usuario lo dispara cuando
lo necesita.

### Historial

Muestra el log de cambios `data/logs/changes.log`. Cada acción destructiva
que la app ha realizado deja una línea JSON con timestamp UTC, tipo de
acción, objetivo, resultado, duración y detalles. Acciones registradas:

- `Install` — un `.inf` instalado.
- `Uninstall` — un paquete del Driver Store desinstalado.
- `BackupManual` — backup creado a petición del usuario.
- `BackupAutomatic` — backup creado automáticamente antes de desinstalar.
- `Restore` — backup restaurado.
- `DeleteBackup` — backup eliminado manualmente.
- `RestorePointCreated` — punto de restauración de Windows creado desde el
  Dashboard.

El log rota cuando supera 10 MB, manteniendo hasta 3 generaciones antiguas.

## Lo que no hace (y por qué)

- **No comprueba actualizaciones online.** Detectar si hay una versión más
  reciente del driver requiere o bien Windows Update API (limitado) o
  scraping por fabricante (frágil y con implicaciones legales). Se descartó
  para v1.
- **No tiene una base de "drivers que este modelo de equipo debería tener".**
  La app detecta hardware presente sin driver instalado (sale en rojo en la
  pestaña Dispositivos), pero no sabe que tu portátil concreto debería tener
  un driver del lector de huellas si tú no lo has conectado o si Windows no
  lo ha enumerado por su cuenta.
- **No descarga drivers.** Si quieres instalar un driver, tienes que
  proporcionarlo tú (`.inf`, `.zip` o carpeta).
- **Los drivers de modo kernel son solo lectura.** Modificarlos puede dejar
  el equipo inarrancable y el diseño actual no ofrece red de seguridad
  suficiente para soportar la operación. Es una restricción consciente.
