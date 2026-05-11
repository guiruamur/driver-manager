using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Analiza el conjunto de drivers PnP y paquetes del Store para detectar conflictos:
/// duplicados de INF, versiones solapadas o entradas huérfanas.
/// </summary>
public interface IConflictAnalysisService
{
    ConflictReport Analyze(
        IReadOnlyList<PnPDriver> pnpDrivers,
        IReadOnlyList<StoreDriverPackage> packages);
}
