namespace DriverManager.Os.Pnputil;

public interface IPnputil
{
    Task<PnputilResult> EnumDriversAsync(CancellationToken ct = default);
    Task<PnputilResult> AddDriverAsync(string infPath, bool installAfterAdd, CancellationToken ct = default);
    Task<PnputilResult> DeleteDriverAsync(string oemInfName, bool force, CancellationToken ct = default);
    Task<PnputilResult> ExportDriverAsync(string oemInfName, string destinationDir, CancellationToken ct = default);
    Task<PnputilResult> RawAsync(string args, CancellationToken ct = default);
}

public sealed record PnputilResult(int ExitCode, string StdOut, string StdErr);
