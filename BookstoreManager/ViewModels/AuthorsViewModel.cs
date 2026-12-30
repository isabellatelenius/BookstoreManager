using System.Windows;
using BookstoreManager.Commands;
using BookstoreManager.Models;
using BookstoreManager.Services;

namespace BookstoreManager.ViewModels;

public class AuthorsViewModel : ViewModelBase
{
    private readonly AuthorService _service = new();
    public event Func<Task>? AuthorsChanged;

    private List<Författare> _allAuthors = new();
    private Författare? _selectedAuthor;

    private string _firstName = "";
    private string _lastName = "";
    private DateTime? _birthDate;
    private string _searchText = "";
    private string _status = "Select an author or create a new one.";
    private bool _isReady = true;

    public List<Författare> Authors => _allAuthors
        .Where(a => $"{a.Förnamn} {a.Efternamn}"
            .Contains(SearchText, StringComparison.OrdinalIgnoreCase))
        .ToList();

    public Författare? SelectedAuthor
    {
        get => _selectedAuthor;
        set
        {
            if (SetProperty(ref _selectedAuthor, value))
            {
                if (value != null)
                {
                    FirstName = value.Förnamn;
                    LastName = value.Efternamn;

                    BirthDate = value.Födelsedatum is DateOnly date
                        ? date.ToDateTime(TimeOnly.MinValue)
                        : null;

                    Status = "Editing selected author.";
                }
                else
                {
                    ClearForm();
                }
            }
        }
    }

    public string FirstName
    {
        get => _firstName;
        set => SetProperty(ref _firstName, value);
    }

    public string LastName
    {
        get => _lastName;
        set => SetProperty(ref _lastName, value);
    }

    public DateTime? BirthDate
    {
        get => _birthDate;
        set => SetProperty(ref _birthDate, value);
    }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                OnPropertyChanged(nameof(Authors));
        }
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

    public RelayCommand NewAuthorCommand { get; }
    public AsyncRelayCommand SaveAuthorCommand { get; }
    public AsyncRelayCommand DeleteAuthorCommand { get; }
    public AsyncRelayCommand RefreshCommand { get; }

    public AuthorsViewModel()
    {
        NewAuthorCommand = new(NewAuthor);

        SaveAuthorCommand = new(
            () => RunAsync(SaveAuthorAsync));

        DeleteAuthorCommand = new(
            () => RunAsync(DeleteAuthorAsync));

        RefreshCommand = new(InitializeAsync);
    }

    public Task InitializeAsync()
    {
        return RunAsync(async () =>
        {
            await LoadAuthorsAsync();

            NewAuthor();

            Status = "Authors loaded.";
        });
    }

    private async Task LoadAuthorsAsync()
    {
        _allAuthors = await _service.GetAuthorsAsync();

        OnPropertyChanged(nameof(Authors));
    }

    private void NewAuthor()
    {
        SelectedAuthor = null;
        ClearForm();

        Status = "Enter details for a new author.";
    }

    private void ClearForm()
    {
        FirstName = "";
        LastName = "";
        BirthDate = null;
    }

    private async Task SaveAuthorAsync()
    {
        if (BirthDate == null)
            throw new ArgumentException("Select a birth date.");

        var birthDate = DateOnly.FromDateTime(BirthDate.Value);

        bool isEditing = SelectedAuthor != null;

        if (SelectedAuthor == null)
        {
            await _service.AddAuthorAsync(
                FirstName, LastName, birthDate);
        }
        else
        {
            await _service.UpdateAuthorAsync(
                SelectedAuthor.Id,
                FirstName,
                LastName,
                birthDate);
        }

        await LoadAuthorsAsync();

        NewAuthor();

        Status = isEditing
            ? "Author updated successfully."
            : "Author added successfully.";
        await (AuthorsChanged?.Invoke() ?? Task.CompletedTask);
    }

    private async Task DeleteAuthorAsync()
    {
        if (SelectedAuthor == null)
            throw new InvalidOperationException("Select an author.");

        var result = MessageBox.Show(
            $"Delete {SelectedAuthor.Förnamn} {SelectedAuthor.Efternamn}?",
            "Confirm deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        await _service.DeleteAuthorAsync(SelectedAuthor.Id);

        await LoadAuthorsAsync();

        NewAuthor();

        Status = "Author deleted successfully.";
        await (AuthorsChanged?.Invoke() ?? Task.CompletedTask);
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