using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;
using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class ConflictAnalysisServiceTests
{
    private readonly IConflictAnalysisService _service = new ConflictAnalysisService();

    [Fact]
    public void Reports_devices_with_problem_codes()
    {
        var pnp = new[]
        {
            new PnPDriver
            {
                Name = "Broken Device",
                DeviceInstanceId = "X1",
                ProblemCode = ProblemCode.CannotStart,
                Status = DriverStatus.Error
            }
        };
        var report = _service.Analyze(pnp, Array.Empty<StoreDriverPackage>());
        report.Items.Should().Contain(i =>
            i.Kind == ConflictKind.DeviceError && i.Subject == "Broken Device");
    }

    [Fact]
    public void Reports_resource_conflicts_separately_from_device_errors()
    {
        var pnp = new[]
        {
            new PnPDriver
            {
                Name = "Conflicting Device",
                DeviceInstanceId = "X1",
                ProblemCode = ProblemCode.ResourceConflict,
                Status = DriverStatus.Error
            }
        };
        var report = _service.Analyze(pnp, Array.Empty<StoreDriverPackage>());
        report.Items.Should().Contain(i => i.Kind == ConflictKind.ResourceConflict);
    }

    [Fact]
    public void Reports_duplicate_packages()
    {
        var packages = new[]
        {
            new StoreDriverPackage
            {
                Name = "X", OemInfName = "oem10.inf", OriginalInfName = "x.inf",
                IsDuplicate = true, IsCandidateForCleanup = true
            }
        };
        var report = _service.Analyze(Array.Empty<PnPDriver>(), packages);
        report.Items.Should().Contain(i =>
            i.Kind == ConflictKind.DuplicatePackage && i.Subject.Contains("oem10.inf"));
    }

    [Fact]
    public void Reports_unsigned_packages()
    {
        var packages = new[]
        {
            new StoreDriverPackage
            {
                Name = "Sketchy", OemInfName = "oem99.inf", OriginalInfName = "y.inf",
                Signature = SignatureStatus.Unsigned
            }
        };
        var report = _service.Analyze(Array.Empty<PnPDriver>(), packages);
        report.Items.Should().Contain(i => i.Kind == ConflictKind.UnsignedDriver);
    }

    [Fact]
    public void Empty_input_produces_empty_report()
    {
        var report = _service.Analyze(Array.Empty<PnPDriver>(), Array.Empty<StoreDriverPackage>());
        report.Count.Should().Be(0);
    }
}
