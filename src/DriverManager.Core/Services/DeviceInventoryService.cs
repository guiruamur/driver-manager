using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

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

public sealed class DeviceInventoryService : IDeviceInventoryService
{
    private readonly Func<IReadOnlyList<PnPDriver>> _pnpProvider;
    private readonly Func<IReadOnlyDictionary<string, DriverWmiInfo>> _wmiProvider;

    public DeviceInventoryService(
        Func<IReadOnlyList<PnPDriver>> pnpProvider,
        Func<IReadOnlyDictionary<string, DriverWmiInfo>> wmiProvider)
    {
        _pnpProvider = pnpProvider;
        _wmiProvider = wmiProvider;
    }

    public async Task<Result<IReadOnlyList<DeviceWithDriver>>> GetDevicesAsync(CancellationToken ct = default)
    {
        try
        {
            return await Task.Run(() =>
            {
                ct.ThrowIfCancellationRequested();
                var pnp = _pnpProvider();
                var wmi = _wmiProvider();
                ct.ThrowIfCancellationRequested();

                var result = pnp.Select(p =>
                {
                    wmi.TryGetValue(p.DeviceInstanceId, out var driver);

                    bool? signedNullable = driver?.IsSigned;
                    return new DeviceWithDriver
                    {
                        DeviceName = p.Name,
                        DeviceInstanceId = p.DeviceInstanceId,
                        Manufacturer = p.Provider ?? driver?.Manufacturer,
                        ClassName = p.ClassName,
                        DriverInfName = driver?.InfName,
                        DriverProvider = driver?.DriverProvider,
                        DriverVersion = driver?.DriverVersion,
                        DriverDate = driver?.DriverDate,
                        DriverSigned = signedNullable,
                        Status = p.Status,
                        ProblemCode = p.ProblemCode
                    };
                }).ToList();

                return Result<IReadOnlyList<DeviceWithDriver>>.Success((IReadOnlyList<DeviceWithDriver>)result);
            }, ct);
        }
        catch (OperationCanceledException)
        {
            return Result<IReadOnlyList<DeviceWithDriver>>.Failure("Operación cancelada por el usuario.");
        }
        catch (Exception ex)
        {
            return Result<IReadOnlyList<DeviceWithDriver>>.Failure(ex.Message);
        }
    }
}
