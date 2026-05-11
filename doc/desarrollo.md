# Guía de desarrollo

Apuntes prácticos para extender o mantener la app. La intención es que
alguien que abra el proyecto por primera vez encuentre aquí las respuestas
a "¿por dónde empiezo si quiero hacer X?".

## Prerrequisitos

- Windows 10 1809+ o Windows 11.
- .NET 8 SDK x64 (`dotnet --version` debe mostrar `8.x.x`).
- Un editor: Visual Studio 2022, VS Code con la extensión de C#, o Rider.

Para ejecutar la app durante el desarrollo necesitas privilegios de
administrador, porque el manifest del proyecto WPF pide
`requireAdministrator`. Si abres el ejecutable manualmente saldrá un UAC; si
ejecutas `dotnet run` también, igual.

## Comandos habituales

```powershell
# Restaurar paquetes (raras veces necesario manualmente, dotnet build lo hace)
dotnet restore

# Compilar todo
dotnet build

# Compilar solo un proyecto
dotnet build src/DriverManager.App

# Ejecutar tests
dotnet test

# Ejecutar la app desde código (sin publicar)
dotnet run --project src/DriverManager.App

# Publicar un .exe portable (.\artifacts\DriverManager.exe)
.\build.ps1
```

## Estructura de carpetas

```
src/
  DriverManager.Core/    Modelos, servicios de dominio, lógica pura
  DriverManager.Os/      Adaptadores a Windows (P/Invoke, WMI, subprocesos)
  DriverManager.App/     UI WPF, ViewModels, composition root

tests/
  DriverManager.Core.Tests/
  DriverManager.Os.Tests/

doc/                     Esta documentación
artifacts/               .exe publicado (no en git)
```

## Cómo añadir una columna a una pestaña

Pongamos que quieres que la pestaña Driver Store muestre el tamaño en MB de
cada paquete:

1. **Modelo** — `StoreDriverPackage` ya tiene `SizeBytes`. Si la propiedad
   no existiera, la añadirías a la clase en `src/DriverManager.Core/Models/`.
2. **Fuente** — el campo se rellena en `DriverStoreService` cuando se mapea
   un `RawStoreEntry` a un `StoreDriverPackage`. Comprueba que el adaptador
   de OS o el parser está leyendo el dato.
3. **XAML** — en `src/DriverManager.App/Views/StoreTab.xaml`, añade una
   columna en el `DataGrid`:

   ```xml
   <DataGridTextColumn Header="Tamaño (MB)"
                       Binding="{Binding SizeBytes, Converter={...}}"
                       Width="100"/>
   ```

   Si el dato no es directamente formateable a una cadena legible necesitas
   un converter (mira `Converters/` para ejemplos).

Recompilas y listo. Ningún ViewModel ni servicio nuevo: la columna se sirve
con datos que ya circulaban.

## Cómo añadir una pestaña nueva

Por ejemplo, una pestaña "Audio" que muestra solo dispositivos de la clase
MEDIA. Pasos:

1. **ViewModel** — Crear `src/DriverManager.App/ViewModels/AudioTabViewModel.cs`.
   Sigue el patrón de cualquiera de los existentes (`PrinterTabViewModel`
   es el más simple). Inyecta el servicio que necesites por constructor.
2. **Vista** — Crear `src/DriverManager.App/Views/AudioTab.xaml` y su
   code-behind. Copia un XAML existente y modifica las columnas.
3. **Registrar el ViewModel** — En
   `src/DriverManager.App/Composition/ViewModelRegistrations.cs` añadir
   `services.AddTransient<AudioTabViewModel>();`.
4. **MainWindowViewModel** — Añadir la propiedad `AudioTab` y aceptar
   `AudioTabViewModel` en el constructor.
5. **MainWindow.xaml** — Añadir el `<TabItem>` correspondiente.
6. **Carga inicial** — Si la pestaña debe cargar datos al arranque, añadir
   `vm.AudioTab.LoadCommand.ExecuteAsync(null)` al `Task.WhenAll` de
   `App.xaml.cs`.

El paso 3 es el que más se olvida; si la app crashea con
`InvalidOperationException: Unable to resolve service ...` al abrir, casi
seguro es esto.

## Cómo añadir un nuevo adaptador al SO

Imagina que necesitas leer información de la BIOS y quieres usar WMI
`Win32_BIOS`. Pasos:

