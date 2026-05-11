using System.Windows;
using Microsoft.Win32;

namespace DriverManager.App.Services;

public sealed class DialogService : IDialogService
{
    public string? PickInfFile()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Archivos INF (*.inf)|*.inf",
            Multiselect = false
        };
        return dlg.ShowDialog() == true ? dlg.FileName : null;
    }

    public string? PickZipFile()
    {
        var dlg = new OpenFileDialog
        {
            Filter = "Archivos ZIP (*.zip)|*.zip",
            Multiselect = false
        };
        return dlg.ShowDialog() == true ? dlg.FileName : null;
    }

    public string? PickFolder()
    {
        var dlg = new OpenFolderDialog();
        return dlg.ShowDialog() == true ? dlg.FolderName : null;
    }

    public bool Confirm(string title, string message)
        => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes;

    public void ShowInfo(string title, string message)
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Information);

    public void ShowError(string title, string message)
        => MessageBox.Show(message, title, MessageBoxButton.OK, MessageBoxImage.Error);
}
