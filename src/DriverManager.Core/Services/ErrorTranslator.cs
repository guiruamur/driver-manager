namespace DriverManager.Core.Services;

public static class ErrorTranslator
{
    private static readonly (string Pattern, string Message)[] Mappings =
    [
        ("Access is denied", "Acceso denegado. Asegúrate de que la app se está ejecutando como administrador."),
        ("The system cannot find the file specified", "Archivo no encontrado. Verifica la ruta y permisos."),
        ("The driver package was not found", "El paquete de driver no encontrado en el almacén."),
        ("The driver is in use", "El driver está en uso por un dispositivo activo. Desconéctalo o reinicia."),
        ("A device which does not exist was specified", "El dispositivo indicado no existe en el sistema."),
        ("Operation requires elevation", "Esta operación requiere privilegios de administrador."),
        ("disk is full", "Disco lleno. Libera espacio antes de hacer backup o exportar."),
        ("not signed", "El driver no está firmado y la política del sistema lo bloquea."),
        ("signature could not be verified", "No se pudo verificar la firma del driver."),
        ("The directory is not empty", "La carpeta de destino no está vacía. Elige otra ruta o vacíala primero."),
        ("path is denied", "Ruta denegada. Verifica permisos de la carpeta."),
        ("Cannot open service", "No se puede abrir el servicio. ¿Está protegido por el sistema?")
    ];

    public static string Translate(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return "Error desconocido (sin descripción).";

        foreach (var (pattern, message) in Mappings)
        {
            if (raw.Contains(pattern, StringComparison.OrdinalIgnoreCase))
                return $"{message} (texto original: {raw.Trim()})";
        }
        return $"Error de Windows: {raw.Trim()}";
    }
}
