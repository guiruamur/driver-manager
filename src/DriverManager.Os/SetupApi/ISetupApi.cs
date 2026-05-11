namespace DriverManager.Os.SetupApi;

public interface ISetupApi
{
    IEnumerable<RawDeviceInfo> EnumerateAllPresentDevices();
}

public sealed record RawDeviceInfo(
    string DeviceInstanceId,
    string? Description,
    string? FriendlyName,
    string? Manufacturer,
    string? ClassName,
    string? ClassGuid,
    IReadOnlyList<string> HardwareIds,
    int ProblemCode,
    bool IsStarted,
    bool HasProblem);
