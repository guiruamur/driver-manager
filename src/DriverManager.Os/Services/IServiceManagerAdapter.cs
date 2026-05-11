using DriverManager.Core.Models;

namespace DriverManager.Os.Services;

public interface IServiceManagerAdapter
{
    IReadOnlyList<KernelDriver> EnumerateKernelDrivers();
}
