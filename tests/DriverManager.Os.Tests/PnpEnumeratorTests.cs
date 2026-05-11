using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;
using DriverManager.Os.SetupApi;
using DriverManager.Os.Wmi;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace DriverManager.Os.Tests;

public class PnpEnumeratorTests
{
    [Fact]
    public void Enumerate_maps_RawDeviceInfo_to_PnPDriver_correctly()
    {
        var setupApi = Substitute.For<ISetupApi>();
        setupApi.EnumerateAllPresentDevices().Returns(new[]
        {
            new RawDeviceInfo(
                DeviceInstanceId: "PCI\\VEN_10DE&DEV_2484\\4&1234",
                Description: "NVIDIA GeForce RTX 3070",
                FriendlyName: null,
                Manufacturer: "NVIDIA",
                ClassName: "Display",
                ClassGuid: "{4d36e968-e325-11ce-bfc1-08002be10318}",
                HardwareIds: new[] { "PCI\\VEN_10DE&DEV_2484", "PCI\\VEN_10DE" },
                ProblemCode: 0,
                IsStarted: true,
                HasProblem: false)
        });

        var enumerator = new PnpEnumerator(setupApi);

        var result = enumerator.Enumerate();

        result.Should().HaveCount(1);
        var driver = result[0];
        driver.Name.Should().Be("NVIDIA GeForce RTX 3070");
        driver.Provider.Should().Be("NVIDIA");
        driver.ClassName.Should().Be("Display");
        driver.HardwareIds.Should().HaveCount(2);
        driver.Status.Should().Be(DriverStatus.Running);
        driver.ProblemCode.Should().Be(ProblemCode.None);
        driver.HasProblem.Should().BeFalse();
    }

    [Fact]
    public void Enumerate_marks_problem_code_when_device_has_error()
    {
        var setupApi = Substitute.For<ISetupApi>();
        setupApi.EnumerateAllPresentDevices().Returns(new[]
        {
            new RawDeviceInfo(
                DeviceInstanceId: "USB\\VID_FFFF&PID_0001\\X",
                Description: "Generic USB Device",
                FriendlyName: null,
                Manufacturer: null,
                ClassName: "USB",
                ClassGuid: "{36fc9e60-c465-11cf-8056-444553540000}",
                HardwareIds: new[] { "USB\\VID_FFFF&PID_0001" },
                ProblemCode: 28,
                IsStarted: false,
                HasProblem: true)
        });

        var driver = new PnpEnumerator(setupApi).Enumerate().Single();
        driver.ProblemCode.Should().Be(ProblemCode.DeviceFailedDriverLoad);
        driver.HasProblem.Should().BeTrue();
        driver.Status.Should().Be(DriverStatus.Error);
    }

    [Fact]
    public void Enumerate_uses_FriendlyName_when_Description_is_null()
    {
        var setupApi = Substitute.For<ISetupApi>();
        setupApi.EnumerateAllPresentDevices().Returns(new[]
        {
            new RawDeviceInfo(
                DeviceInstanceId: "X",
                Description: null,
                FriendlyName: "Realtek Audio",
                Manufacturer: "Realtek",
                ClassName: "MEDIA",
                ClassGuid: "{4d36e96c-e325-11ce-bfc1-08002be10318}",
                HardwareIds: new[] { "HDAUDIO\\..." },
                ProblemCode: 0,
                IsStarted: true,
                HasProblem: false)
        });

        new PnpEnumerator(setupApi).Enumerate().Single().Name.Should().Be("Realtek Audio");
    }

    [Fact]
    public void Enumerate_falls_back_to_DeviceInstanceId_if_no_name_available()
    {
        var setupApi = Substitute.For<ISetupApi>();
        setupApi.EnumerateAllPresentDevices().Returns(new[]
        {
            new RawDeviceInfo(
                DeviceInstanceId: "ROOT\\UNKNOWN\\0000",
                Description: null,
                FriendlyName: null,
                Manufacturer: null,
                ClassName: null,
                ClassGuid: null,
                HardwareIds: Array.Empty<string>(),
                ProblemCode: 0,
                IsStarted: false,
                HasProblem: false)
        });

        new PnpEnumerator(setupApi).Enumerate().Single().Name.Should().Be("ROOT\\UNKNOWN\\0000");
    }
}
