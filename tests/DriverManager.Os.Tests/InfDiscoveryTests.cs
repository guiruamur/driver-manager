using DriverManager.Core.Models;
using DriverManager.Os.FileSystem;
using FluentAssertions;
using Xunit;

namespace DriverManager.Os.Tests;

public class InfDiscoveryTests
{
    [Fact]
    public void Discovers_inf_files_recursively()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"dm-inf-{Guid.NewGuid():N}");
        Directory.CreateDirectory(Path.Combine(temp, "sub"));
        File.WriteAllText(Path.Combine(temp, "a.inf"), "; INF\r\n[Version]\r\nClass=Display\r\nDriverVer=06/01/2024,31.0.15.4633\r\n");
        File.WriteAllText(Path.Combine(temp, "sub", "b.inf"), "; INF\r\n[Version]\r\nClass=Net\r\n");
        File.WriteAllText(Path.Combine(temp, "ignore.txt"), "junk");

        try
        {
            var discovered = InfDiscovery.Discover(temp).ToList();
            discovered.Should().HaveCount(2);
            discovered.Should().Contain(x => x.FileName == "a.inf");
            discovered.Should().Contain(x => x.FileName == "b.inf");
            var a = discovered.Single(x => x.FileName == "a.inf");
            a.ClassName.Should().Be("Display");
            a.Version.Should().Contain("31.0.15.4633");
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }

    [Fact]
    public void Returns_empty_for_directory_with_no_inf()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"dm-empty-{Guid.NewGuid():N}");
        Directory.CreateDirectory(temp);
        try
        {
            InfDiscovery.Discover(temp).Should().BeEmpty();
        }
        finally
        {
            Directory.Delete(temp, recursive: true);
        }
    }
}
