# Arquitectura

La aplicación tiene tres capas con dependencias hacia abajo. Cada capa vive en
su propio proyecto de .NET y compila por separado.

```
DriverManager.App   (WPF + ViewModels + Composition root)
       │
       ▼
DriverManager.Core  (modelos + servicios de dominio + lógica pura)
       │
       ▼
DriverManager.Os    (adaptadores a Windows: P/Invoke, WMI, subprocesos)
```

La separación importa por dos razones. Primero, el dominio (`Core`) no toca
Windows en ningún sitio, así que los tests pueden ejercitarlo con fakes sin
depender de la máquina. Segundo, cualquier pieza del SO tiene una interfaz
delante (`ISetupApi`, `IPnputil`, `IPnpEnumerator`, etc.) que el dominio
consume; cambiar la implementación de WMI por otra, o sustituir `pnputil` por
una librería nativa más adelante, queda contenido a `Os`.

## Qué hace cada proyecto

### `DriverManager.Core`

Los modelos (`PnPDriver`, `StoreDriverPackage`, `KernelDriver`,
`PrinterDriver`, `DeviceWithDriver`, `BackupManifest`, `HealthReport`...) son
clases con `init` properties y sin lógica más allá de cálculos triviales como
`HasProblem`. La idea es que sean transportadores de datos limpios entre capas.

Los servicios viven en `Services/` y siguen un patrón consistente:

- Una interfaz pública (`IDriverEnumerationService`, `IBackupService`...).
- Una implementación `sealed` que recibe sus dependencias por constructor en
  forma de `Func<...>` cuando necesita hablar con el SO. Eso permite probarla
  con lambdas en lugar de mocks pesados.
- Métodos asíncronos que devuelven `Result<T>` — un tipo monádico simple con
  `IsSuccess` / `IsFailure` / `Value` / `Error`, evitando lanzar excepciones
  para fallos previsibles (driver bloqueado, pnputil con código no cero, etc.).

La detección de problemas vive en `Conflicts/`:

- `ProblemCode` — enum con los códigos PnP de Windows (Code 10, 28, 39...).
- `ProblemCodeMapper` — convierte el código a un texto legible en español.
- `DuplicateDetector` — agrupa paquetes del Driver Store por INF + clase para
  marcar versiones duplicadas.

### `DriverManager.Os`

Aquí están los adaptadores a Windows, agrupados por API:

- `SetupApi/` — P/Invoke a `setupapi.dll` y `cfgmgr32.dll` para enumerar
  dispositivos PnP y leer su estado.
- `Wmi/` — consultas a clases WMI (`Win32_SystemDriver`,
  `Win32_PrinterDriver`, `Win32_PnPSignedDriver`).
- `Pnputil/` — envuelve la herramienta `pnputil.exe` como subproceso para
  instalar / desinstalar / exportar drivers. Lee la salida en formato XML (los
  tags vienen siempre en inglés, lo que evita problemas con sistemas
  localizados en otros idiomas).
- `EventLog/` — lector del Visor de eventos vía
  `System.Diagnostics.Eventing.Reader`.
- `WinTrust/` — verifica la firma digital de un `.inf` mediante
  `WinVerifyTrust`.
- `PowerShell/` — un runner sencillo para lanzar scripts de PowerShell (usado
  por ejemplo para `Checkpoint-Computer` al crear un punto de restauración).
- `FileSystem/` — utilidades de archivos: descubrir `.inf` en una carpeta,
  extraer un zip a un directorio temporal.

Todos estos adaptadores tienen su interfaz pública correspondiente. La regla
es: si el código necesita hablar con Windows, debe pasar por una de estas
interfaces. Nada de `Process.Start` o P/Invoke directo desde `Core` o desde
ViewModels.

### `DriverManager.App`

La capa de presentación. WPF con patrón MVVM.

- `Views/` — los XAML, uno por pestaña más la ventana principal y los
  diálogos (`InstallDialog`, `BackupsWindow`).
