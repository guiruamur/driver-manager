using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;
using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class HealthReportServiceTests
{
    [Fact]
    public void Aggregates_counts_correctly()
    {
        var pnp = new[]
        {
            new PnPDriver { Name = "OK", DeviceInstanceId = "1" },
            new PnPDriver { Name = "Bad", DeviceInstanceId = "2",
                ProblemCode = ProblemCode.CannotStart, Status = DriverStatus.Error },
            new PnPDriver { Name = "ResourceClash", DeviceInstanceId = "3",
                ProblemCode = ProblemCode.ResourceConflict, Status = DriverStatus.Error }
        };
        var store = new[]
        {
            new StoreDriverPackage { Name = "X", OemInfName = "oem10.inf", OriginalInfName = "x.inf",
                IsDuplicate = true, IsCandidateForCleanup = true },
            new StoreDriverPackage { Name = "Y", OemInfName = "oem11.inf", OriginalInfName = "y.inf",
                Signature = SignatureStatus.Unsigned, SizeBytes = 1024 }
        };

        var report = new HealthReportService().Build(pnp, store, Array.Empty<KernelDriver>(), Array.Empty<PrinterDriver>());

        report.TotalPnpDrivers.Should().Be(3);
        report.TotalStorePackages.Should().Be(2);
        report.DevicesWithError.Should().Be(2);
        report.DuplicatePackages.Should().Be(1);
        report.UnsignedDrivers.Should().Be(1);
        report.ResourceConflicts.Should().Be(1);
        report.DriverStoreBytes.Should().Be(1024);
    }
}
