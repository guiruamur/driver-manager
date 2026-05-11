using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Genera un informe de salud del sistema de drivers combinando datos de PnP,
/// Store, kernel e impresoras para identificar problemas de firma, obsolescencia o conflictos.
/// </summary>
public interface IHealthReportService
{
    HealthReport Build(
        IReadOnlyList<PnPDriver> pnp,
        IReadOnlyList<StoreDriverPackage> store,
        IReadOnlyList<KernelDriver> kernel,
        IReadOnlyList<PrinterDriver> printers);
}
