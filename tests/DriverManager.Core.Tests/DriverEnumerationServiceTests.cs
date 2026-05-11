using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;
using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class DriverEnumerationServiceTests
{
    [Fact]
    public async Task GetPnpDriversAsync_returns_drivers_from_provider()
    {
        var fixture = new[]
        {
            new PnPDriver { Name = "X", DeviceInstanceId = "X1" }
        };
        var service = new DriverEnumerationService(() => fixture);

        var result = await service.GetPnpDriversAsync();

        result.IsSuccess.Should().BeTrue();
        result.Value.Should().BeEquivalentTo(fixture);
    }

    [Fact]
    public async Task GetPnpDriversAsync_returns_failure_when_provider_throws()
    {
        var service = new DriverEnumerationService(() =>
            throw new InvalidOperationException("setup api boom"));

        var result = await service.GetPnpDriversAsync();

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("setup api boom");
    }

    [Fact]
    public async Task GetPnpDriversAsync_can_be_cancelled()
    {
        var service = new DriverEnumerationService(() =>
        {
            Thread.Sleep(200);
            return Array.Empty<PnPDriver>();
        });
        using var cts = new CancellationTokenSource();
        cts.Cancel();

        var result = await service.GetPnpDriversAsync(cts.Token);

        result.IsFailure.Should().BeTrue();
        result.Error.Should().Contain("cancelad", because: "el mensaje en español dice 'cancelado'");
    }
}
