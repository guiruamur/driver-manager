using DriverManager.Core.Models;
using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class DriverInstallServiceTests
{
    [Fact]
    public async Task InstallInf_returns_success_when_pnputil_exits_zero()
    {
        var service = new DriverInstallService(
            install: (_, _) => Task.FromResult((ExitCode: 0, StdOut: "Driver added", StdErr: "")),
            uninstall: (_, _) => Task.FromResult((ExitCode: 0, StdOut: "", StdErr: "")));

        var result = await service.InstallInfAsync(@"C:\drivers\test.inf");

        result.IsSuccess.Should().BeTrue();
        result.Value.InfPath.Should().Be(@"C:\drivers\test.inf");
    }

    [Fact]
    public async Task InstallInf_returns_failure_with_stderr_when_pnputil_exits_nonzero()
    {
        var service = new DriverInstallService(
            install: (_, _) => Task.FromResult((ExitCode: 1, StdOut: "", StdErr: "INF malformed")),
            uninstall: (_, _) => Task.FromResult((ExitCode: 0, StdOut: "", StdErr: "")));

        var result = await service.InstallInfAsync(@"C:\drivers\bad.inf");

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("INF malformed");
        result.Error.Should().Contain("1");
    }

    [Fact]
    public async Task Uninstall_returns_success_when_pnputil_exits_zero()
    {
        var service = new DriverInstallService(
            install: (_, _) => Task.FromResult((ExitCode: 0, StdOut: "", StdErr: "")),
            uninstall: (_, _) => Task.FromResult((ExitCode: 0, StdOut: "Driver removed", StdErr: "")));

        var result = await service.UninstallPackageAsync("oem47.inf");
        result.IsSuccess.Should().BeTrue();
        result.Value.OemInfName.Should().Be("oem47.inf");
    }
}
