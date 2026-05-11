using System.Runtime.InteropServices;

namespace DriverManager.Os.SetupApi;

public sealed class SetupApi : ISetupApi
{
    public IEnumerable<RawDeviceInfo> EnumerateAllPresentDevices()
    {
        var deviceInfoSet = SetupApiNative.SetupDiGetClassDevs(
            IntPtr.Zero, IntPtr.Zero, IntPtr.Zero,
            SetupApiNative.DIGCF_ALLCLASSES | SetupApiNative.DIGCF_PRESENT);

        if (deviceInfoSet == SetupApiNative.INVALID_HANDLE_VALUE)
        {
            throw new InvalidOperationException(
                $"SetupDiGetClassDevs failed: {Marshal.GetLastWin32Error()}");
        }

        try
        {
            var devInfoData = new SetupApiNative.SP_DEVINFO_DATA
            {
                cbSize = (uint)Marshal.SizeOf<SetupApiNative.SP_DEVINFO_DATA>()
            };

            for (uint i = 0; SetupApiNative.SetupDiEnumDeviceInfo(deviceInfoSet, i, ref devInfoData); i++)
            {
                yield return BuildDeviceInfo(deviceInfoSet, devInfoData);
            }
        }
        finally
        {
            SetupApiNative.SetupDiDestroyDeviceInfoList(deviceInfoSet);
        }
    }

    private static RawDeviceInfo BuildDeviceInfo(IntPtr set, SetupApiNative.SP_DEVINFO_DATA data)
    {
        var instanceId = GetDeviceInstanceId(set, data) ?? "<unknown>";
        var description = GetStringProperty(set, data, SetupApiNative.SPDRP_DEVICEDESC);
        var friendlyName = GetStringProperty(set, data, SetupApiNative.SPDRP_FRIENDLYNAME);
        var manufacturer = GetStringProperty(set, data, SetupApiNative.SPDRP_MFG);
        var className = GetStringProperty(set, data, SetupApiNative.SPDRP_CLASS);
        var classGuid = GetStringProperty(set, data, SetupApiNative.SPDRP_CLASSGUID);
        var hardwareIds = GetMultiStringProperty(set, data, SetupApiNative.SPDRP_HARDWAREID);

        var (status, problemCode) = GetDevNodeStatus(data.DevInst);
        var hasProblem = (status & SetupApiNative.DN_HAS_PROBLEM) != 0;
        var isStarted = (status & SetupApiNative.DN_STARTED) != 0;

        return new RawDeviceInfo(
            instanceId,
            description,
            friendlyName,
            manufacturer,
            className,
            classGuid,
            hardwareIds,
            hasProblem ? problemCode : 0,
            isStarted,
            hasProblem);
    }

    private static string? GetDeviceInstanceId(IntPtr set, SetupApiNative.SP_DEVINFO_DATA data)
    {
        var buffer = new char[1024];
        if (SetupApiNative.SetupDiGetDeviceInstanceId(set, ref data, buffer, (uint)buffer.Length, out var required))
        {
            return new string(buffer, 0, (int)required - 1);
        }
        return null;
    }

    private static string? GetStringProperty(IntPtr set, SetupApiNative.SP_DEVINFO_DATA data, uint property)
    {
        var buffer = new byte[2048];
        if (SetupApiNative.SetupDiGetDeviceRegistryProperty(
            set, ref data, property, out _, buffer, (uint)buffer.Length, out var required))
        {
            var len = (int)required - 2;
            if (len <= 0) return null;
            return System.Text.Encoding.Unicode.GetString(buffer, 0, len);
        }
        return null;
    }

    private static IReadOnlyList<string> GetMultiStringProperty(
        IntPtr set, SetupApiNative.SP_DEVINFO_DATA data, uint property)
    {
        var buffer = new byte[4096];
        if (!SetupApiNative.SetupDiGetDeviceRegistryProperty(
            set, ref data, property, out _, buffer, (uint)buffer.Length, out var required))
        {
            return [];
        }
        var raw = System.Text.Encoding.Unicode.GetString(buffer, 0, (int)required);
        return raw.Split('\0', StringSplitOptions.RemoveEmptyEntries);
    }

    private static (uint Status, int ProblemCode) GetDevNodeStatus(uint devInst)
    {
        var rc = SetupApiNative.CM_Get_DevNode_Status(out var status, out var problem, devInst, 0);
        return rc == SetupApiNative.CR_SUCCESS ? (status, (int)problem) : (0, 0);
    }
}
