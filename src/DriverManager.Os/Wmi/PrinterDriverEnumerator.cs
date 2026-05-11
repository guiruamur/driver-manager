using System.Management;
using DriverManager.Core.Models;

namespace DriverManager.Os.Wmi;

public sealed class PrinterDriverEnumerator : IPrinterDriverEnumerator
{
    public IReadOnlyList<PrinterDriver> Enumerate()
    {
        var drivers = new List<PrinterDriver>();
        var printerToDriver = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

        // Build map driver name -> printers using it
        using (var p = new ManagementObjectSearcher("SELECT Name, DriverName FROM Win32_Printer"))
        using (var col = p.Get())
        {
            foreach (ManagementObject obj in col)
            {
                var driverName = WmiHelpers.GetString(obj, "DriverName");
                var printerName = WmiHelpers.GetString(obj, "Name");
                if (driverName is null) { obj.Dispose(); continue; }
                if (!printerToDriver.TryGetValue(driverName, out var printers))
                {
                    printers = new List<string>();
                    printerToDriver[driverName] = printers;
                }
                if (printerName is not null) printers.Add(printerName);
                obj.Dispose();
            }
        }

        using var searcher = new ManagementObjectSearcher("SELECT * FROM Win32_PrinterDriver");
        using var collection = searcher.Get();
        foreach (ManagementObject obj in collection)
        {
            var fullName = WmiHelpers.GetString(obj, "Name") ?? "<unknown>";
            // Format: "DriverName,Version,Environment"
            var parts = fullName.Split(',', 3);
            var name = parts.Length > 0 ? parts[0] : fullName;
            var environment = parts.Length > 2 ? parts[2] : null;

            var version = WmiHelpers.GetString(obj, "Version");
            var supplier = WmiHelpers.GetString(obj, "Supplier");

            printerToDriver.TryGetValue(name, out var printers);

            drivers.Add(new PrinterDriver
            {
                Name = name,
                Provider = supplier,
                Version = version,
                Environment = environment,
                AssociatedPrinters = (IReadOnlyList<string>?)printers ?? Array.Empty<string>()
            });
            obj.Dispose();
        }

        return drivers;
    }
}
