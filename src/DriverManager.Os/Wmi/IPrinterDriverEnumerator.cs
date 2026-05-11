using DriverManager.Core.Models;

namespace DriverManager.Os.Wmi;

public interface IPrinterDriverEnumerator
{
    IReadOnlyList<PrinterDriver> Enumerate();
}
