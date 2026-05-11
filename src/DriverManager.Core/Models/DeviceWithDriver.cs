using DriverManager.Core.Conflicts;

namespace DriverManager.Core.Models;

public enum DeviceHealth
{
    Neutral = 0,
    Good = 1,
    Bad = 2
}

public sealed class DeviceWithDriver
{
    public required string DeviceName { get; init; }
    public required string DeviceInstanceId { get; init; }
    public string? Manufacturer { get; init; }
    public string? ClassName { get; init; }
    public string? DriverInfName { get; init; }
    public string? DriverProvider { get; init; }
    public string? DriverVersion { get; init; }
    public DateTime? DriverDate { get; init; }
    public bool? DriverSigned { get; init; }
    public DriverStatus Status { get; init; } = DriverStatus.Unknown;
    public ProblemCode ProblemCode { get; init; } = ProblemCode.None;

    public bool HasProblem => ProblemCode != ProblemCode.None;

    public DeviceHealth Health
    {
        get
        {
            if (HasProblem) return DeviceHealth.Bad;
            if (Status == DriverStatus.Running && !string.IsNullOrWhiteSpace(DriverInfName))
                return DeviceHealth.Good;
            return DeviceHealth.Neutral;
        }
    }
}
