using DriverManager.Core.Models;

namespace DriverManager.Os.Wmi;

public interface IPnpEnumerator
{
    IReadOnlyList<PnPDriver> Enumerate();
}
