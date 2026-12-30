using System.Windows;
using BookstoreManager.Commands;
using BookstoreManager.Models;
using BookstoreManager.Services;

namespace BookstoreManager.ViewModels;

public class InventoryViewModel : ViewModelBase
{
    private readonly InventoryService _service = new();

    private List<Butiker> _stores = new();
    private List<Böcker> _books = new();
    private List<InventoryRow> _inventory = new();

    private Butiker? _selectedStore;
    private Böcker? _selectedBook;
    private InventoryRow? _selectedStock;

    private string _quantity = "1";
    private string _status = "Select a store.";
    private bool _isReady = true;

    public List<Butiker> Stores
    {
        get => _stores;
        set => SetProperty(ref _stores, value);
    }

    public List<Böcker> Books
    {
        get => _books;
        set => SetProperty(ref _books, value);
    }

    public List<InventoryRow> Inventory
    {
        get => _inventory;
        set => SetProperty(ref _inventory, value);
    }

    public Butiker? SelectedStore
    {
        get => _selectedStore;
        set
        {
            if (SetProperty(ref _selectedStore, value))
            {
                Inventory = new();
                SelectedStock = null;
                Status = "Click Load inventory to view stock.";
            }
        }
    }

    public Böcker? SelectedBook
    {
        get => _selectedBook;
        set => SetProperty(ref _selectedBook, value);
    }

    public InventoryRow? SelectedStock
    {
        get => _selectedStock;
        set
        {
            if (SetProperty(ref _selectedStock, value)
                && value != null)
            {
                Quantity = value.Quantity.ToString();
            }
        }
    }

    public string Quantity
    {
        get => _quantity;
        set => SetProperty(ref _quantity, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public bool IsReady
    {
        get => _isReady;
        set => SetProperty(ref _isReady, value);
    }

    public AsyncRelayCommand LoadInventoryCommand { get; }
    public AsyncRelayCommand AddStockCommand { get; }
    public AsyncRelayCommand UpdateStockCommand { get; }
    public AsyncRelayCommand RemoveStockCommand { get; }

    public InventoryViewModel()
    {
        LoadInventoryCommand = new(RefreshCatalogueAsync);

        AddStockCommand = new(
            () => RunAsync(AddStockAsync));

        UpdateStockCommand = new(
            () => RunAsync(UpdateStockAsync));

        RemoveStockCommand = new(
            () => RunAsync(RemoveStockAsync));
    }



    public Task RefreshCatalogueAsync()
    {
        return RunAsync(async () =>
        {
            var selectedIsbn = SelectedBook?.Isbn13;

            Books = await _service.GetBooksAsync();

            SelectedBook = Books.FirstOrDefault(
                b => b.Isbn13 == selectedIsbn);

            if (SelectedStore != null)
                await LoadInventoryAsync();
        });
    }


    public Task InitializeAsync()
    {
        return RunAsync(async () =>
        {
            Stores = await _service.GetStoresAsync();
            Books = await _service.GetBooksAsync();

            SelectedStore = Stores.FirstOrDefault();

            if (SelectedStore != null)
                await LoadInventoryAsync();
            else
                Status = "No stores found.";
        });
    }

    private async Task LoadInventoryAsync()
    {
        if (SelectedStore == null)
            throw new InvalidOperationException("Select a store.");

        Inventory = await _service.GetInventoryAsync(
            SelectedStore.Id);

        SelectedStock = null;

        Status = $"{Inventory.Count} book titles in inventory.";
    }

    private async Task AddStockAsync()
    {
        if (SelectedStore == null || SelectedBook == null)
            throw new InvalidOperationException(
                "Select a store and a book.");

        int quantity = GetQuantity(false);

        await _service.AddStockAsync(
            SelectedStore.Id,
            SelectedBook.Isbn13,
            quantity);

        await LoadInventoryAsync();

        Status = "Stock added successfully.";
    }

    private async Task UpdateStockAsync()
    {
        if (SelectedStore == null || SelectedStock == null)
            throw new InvalidOperationException(
                "Select an inventory record.");

        int quantity = GetQuantity(true);

        await _service.UpdateStockAsync(
            SelectedStore.Id,
            SelectedStock.Isbn,
            quantity);

        await LoadInventoryAsync();

        Status = "Stock quantity updated successfully.";
    }

    private async Task RemoveStockAsync()
    {
        if (SelectedStore == null || SelectedStock == null)
            throw new InvalidOperationException(
                "Select an inventory record.");

        var result = MessageBox.Show(
            $"Remove {SelectedStock.Title} from this store?",
            "Confirm removal",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        await _service.RemoveStockAsync(
            SelectedStore.Id,
            SelectedStock.Isbn);

        await LoadInventoryAsync();

        Status = "Inventory record removed successfully.";
    }

    private int GetQuantity(bool allowZero)
    {
        if (!int.TryParse(Quantity, out int quantity)
            || quantity < 0
            || (!allowZero && quantity == 0))
        {
            throw new ArgumentException(
                allowZero
                    ? "Enter a non-negative whole number."
                    : "Enter a positive whole number.");
        }

        return quantity;
    }

    private async Task RunAsync(Func<Task> operation)
    {
        if (!IsReady)
            return;

        IsReady = false;
        Status = "Working...";

        try
        {
            await operation();
        }
        catch (Microsoft.EntityFrameworkCore.DbUpdateException ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            Status = "The changes could not be saved. " +
                     "Check the entered values and related records.";
        }
        catch (ArgumentException ex)
        {
            Status = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            Status = ex.Message.Length <= 200
                ? ex.Message
                : "The operation could not be completed.";
        }
        catch (System.Data.Common.DbException ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            Status = "Could not communicate with the database. " +
                     "Check the connection and try again.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);

            Status = "An unexpected error occurred. Please try again.";
        }
        finally
        {
            IsReady = true;
        }
    }
}