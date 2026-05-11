using DriverManager.Core.Conflicts;

namespace DriverManager.Core.Models;

public sealed class PnPDriver : DriverInfo
{
    public required string DeviceInstanceId { get; init; }
    public IReadOnlyList<string> HardwareIds { get; init; } = [];
    public string? ClassGuid { get; init; }
    public string? ClassName { get; init; }
    public ProblemCode ProblemCode { get; init; } = ProblemCode.None;
    public string? InfName { get; init; }

    public bool HasProblem => ProblemCode != ProblemCode.None;
}
