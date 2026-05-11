using System.Management;

namespace DriverManager.Os.Wmi;

public static class WmiHelpers
{
    public static string? GetString(ManagementBaseObject obj, string property)
    {
        try
        {
            var v = obj[property];
            return v?.ToString();
        }
        catch
        {
            return null;
        }
    }

    public static bool? GetBool(ManagementBaseObject obj, string property)
    {
        try
        {
            var v = obj[property];
            return v is bool b ? b : (bool?)null;
        }
        catch
        {
            return null;
        }
    }
}
