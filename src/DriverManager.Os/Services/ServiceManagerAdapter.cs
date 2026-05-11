using System.Management;
using DriverManager.Core.Models;
using DriverManager.Os.Wmi;

namespace DriverManager.Os.Services;

public sealed class ServiceManagerAdapter : IServiceManagerAdapter
{
    public IReadOnlyList<KernelDriver> EnumerateKernelDrivers()
    {
        var list = new List<KernelDriver>();
        using var searcher = new ManagementObjectSearcher(
            "SELECT * FROM Win32_SystemDriver");
        using var collection = searcher.Get();

        foreach (ManagementObject obj in collection)
        {
            var name = WmiHelpers.GetString(obj, "Name") ?? "<unknown>";
            var displayName = WmiHelpers.GetString(obj, "DisplayName");
            var pathRaw = WmiHelpers.GetString(obj, "PathName");
            var stateRaw = WmiHelpers.GetString(obj, "State");
            var startModeRaw = WmiHelpers.GetString(obj, "StartMode");
            var serviceType = WmiHelpers.GetString(obj, "ServiceType");

            list.Add(new KernelDriver
            {
                Name = displayName ?? name,
                ServiceName = name,
                DisplayName = displayName,
                BinaryPath = pathRaw,
                StartMode = ParseStartMode(startModeRaw),
                ServiceType = serviceType,
                Status = ParseStatus(stateRaw)
            });
            obj.Dispose();
        }
        return list;
    }

    private static ServiceStartMode ParseStartMode(string? mode) => mode switch
    {
        "Boot" => ServiceStartMode.Boot,
        "System" => ServiceStartMode.System,
        "Auto" => ServiceStartMode.Auto,
        "Manual" => ServiceStartMode.Manual,
        "Disabled" => ServiceStartMode.Disabled,
        _ => ServiceStartMode.Unknown
    };

    private static DriverStatus ParseStatus(string? state) => state switch
    {
        "Running" => DriverStatus.Running,
        "Stopped" => DriverStatus.Stopped,
        "Paused" => DriverStatus.Stopped,
        _ => DriverStatus.Unknown
    };
}
