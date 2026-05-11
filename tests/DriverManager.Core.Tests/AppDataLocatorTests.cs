using DriverManager.Core.Services;
using FluentAssertions;
using Xunit;

namespace DriverManager.Core.Tests;

public class AppDataLocatorTests
{
    [Fact]
    public void Returns_path_under_exe_dir_when_writable()
    {
        var temp = Path.Combine(Path.GetTempPath(), $"dm-test-{Guid.NewGuid():N}");
        Directory.CreateDirectory(temp);
        try
        {
            var locator = new AppDataLocator(temp,
                isWritable: _ => true,
                localAppDataProvider: () => "/should/not/be/used");
            locator.GetDataDirectory().Should().Be(Path.Combine(temp, "data"));
            locator.UsingFallback.Should().BeFalse();
        }
        finally { Directory.Delete(temp, recursive: true); }
    }

    [Fact]
    public void Falls_back_to_LocalAppData_when_exe_dir_not_writable()
    {
        var fakeLocal = Path.Combine(Path.GetTempPath(), $"dm-fake-local-{Guid.NewGuid():N}");
        try
        {
            var locator = new AppDataLocator(@"C:\Program Files\readonly",
                isWritable: _ => false,
                localAppDataProvider: () => fakeLocal);
            locator.GetDataDirectory().Should().Be(Path.Combine(fakeLocal, "DriverManager"));
            locator.UsingFallback.Should().BeTrue();
        }
        finally
        {
            if (Directory.Exists(Path.Combine(fakeLocal, "DriverManager")))
                Directory.Delete(fakeLocal, recursive: true);
        }
    }
}
