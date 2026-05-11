using System.Management;

namespace DriverManager.Os.Wmi;

public sealed class PnpSignedDriverEnumerator : IPnpSignedDriverEnumerator
{
    public IReadOnlyDictionary<string, DriverWmiInfo> Enumerate()
    {
        var byDeviceId = new Dictionary<string, DriverWmiInfo>(StringComparer.OrdinalIgnoreCase);

        using var searcher = new ManagementObjectSearcher(
            "SELECT DeviceID, DeviceName, Manufacturer, InfName, DriverProviderName, DriverVersion, DriverDate, IsSigned, Signer FROM Win32_PnPSignedDriver");
        using var collection = searcher.Get();

        foreach (ManagementObject obj in collection)
        {
            var deviceId = WmiHelpers.GetString(obj, "DeviceID");
            if (string.IsNullOrWhiteSpace(deviceId)) { obj.Dispose(); continue; }

            var infName = WmiHelpers.GetString(obj, "InfName");
            var provider = WmiHelpers.GetString(obj, "DriverProviderName");
            var version = WmiHelpers.GetString(obj, "DriverVersion");
            var dateRaw = WmiHelpers.GetString(obj, "DriverDate");
            var isSigned = WmiHelpers.GetBool(obj, "IsSigned");
            var signer = WmiHelpers.GetString(obj, "Signer");
            var manufacturer = WmiHelpers.GetString(obj, "Manufacturer");
            var deviceName = WmiHelpers.GetString(obj, "DeviceName");

            DateTime? date = null;
            if (!string.IsNullOrWhiteSpace(dateRaw))
            {
                // WMI returns dates in CIM_DATETIME format: yyyymmddHHMMSS.mmmmmm+UUU
                try
                {
                    date = ManagementDateTimeConverter.ToDateTime(dateRaw);
                }
                catch
                {
                    // ignore parsing errors
                }
            }

            byDeviceId[deviceId] = new DriverWmiInfo(
                deviceId, infName, provider, version, date, isSigned, signer, manufacturer, deviceName);
            obj.Dispose();
        }

        return byDeviceId;
    }
}
