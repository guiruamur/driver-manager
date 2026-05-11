using System.IO;
using DriverManager.Core.Services;
using DriverManager.Os.EventLog;
using DriverManager.Os.PowerShell;
using DriverManager.Os.Pnputil;
using DriverManager.Os.Services;
using DriverManager.Os.Wmi;
using Microsoft.Extensions.DependencyInjection;
using CoreDriverWmiInfo = DriverManager.Core.Services.DriverWmiInfo;

namespace DriverManager.App.Composition;

/// <summary>
/// Maps OS adapters to higher-level domain services that the ViewModels consume.
/// Most services here wrap a Func that calls into the OS layer so the domain layer
/// stays free of Windows dependencies and can be tested with fakes.
/// </summary>
internal static class DomainServiceRegistrations
{
    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddSingleton(new AppDataLocator(AppContext.BaseDirectory));

        services.AddSingleton<IDriverEnumerationService>(sp =>
            new DriverEnumerationService(
                () => sp.GetRequiredService<IPnpEnumerator>().Enumerate()));

        services.AddSingleton<IDriverStoreService>(sp =>
        {
            var pnputil = sp.GetRequiredService<IPnputil>();
            var verifier = sp.GetRequiredService<ISignatureVerifier>();
            return new DriverStoreService(
                enumOutputProvider: async ct =>
                {
                    var r = await pnputil.EnumDriversAsync(ct);
                    // pnputil returns -1 even on success; only treat as failure if output isn't XML.
                    if (string.IsNullOrWhiteSpace(r.StdOut) || !r.StdOut.TrimStart().StartsWith("<?xml"))
                        throw new InvalidOperationException(
                            $"pnputil falló (exit {r.ExitCode}): {r.StdErr}\n{r.StdOut}");
                    return r.StdOut;
                },
                parser: raw => PnputilXmlParser.Parse(raw)
                    .Select(e => new RawStoreEntry(
                        e.OemInfName, e.OriginalName, e.Provider, e.ClassName,
                        e.ClassGuid, e.Version, e.Date, e.Signer)),
                resolveInfPath: oem =>
                {
                    var path = Path.Combine(@"C:\Windows\INF", oem);
                    return File.Exists(path) ? path : null;
                },
                verifier: verifier);
        });

        services.AddSingleton<IKernelDriverService>(sp =>
            new KernelDriverService(
                () => sp.GetRequiredService<IServiceManagerAdapter>().EnumerateKernelDrivers()));

        services.AddSingleton<IPrinterDriverService>(sp =>
            new PrinterDriverService(
                () => sp.GetRequiredService<IPrinterDriverEnumerator>().Enumerate()));

        services.AddSingleton<IDeviceInventoryService>(sp =>
            new DeviceInventoryService(
                () => sp.GetRequiredService<IPnpEnumerator>().Enumerate(),
                () =>
                {
                    var raw = sp.GetRequiredService<IPnpSignedDriverEnumerator>().Enumerate();
                    return raw.ToDictionary(
                        kv => kv.Key,
                        kv => new CoreDriverWmiInfo(
                            kv.Value.DeviceId, kv.Value.InfName, kv.Value.DriverProvider,
                            kv.Value.DriverVersion, kv.Value.DriverDate, kv.Value.IsSigned,
                            kv.Value.Signer, kv.Value.Manufacturer, kv.Value.DeviceName),
                        StringComparer.OrdinalIgnoreCase)
                        as IReadOnlyDictionary<string, CoreDriverWmiInfo>;
                }));

        services.AddSingleton<IDriverInstallService>(sp =>
        {
            var pnputil = sp.GetRequiredService<IPnputil>();
            return new DriverInstallService(
                install: async (path, ct) =>
                {
                    var r = await pnputil.AddDriverAsync(path, installAfterAdd: true, ct);
                    return (r.ExitCode, r.StdOut, r.StdErr);
                },
                uninstall: async (oem, ct) =>
                {
                    var r = await pnputil.DeleteDriverAsync(oem, force: true, ct);
                    return (r.ExitCode, r.StdOut, r.StdErr);
                });
        });

        services.AddSingleton<IBackupService>(sp =>
        {
            var pnputil = sp.GetRequiredService<IPnputil>();
            var locator = sp.GetRequiredService<AppDataLocator>();
            return new BackupService(
                backupsRoot: locator.GetBackupsDirectory(),
                export: async (oem, dest, ct) =>
                {
                    var r = await pnputil.ExportDriverAsync(oem, dest, ct);
                    return (r.ExitCode, r.StdOut, r.StdErr);
                },
                install: async (inf, _, ct) =>
                {
                    var r = await pnputil.AddDriverAsync(inf, installAfterAdd: true, ct);
                    return (r.ExitCode, r.StdOut, r.StdErr);
                },
                clock: () => DateTime.UtcNow);
        });

        services.AddSingleton<IEventLogService>(sp =>
            new EventLogService(
                (since, until, levels, max) =>
                    sp.GetRequiredService<IEventLogReaderAdapter>().Query(
                        new EventLogQuery { Since = since, Until = until, Levels = levels, MaxResults = max })));

        services.AddSingleton<IChangeLogService>(sp =>
        {
            var locator = sp.GetRequiredService<AppDataLocator>();
            return new ChangeLogService(Path.Combine(locator.GetLogsDirectory(), "changes.log"));
        });

        services.AddSingleton<IConflictAnalysisService, ConflictAnalysisService>();
        services.AddSingleton<IHealthReportService, HealthReportService>();
        services.AddSingleton<IExportService, ExportService>();

        services.AddSingleton<ISystemRestoreService>(_ =>
            new SystemRestoreService((script, ct) => PowerShellRunner.RunAsync(script, ct)));

        return services;
    }
}
