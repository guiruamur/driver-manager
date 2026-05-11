using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

public sealed class HealthReportService : IHealthReportService
{
    public HealthReport Build(
        IReadOnlyList<PnPDriver> pnp,
        IReadOnlyList<StoreDriverPackage> store,
        IReadOnlyList<KernelDriver> kernel,
        IReadOnlyList<PrinterDriver> printers)
    {
        return new HealthReport
        {
            TotalPnpDrivers = pnp.Count,
            TotalStorePackages = store.Count,
            TotalKernelDrivers = kernel.Count,
            TotalPrinterDrivers = printers.Count,
            DevicesWithError = pnp.Count(p => p.HasProblem),
            UnsignedDrivers = store.Count(p => p.Signature == SignatureStatus.Unsigned
                                             || p.Signature == SignatureStatus.Invalid),
            DuplicatePackages = store.Count(p => p.IsCandidateForCleanup),
            ResourceConflicts = pnp.Count(p => p.ProblemCode == ProblemCode.ResourceConflict),
            DriverStoreBytes = store.Sum(p => p.SizeBytes),
            GeneratedAt = DateTime.UtcNow
        };
    }
}
