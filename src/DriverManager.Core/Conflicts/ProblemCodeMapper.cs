namespace DriverManager.Core.Conflicts;

public static class ProblemCodeMapper
{
    private static readonly Dictionary<ProblemCode, string> Descriptions = new()
    {
        [ProblemCode.None] = "Sin problemas detectados.",
        [ProblemCode.NotConfigured] = "El dispositivo no está configurado correctamente (código 1).",
        [ProblemCode.OutOfMemory] = "Memoria insuficiente para cargar el driver (código 3).",
        [ProblemCode.DeviceNotWorking] = "El dispositivo no funciona correctamente (código 9).",
        [ProblemCode.CannotStart] = "El dispositivo no puede iniciar (código 10).",
        [ProblemCode.Failure] = "Error general en el dispositivo (código 11).",
        [ProblemCode.ResourceConflict] = "Conflicto de recursos con otro dispositivo (código 12).",
        [ProblemCode.CannotLoadDriver] = "No se puede cargar el driver (código 14). Reinicia el equipo.",
        [ProblemCode.NotEnumerated] = "El dispositivo no fue enumerado por su padre (código 16).",
        [ProblemCode.ReinstallDriver] = "Reinstalar el driver soluciona el problema (código 18).",
        [ProblemCode.RegistryCorrupted] = "Registro corrupto: reinstalar driver (código 19).",
        [ProblemCode.BiosRestart] = "Cambio en BIOS requiere reinicio (código 21).",
        [ProblemCode.Disabled] = "Dispositivo deshabilitado por el usuario (código 22).",
        [ProblemCode.LegacyServiceNoDevices] = "Servicio legacy sin dispositivos asociados (código 24).",
        [ProblemCode.DeviceFailedDriverLoad] = "El driver no se cargó (código 28). Reinstalar driver.",
        [ProblemCode.DisabledByFirmware] = "Deshabilitado por firmware (código 29).",
        [ProblemCode.NoEnumerator] = "Sin enumerador padre (código 31).",
        [ProblemCode.ServiceDisabled] = "Servicio del driver deshabilitado (código 32).",
        [ProblemCode.DeviceMisconfigured] = "Dispositivo mal configurado (código 33).",
        [ProblemCode.NeedsManualConfig] = "Configuración manual requerida (código 34).",
        [ProblemCode.BiosResourcesNotEnough] = "BIOS no tiene recursos suficientes (código 35).",
        [ProblemCode.InterruptIrqTranslated] = "Solicitud de IRQ no se traduce correctamente (código 36).",
        [ProblemCode.InitFailedRestart] = "Falló inicialización; reiniciar (código 37).",
        [ProblemCode.DriverInUse] = "Driver en uso, no se puede cargar otra instancia (código 38).",
        [ProblemCode.DriverCorrupted] = "Driver corrupto o falta archivo (código 39).",
        [ProblemCode.DriverServiceKeyMissing] = "Clave de servicio del driver inválida (código 40).",
        [ProblemCode.NoDriverFound] = "Windows cargó el driver pero no encontró el dispositivo (código 41).",
        [ProblemCode.DuplicateDevice] = "Windows detectó dispositivo duplicado (código 42).",
        [ProblemCode.StoppedByDriver] = "Driver detuvo el dispositivo (código 43).",
        [ProblemCode.StoppedByApplication] = "Aplicación o servicio detuvo el dispositivo (código 44).",
        [ProblemCode.DeviceNotConnected] = "Dispositivo no conectado al equipo (código 45).",
        [ProblemCode.SystemShutdown] = "Sistema apagándose (código 46).",
        [ProblemCode.PendingRemoval] = "Dispositivo preparado para extracción (código 47).",
        [ProblemCode.DriverBlocked] = "Driver bloqueado por compatibilidad (código 48).",
        [ProblemCode.SystemHiveTooLarge] = "Registro del sistema demasiado grande (código 49).",
        [ProblemCode.PropertiesCannotBeApplied] = "No se pudieron aplicar las propiedades (código 50).",
        [ProblemCode.Unknown] = "Código de error desconocido."
    };

    public static ProblemCode MapFromInt(int code)
    {
        return Enum.IsDefined(typeof(ProblemCode), code)
            ? (ProblemCode)code
            : ProblemCode.Unknown;
    }

    public static string Describe(ProblemCode code)
    {
        return Descriptions.TryGetValue(code, out var description)
            ? description
            : $"Código de error sin descripción ({(int)code}).";
    }
}
