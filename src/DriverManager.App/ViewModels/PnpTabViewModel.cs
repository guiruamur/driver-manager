using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using DriverManager.Core.Conflicts;
using DriverManager.Core.Models;
using DriverManager.Core.Services;

namespace DriverManager.App.ViewModels;

public sealed partial class PnpTabViewModel : ObservableObject
{
    private readonly IDriverEnumerationService _service;

    [ObservableProperty]
    private bool _isLoading;

    [ObservableProperty]
    private string? _errorMessage;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private PnPDriver? _selectedDriver;

    [ObservableProperty]
    private string? _selectedProblemDescription;

    public ObservableCollection<PnPDriver> Drivers { get; } = new();

    public ICollectionView DriversView { get; }

    public PnpTabViewModel(IDriverEnumerationService service)
    {
        _service = service;
        DriversView = CollectionViewSource.GetDefaultView(Drivers);
        DriversView.Filter = FilterDriver;
    }

    partial void OnSearchTextChanged(string value) => DriversView.Refresh();

    partial void OnSelectedDriverChanged(PnPDriver? value)
    {
        SelectedProblemDescription = value is null
            ? null
            : ProblemCodeMapper.Describe(value.ProblemCode);
    }

    private bool FilterDriver(object obj)
    {
        if (obj is not PnPDriver d) return false;
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        var s = SearchText.Trim();
        return (d.Name?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false)
            || (d.Provider?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false)
            || (d.ClassName?.Contains(s, StringComparison.OrdinalIgnoreCase) ?? false);
    }

    [RelayCommand]
    private async Task LoadAsync(CancellationToken ct)
    {
        IsLoading = true;
        ErrorMessage = null;
        try
        {
            var result = await _service.GetPnpDriversAsync(ct);
            if (result.IsFailure)
            {
                ErrorMessage = result.Error;
                return;
            }
            Drivers.Clear();
            foreach (var d in result.Value.OrderBy(x => x.ClassName).ThenBy(x => x.Name))
                Drivers.Add(d);
        }
        finally
        {
            IsLoading = false;
        }
    }
}
