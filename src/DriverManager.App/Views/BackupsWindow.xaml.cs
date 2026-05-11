using System.Windows;
using DriverManager.App.ViewModels;

namespace DriverManager.App.Views;

public partial class BackupsWindow : Window
{
    public BackupsWindow(BackupsViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}