- `ViewModels/` — un ViewModel por vista, todos heredan de `ObservableObject`
  de CommunityToolkit.Mvvm. Usan `[ObservableProperty]` y `[RelayCommand]` para
  reducir boilerplate.
- `Dialogs/` — view + view model del diálogo de instalación, que necesita
  drag & drop y por tanto algo de code-behind XAML.
- `Converters/` — `IValueConverter` para mostrar / ocultar elementos según
  estado.
- `Composition/` — el árbol de inyección de dependencias, dividido en tres
  archivos por concern: adaptadores de SO, servicios de dominio,
  presentación. `App.xaml.cs` solo encadena estos tres y arranca la ventana
  principal.
- `Services/` — `DialogService` (pickers de archivo, MessageBox) y su
  interfaz. Vive aquí porque depende de tipos WPF.
- `SingleInstance/` — un mutex global que impide tener dos instancias de la
  app abiertas a la vez.

## Cómo fluye una petición

Un caso típico: el usuario abre la pestaña "Driver Store".

1. `App.xaml.cs` resuelve `MainWindowViewModel` del contenedor DI, que a su vez
   recibe `StoreTabViewModel`.
2. Cuando la ventana se carga, `StoreTabViewModel.LoadCommand` se dispara.
3. El comando llama a `IDriverStoreService.GetPackagesAsync`.
4. El servicio, registrado en `DomainServiceRegistrations`, ejecuta una lambda
   que llama a `IPnputil.EnumDriversAsync` para obtener el XML, lo parsea con
   `PnputilXmlParser`, verifica firmas con `ISignatureVerifier`, y pasa el
   resultado por `DuplicateDetector`.
5. El resultado vuelve al ViewModel como `Result<IReadOnlyList<StoreDriverPackage>>`.
6. El ViewModel rellena su `ObservableCollection<StoreDriverPackage>`, que está
   bindeada al `DataGrid` del XAML.

En ningún momento `StoreTabViewModel` sabe que existe `pnputil` o WMI. Y
`DriverStoreService` no sabe que existe WPF. Esta separación es lo que hace
que el código escale sin convertirse en un lío.

## Por qué no usamos un framework MVVM más grande

CommunityToolkit.Mvvm cubre el 90% de los casos con source generators y un
peso mínimo. Caliburn.Micro, Prism o ReactiveUI añaden capacidades (navegación
compleja, regiones, validation) que esta app no necesita. Mantener el stack
ligero hace el binario más pequeño y reduce sorpresas al depurar.

## Datos persistentes

La app es portable, así que crea una carpeta `data/` junto al `.exe`:

```
DriverManager.exe
data/
  backups/           ← carpetas con paquetes exportados por pnputil
  exports/           ← CSV/JSON generados por el botón "Exportar"
  logs/changes.log   ← log JSON-lines de cada acción destructiva
```

Si la carpeta del `.exe` no es escribible (típico al lanzarlo desde
`C:\Program Files` o desde un USB de solo lectura), `AppDataLocator` cae a
`%LOCALAPPDATA%\DriverManager\` automáticamente y lo indica en la status bar.

## Decisiones que afectan a quien venga a tocar esto

- **Sin git en v1.** Decisión deliberada del autor mientras la app está en
  flujo. En cuanto la v1 esté lista se inicializa el repo y se hace un primer
  commit limpio.
- **Operaciones destructivas siempre con backup automático.** Antes de
  desinstalar un paquete del Driver Store, `BackupService` exporta el paquete
  completo. Si el export falla, la desinstalación se aborta. Esto es
  innegociable — sin backup, sin uninstall.
- **`pnputil` devuelve códigos de salida raros.** A menudo retorna -1 incluso
  cuando ha funcionado correctamente. La capa que envuelve `pnputil` solo
  considera fallo si la salida está vacía o no parece XML válido.
- **Tests con fakes, no con mocks de WMI o de procesos.** Cada adaptador del
  SO tiene una interfaz, y los servicios reciben funciones que el composition
  root proporciona. En tests pasamos lambdas que retornan datos preparados;
  rápidos, deterministas y fáciles de leer.
