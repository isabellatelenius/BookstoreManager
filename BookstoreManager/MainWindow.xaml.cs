using System.Windows;
using BookstoreManager.Data;
using BookstoreManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreManager;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        Loaded += MainWindow_Loaded;
    }

    private async void MainWindow_Loaded(
        object sender, RoutedEventArgs e)
    {
        try
        {
            await using var context = BookstoreContextFactory.Create();

            var bookCount = await context.Set<Böcker>().CountAsync();

            MessageBox.Show(
                $"Database connection successful!\nBooks in catalogue: {bookCount}");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Database connection failed: {ex.Message}");
        }
    }
}