using DriverManager.Core.Models;

namespace DriverManager.Core.Services;

/// <summary>
/// Combina la lista de dispositivos PnP con la información WMI del driver activo
/// en cada dispositivo. Es la fuente de datos de la pestaña Dispositivos.
/// </summary>
public interface IDeviceInventoryService
{
    Task<Result<IReadOnlyList<DeviceWithDriver>>> GetDevicesAsync(CancellationToken ct = default);
}
