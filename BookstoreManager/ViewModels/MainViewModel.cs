namespace BookstoreManager.ViewModels;

public class MainViewModel : ViewModelBase
{
    public InventoryViewModel Inventory { get; } = new();

    public async Task InitializeAsync()
    {
        await Inventory.InitializeAsync();
    }
}