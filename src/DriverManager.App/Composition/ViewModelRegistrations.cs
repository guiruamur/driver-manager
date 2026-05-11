using DriverManager.App.Dialogs;
using DriverManager.App.Services;
using DriverManager.App.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace DriverManager.App.Composition;

/// <summary>
/// Registers WPF presentation services and ViewModels. ViewModels are transient because
/// they hold mutable UI state — a fresh instance per resolution prevents leaks across windows.
/// </summary>
internal static class ViewModelRegistrations
{
    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<IDialogService, DialogService>();

        services.AddTransient<DashboardViewModel>();
        services.AddTransient<DevicesTabViewModel>();
        services.AddTransient<PnpTabViewModel>();
        services.AddTransient<StoreTabViewModel>();
        services.AddTransient<KernelTabViewModel>();
        services.AddTransient<PrinterTabViewModel>();
        services.AddTransient<EventLogTabViewModel>();
        services.AddTransient<HistoryTabViewModel>();
        services.AddTransient<MainWindowViewModel>();
        services.AddTransient<BackupsViewModel>();
        services.AddTransient<InstallDialogViewModel>();

        return services;
    }
}
