using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;
using DriverManager.Os.SetupApi;

namespace DriverManager.Os.Wmi;

public sealed class PnpEnumerator : IPnpEnumerator
{
    private readonly ISetupApi _setupApi;

    public PnpEnumerator(ISetupApi setupApi)
    {
        _setupApi = setupApi;
    }

    public IReadOnlyList<PnPDriver> Enumerate()
    {
        return _setupApi.EnumerateAllPresentDevices()
            .Select(MapToPnPDriver)
            .ToList();
    }

    private static PnPDriver MapToPnPDriver(RawDeviceInfo raw)
    {
        var name = !string.IsNullOrWhiteSpace(raw.Description) ? raw.Description!
                 : !string.IsNullOrWhiteSpace(raw.FriendlyName) ? raw.FriendlyName!
                 : raw.DeviceInstanceId;

        var problemCode = ProblemCodeMapper.MapFromInt(raw.ProblemCode);
        var status = raw.HasProblem
            ? DriverStatus.Error
            : (raw.IsStarted ? DriverStatus.Running : DriverStatus.Stopped);

        return new PnPDriver
        {
            Name = name,
            Provider = raw.Manufacturer,
            ClassName = raw.ClassName,
            ClassGuid = raw.ClassGuid,
            DeviceInstanceId = raw.DeviceInstanceId,
            HardwareIds = raw.HardwareIds,
            ProblemCode = problemCode,
            Status = status
        };
    }
}
