using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class DevicesTabViewModel : ObservableObject
{
    private readonly IDeviceInventoryService _service;

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private bool _showOnlyBad;
    [ObservableProperty] private bool _showOnlyMissingDriver;
    [ObservableProperty] private DeviceWithDriver? _selectedDevice;

    public ObservableCollection<DeviceWithDriver> Devices { get; } = new();
    public ICollectionView DevicesView { get; }

    public DevicesTabViewModel(IDeviceInventoryService service)
    {
        _service = service;
        DevicesView = CollectionViewSource.GetDefaultView(Devices);
        DevicesView.Filter = Filter;
    }

    partial void OnSearchTextChanged(string value) => DevicesView.Refresh();
    partial void OnShowOnlyBadChanged(bool value) => DevicesView.Refresh();
    partial void OnShowOnlyMissingDriverChanged(bool value) => DevicesView.Refresh();

    private bool Filter(object obj)
    {
        if (obj is not DeviceWithDriver d) return false;
        if (ShowOnlyBad && d.Health != DeviceHealth.Bad) return false;
        if (ShowOnlyMissingDriver && !string.IsNullOrWhiteSpace(d.DriverInfName)) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var s = SearchText.Trim();
        return d.DeviceName.Contains(s, StringComparison.OrdinalIgnoreCase)
            || (d.DriverInfName?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false)
            || (d.Manufacturer?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false)
            || (d.ClassName?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await _service.GetDevicesAsync(ct);
            if (result.IsFailure) { ErrorMessage = result.Error; return; }
            Devices.Clear();
            foreach (var d in result.Value.OrderBy(x => x.ClassName).ThenBy(x => x.DeviceName))
                Devices.Add(d);
        }
        finally { IsLoading = false; }
    }
}
