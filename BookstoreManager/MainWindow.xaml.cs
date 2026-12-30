using System.Windows;
using BookstoreManager.ViewModels;

namespace BookstoreManager;

public partial class MainWindow : Window
{
    private readonly MainViewModel _viewModel = new();

    public MainWindow()
    {
        InitializeComponent();

        DataContext = _viewModel;

        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(
        object sender, RoutedEventArgs e)
    {
        Loaded -= MainWindow_Loaded;

        await _viewModel.InitializeAsync();
    }
}