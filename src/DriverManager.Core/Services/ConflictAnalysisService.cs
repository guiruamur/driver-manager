using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class ConflictAnalysisService : IConflictAnalysisService
{
    public ConflictReport Analyze(
        IReadOnlyList<PnPDriver> pnpDrivers,
        IReadOnlyList<StoreDriverPackage> packages)
    {
        var items = new List<ConflictItem>();

        foreach (var d in pnpDrivers.Where(p => p.HasProblem))
        {
            var kind = d.ProblemCode == ProblemCode.ResourceConflict
                ? ConflictKind.ResourceConflict
                : ConflictKind.DeviceError;
            items.Add(new ConflictItem
            {
                Kind = kind,
                Subject = d.Name,
                Description = ProblemCodeMapper.Describe(d.ProblemCode),
                RecommendedAction = SuggestActionFor(d.ProblemCode),
                IdentifierForFix = d.DeviceInstanceId
            });
        }

        foreach (var p in packages.Where(x => x.IsDuplicate && x.IsCandidateForCleanup))
        {
            items.Add(new ConflictItem
            {
                Kind = ConflictKind.DuplicatePackage,
                Subject = $"{p.OemInfName} ({p.Provider} {p.Version})",
                Description = $"Versión antigua de {p.OriginalInfName} en Driver Store. Hay una más nueva instalada.",
                RecommendedAction = "Eliminar este paquete con backup automático.",
                IdentifierForFix = p.OemInfName
            });
        }

        foreach (var p in packages.Where(x => x.Signature == SignatureStatus.Unsigned
                                            || x.Signature == SignatureStatus.Invalid))
        {
            items.Add(new ConflictItem
            {
                Kind = ConflictKind.UnsignedDriver,
                Subject = $"{p.OemInfName} ({p.OriginalInfName})",
                Description = p.Signature == SignatureStatus.Invalid
                    ? "El driver tiene firma inválida o expirada."
                    : "El driver no está firmado digitalmente.",
                RecommendedAction = "Verificar el origen y considerar reinstalar desde fuente oficial.",
                IdentifierForFix = p.OemInfName
            });
        }

        return new ConflictReport
        {
            Items = items,
            GeneratedAt = DateTime.UtcNow
        };
    }

    private static string SuggestActionFor(ProblemCode code) => code switch
    {
        ProblemCode.CannotStart => "Reinstalar el driver. Si persiste, comprobar conflictos de recursos.",
        ProblemCode.DeviceFailedDriverLoad => "Descargar el driver más reciente del fabricante e instalarlo.",
        ProblemCode.Disabled => "Habilitar el dispositivo en Administrador de Dispositivos.",
        ProblemCode.DriverCorrupted => "Desinstalar y reinstalar el paquete de driver.",
        ProblemCode.ResourceConflict => "Revisar asignación de recursos hardware. Puede requerir cambiar BIOS/UEFI.",
        ProblemCode.NotConfigured => "Configurar el dispositivo desde Administrador de Dispositivos.",
        _ => "Consultar documentación del fabricante."
    };
}
