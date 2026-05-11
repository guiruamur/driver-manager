using System.Windows;
using DriverManager.App.Composition;
using DriverManager.App.SingleInstance;
using DriverManager.App.ViewModels;
using DriverManager.App.Views;
using Microsoft.Extensions.DependencyInjection;

namespace DriverManager.App;

public partial class App : Application
{
    private SingleInstanceGuard? _guard;
    private IServiceProvider? _services;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        _guard = new SingleInstanceGuard();
        if (!_guard.TryAcquire())
        {
            MessageBox.Show(
                "Driver Manager ya está abierto.",
                "Driver Manager",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown();
            return;
        }

        _services = new ServiceCollection()
            .AddOsAdapters()
            .AddDomainServices()
            .AddPresentation()
            .BuildServiceProvider();

        var window = new MainWindow
        {
            DataContext = _services.GetRequiredService<MainWindowViewModel>()
        };
        window.Loaded += async (_, _) =>
        {
            var vm = (MainWindowViewModel)window.DataContext;
            await Task.WhenAll(
                vm.Dashboard.LoadCommand.ExecuteAsync(null),
                vm.Devices.LoadCommand.ExecuteAsync(null),
                vm.PnpTab.LoadCommand.ExecuteAsync(null),
                vm.StoreTab.LoadCommand.ExecuteAsync(null),
                vm.KernelTab.LoadCommand.ExecuteAsync(null),
                vm.PrinterTab.LoadCommand.ExecuteAsync(null),
                vm.HistoryTab.LoadCommand.ExecuteAsync(null));
        };
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _guard?.Dispose();
        if (_services is IDisposable d) d.Dispose();
        base.OnExit(e);
    }
}
