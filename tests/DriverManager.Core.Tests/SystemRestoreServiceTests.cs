using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class SystemRestoreServiceTests
{
    [Fact]
    public async Task CreateRestorePoint_returns_success_when_powershell_exits_zero()
    {
        var service = new SystemRestoreService(
            (_, _) => Task.FromResult((ExitCode: 0, StdOut: "Created", StdErr: "")));
        var r = await service.CreateRestorePointAsync("Antes de limpieza");
        r.IsSuccess.Should().BeTrue();
    }

    [Fact]
    public async Task CreateRestorePoint_returns_failure_when_powershell_exits_nonzero()
    {
        var service = new SystemRestoreService(
            (_, _) => Task.FromResult((ExitCode: 1, StdOut: "", StdErr: "System Restore not enabled")));
        var r = await service.CreateRestorePointAsync("Test");
        r.IsFailure.Should().BeTrue();
        r.Error.Should().Contain("System Restore not enabled");
    }

    [Fact]
    public async Task CreateRestorePoint_passes_description_to_powershell()
    {
        string? captured = null;
        var service = new SystemRestoreService((script, _) =>
        {
            captured = script;
            return Task.FromResult((ExitCode: 0, StdOut: "", StdErr: ""));
        });
        await service.CreateRestorePointAsync("Antes de limpieza importante");
        captured.Should().Contain("Antes de limpieza importante");
    }
}
