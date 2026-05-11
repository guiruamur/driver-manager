using DriverManager.Core.Models;
using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class ExportServiceTests
{
    [Fact]
    public async Task Export_pnp_to_csv_writes_header_and_rows()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"dm-export-{Guid.NewGuid():N}.csv");
        try
        {
            var service = new ExportService();
            var pnp = new[]
            {
                new PnPDriver { Name = "GPU", DeviceInstanceId = "X1", Provider = "NVIDIA", ClassName = "Display" },
                new PnPDriver { Name = "Net,with comma", DeviceInstanceId = "X2", Provider = "Intel" }
            };
            var r = await service.ExportPnpToCsvAsync(pnp, temp);
            r.IsSuccess.Should().BeTrue();

            var content = File.ReadAllText(temp);
            content.Should().StartWith("Name,Provider,ClassName,Version,Date,Status,ProblemCode,Signature,DeviceInstanceId");
            content.Should().Contain("\"Net,with comma\"", because: "los valores con comas deben estar entre comillas");
            content.Should().Contain("GPU,NVIDIA,Display");
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    [Fact]
    public async Task Export_to_json_serializes_payload()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"dm-export-{Guid.NewGuid():N}.json");
        try
        {
            var r = await new ExportService().ExportToJsonAsync(new { hello = "world", n = 42 }, temp);
            r.IsSuccess.Should().BeTrue();
            File.ReadAllText(temp).Should().Contain("\"hello\":\"world\"").And.Contain("\"n\":42");
        }
        finally { if (File.Exists(temp)) File.Delete(temp); }
    }
}
