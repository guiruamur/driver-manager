namespace DriverManager.Os.Wmi;

public interface IPnpSignedDriverEnumerator
{
    IReadOnlyDictionary<string, DriverWmiInfo> Enumerate();
}

public sealed record DriverWmiInfo(
    string DeviceId,
    string? InfName,
    string? DriverProvider,
    string? DriverVersion,
    DateTime? DriverDate,
    bool? IsSigned,
    string? Signer,
    string? Manufacturer,
    string? DeviceName);
