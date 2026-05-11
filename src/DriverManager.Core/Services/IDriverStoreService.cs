using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Lista los paquetes de drivers en el Driver Store de Windows (oem*.inf)
/// e identifica duplicados y problemas de firma.
/// </summary>
public interface IDriverStoreService
{
    Task<Result<IReadOnlyList<StoreDriverPackage>>> GetPackagesAsync(CancellationToken ct = default);
}
