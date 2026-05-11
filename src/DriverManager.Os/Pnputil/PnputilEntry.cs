namespace DriverManager.Os.Pnputil;

public sealed record PnputilEntry(
    string OemInfName,
    string OriginalName,
    string? Provider,
    string? ClassName,
    string? ClassGuid,
    string? Version,
    DateTime? Date,
    string? Signer);