1. Crear la interfaz en `src/DriverManager.Os/Wmi/IBiosInfoEnumerator.cs`.
   Define un método público que devuelva un tipo simple (record o clase).
2. Crear la implementación `BiosInfoEnumerator` en la misma carpeta.
3. Registrar en
   `src/DriverManager.App/Composition/OsAdapterRegistrations.cs` añadiendo
   `services.AddSingleton<IBiosInfoEnumerator, BiosInfoEnumerator>();`.
4. Si la información se va a presentar al usuario, crear un servicio de
   dominio en `Core/Services/` que consuma la interfaz vía un `Func<...>` y
   exponga el resultado como `Task<Result<T>>`. Registrarlo en
   `DomainServiceRegistrations.cs`.

La regla es siempre la misma: nada de tocar Windows directamente desde
`Core` o desde la capa de presentación. Todo pasa por una interfaz.

## Cómo añadir un test

Los tests viven en `tests/` y siguen el patrón de los existentes. Cada
proyecto de test referencia el de producción correspondiente.

```csharp
public class MiServicioTests
{
    [Fact]
    public async Task Hace_lo_que_se_espera()
    {
        var service = new MiServicio(_ => Task.FromResult("dato preparado"));

        var result = await service.HazAlgoAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().Be("lo esperado");
    }
}
```

Convenciones:

- `xUnit` para el runner, `FluentAssertions` para los asserts (más legibles
  que `Assert.Equal`), `NSubstitute` para mocks cuando lo necesites (rara
  vez — casi siempre basta con pasar una lambda).
- Nombres de tests en snake_case con underscore que describen el
  comportamiento, no el método: `Devuelve_failure_cuando_pnputil_devuelve_codigo_no_cero`.
- Cada test es independiente. Si necesitas archivos en disco, créalos en
  `Path.GetTempPath()` con un GUID, y bórralos al final.

Ejecutas con `dotnet test`. Si solo quieres filtrar:

```powershell
dotnet test --filter ResultTests
dotnet test --filter "FullyQualifiedName~Backup"
```

## Errores comunes al desarrollar

**"No se puede acceder al archivo porque está siendo utilizado por otro
proceso"** al compilar o publicar — significa que la app está abierta. Mata
el proceso:

```powershell
Get-Process -Name DriverManager -ErrorAction SilentlyContinue | Stop-Process -Force
```

**"InvalidOperationException: Unable to resolve service for type ..."** al
arrancar — falta un `services.AddTransient<...>()` o `services.AddSingleton<...>()`
en algún archivo de `Composition/`.

**XAML compila pero el binding está vacío en runtime** — abre la ventana
Output de tu IDE (en VS, Debug → Windows → Output) y filtra por "Binding".
WPF imprime los errores de binding ahí pero no rompe la app.

**`pnputil /format:json` devuelve exit 1 imprimiendo la ayuda** — algunas
versiones de pnputil no aceptan `:json`. La app usa `/format xml` (con
espacio) por compatibilidad, y el XML viene siempre en inglés sin importar
el idioma del sistema. No lo cambies.

## Sobre la salida de pnputil

`pnputil.exe` es el caballo de batalla de la app. Detalles que importan:

- A veces devuelve exit code `-1` (que en PowerShell aparece como `255`)
  aunque la operación haya tenido éxito. La capa que envuelve `pnputil`
  trata como fallo solo los casos en que la salida está vacía o no contiene
  XML válido.
- El formato `/format xml` (con espacio) es lo más estable. Los tags son
  inglés independientemente del idioma del sistema.
- `/enum-drivers` no requiere admin para leer; sí lo requieren
  `/add-driver`, `/delete-driver` y `/export-driver`.

## Estilo de código

- C# 12, nullable habilitado en todos los proyectos.
- Clases públicas no destinadas a herencia: `sealed`.
- Tipos de retorno explícitos en métodos públicos, `var` para variables
  locales donde el tipo se infiere fácilmente.
- Patrones de match (`switch` expression) para mapeos cortos.
- Strings de error y de UI en español. Nombres de tipos, métodos y
  variables en inglés.
- Sin comentarios que describan el "qué" (el código ya lo dice). Comentarios
  reservados para el "por qué": invariantes, decisiones no obvias,
  workarounds de bugs concretos.
