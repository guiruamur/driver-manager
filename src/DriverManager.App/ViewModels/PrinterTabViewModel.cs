using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class PrinterTabViewModel : ObservableObject
{
    private readonly IPrinterDriverService _service;

    [ObservableProperty] private bool _isLoading;
    [ObservableProperty] private string? _errorMessage;
    [ObservableProperty] private string _searchText = string.Empty;
    [ObservableProperty] private PrinterDriver? _selectedDriver;

    public ObservableCollection<PrinterDriver> Drivers { get; } = new();
    public ICollectionView DriversView { get; }

    public PrinterTabViewModel(IPrinterDriverService service)
    {
        _service = service;
        DriversView = CollectionViewSource.GetDefaultView(Drivers);
        DriversView.Filter = Filter;
    }

    partial void OnSearchTextChanged(string value) => DriversView.Refresh();

    private bool Filter(object obj)
    {
        if (obj is not PrinterDriver d) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var s = SearchText.Trim();
        return d.Name.Contains(s, StringComparison.OrdinalIgnoreCase)
            || (d.Provider?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await _service.GetPrinterDriversAsync(ct);
            if (result.IsFailure) { ErrorMessage = result.Error; return; }
            Drivers.Clear();
            foreach (var d in result.Value.OrderBy(x => x.Name))
                Drivers.Add(d);
        }
        finally { IsLoading = false; }
    }
}
