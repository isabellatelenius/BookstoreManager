namespace BookstoreManager.ViewModels;

public class MainViewModel : ViewModelBase
{
    public InventoryViewModel Inventory { get; } = new();

    public BooksViewModel Books { get; } = new();

    public AuthorsViewModel Authors { get; } = new();

    public async Task InitializeAsync()
    {
        await Inventory.InitializeAsync();
        await Books.InitializeAsync();
        await Authors.InitializeAsync();
    }
}