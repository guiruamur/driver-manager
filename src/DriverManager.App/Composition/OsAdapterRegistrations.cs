using DriverManager.Os.EventLog;
using DriverManager.Os.Pnputil;
using DriverManager.Os.Services;
using DriverManager.Os.SetupApi;
using DriverManager.Os.Wmi;
using DriverManager.Os.WinTrust;
using DriverManager.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DriverManager.App.Composition;

/// <summary>
/// Wires the thin layer that talks to Windows (P/Invoke, WMI, subprocesses).
/// Keep these as singletons — they have no per-call state.
/// </summary>
internal static class OsAdapterRegistrations
{
    public static IServiceCollection AddOsAdapters(this IServiceCollection services)
    {
        services.AddSingleton<ISetupApi, SetupApi>();
        services.AddSingleton<IPnpEnumerator, PnpEnumerator>();
        services.AddSingleton<IPnpSignedDriverEnumerator, PnpSignedDriverEnumerator>();
        services.AddSingleton<IPnputil>(_ => new Pnputil());
        services.AddSingleton<IServiceManagerAdapter, ServiceManagerAdapter>();
        services.AddSingleton<IPrinterDriverEnumerator, PrinterDriverEnumerator>();
        services.AddSingleton<IEventLogReaderAdapter, EventLogReaderAdapter>();
        services.AddSingleton<ISignatureVerifier, WinTrustVerifier>();
        return services;
    }
}
