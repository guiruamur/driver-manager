using System.Windows;

namespace DriverManager.App.Dialogs;

public partial class InstallDialog : Window
{
    public InstallDialog(InstallDialogViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }

    private void DropZone_DragOver(object sender, System.Windows.DragEventArgs e)
    {
        e.Effects = e.Data.GetDataPresent(DataFormats.FileDrop)
            ? DragDropEffects.Copy
            : DragDropEffects.None;
        e.Handled = true;
    }

    private void DropZone_Drop(object sender, System.Windows.DragEventArgs e)
    {
        if (!e.Data.GetDataPresent(DataFormats.FileDrop)) return;
        var paths = (string[])e.Data.GetData(DataFormats.FileDrop);
        ((InstallDialogViewModel)DataContext).HandleDroppedPaths(paths);
        e.Handled = true;
    }

    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();
}
