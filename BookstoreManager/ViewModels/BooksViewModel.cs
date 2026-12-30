using System.Windows;
using BookstoreManager.Commands;
using BookstoreManager.Models;
using BookstoreManager.Services;

namespace BookstoreManager.ViewModels;

public class AuthorChoice : ViewModelBase
{
    private bool _isSelected;

    public int Id { get; set; }
    public string Name { get; set; } = "";

    public bool IsSelected
    {
        get => _isSelected;
        set => SetProperty(ref _isSelected, value);
    }
}

public class BooksViewModel : ViewModelBase
{
    private readonly BookService _service = new();

    public event Func<Task>? CatalogueChanged;



    private List<Böcker> _allBooks = new();
    private List<Förlag> _publishers = new();
    private List<Genrer> _genres = new();
    private List<AuthorChoice> _authors = new();

    private Böcker? _selectedBook;

    private string _searchText = "";
    private string _isbn = "";
    private string _title = "";
    private string _language = "";
    private string _price = "";
    private string _pageCount = "";

    private DateTime? _publicationDate;
    private int _publisherId;
    private int _genreId;

    private bool _isReady = true;
    private string _status = "Select a book or create a new one.";

    public List<Böcker> Books => _allBooks
        .Where(b =>
            b.Titel.Contains(
                SearchText, StringComparison.OrdinalIgnoreCase)
            || b.Isbn13.Contains(SearchText))
        .ToList();

    public List<Förlag> Publishers
    {
        get => _publishers;
        set => SetProperty(ref _publishers, value);
    }

    public List<Genrer> Genres
    {
        get => _genres;
        set => SetProperty(ref _genres, value);
    }

    public List<AuthorChoice> Authors
    {
        get => _authors;
        set => SetProperty(ref _authors, value);
    }

    public Böcker? SelectedBook
    {
        get => _selectedBook;
        set
        {
            if (SetProperty(ref _selectedBook, value))
            {
                OnPropertyChanged(nameof(IsEditing));

                if (value != null)
                    LoadBookDetails(value);
                else
                    ClearForm();
            }
        }
    }

    public bool IsEditing => SelectedBook != null;

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
                OnPropertyChanged(nameof(Books));
        }
    }

    public string Isbn
    {
        get => _isbn;
        set => SetProperty(ref _isbn, value);
    }

    public string Title
    {
        get => _title;
        set => SetProperty(ref _title, value);
    }

    public string Language
    {
        get => _language;
        set => SetProperty(ref _language, value);
    }

    public string Price
    {
        get => _price;
        set => SetProperty(ref _price, value);
    }

    public string PageCount
    {
        get => _pageCount;
        set => SetProperty(ref _pageCount, value);
    }

    public DateTime? PublicationDate
    {
        get => _publicationDate;
        set => SetProperty(ref _publicationDate, value);
    }

    public int PublisherId
    {
        get => _publisherId;
        set => SetProperty(ref _publisherId, value);
    }

    public int GenreId
    {
        get => _genreId;
        set => SetProperty(ref _genreId, value);
    }

    public bool IsReady
    {
        get => _isReady;
        set => SetProperty(ref _isReady, value);
    }

    public string Status
    {
        get => _status;
        set => SetProperty(ref _status, value);
    }

    public RelayCommand NewBookCommand { get; }
    public AsyncRelayCommand SaveBookCommand { get; }
    public AsyncRelayCommand DeleteBookCommand { get; }
    public AsyncRelayCommand RefreshCommand { get; }

    public BooksViewModel()
    {
        NewBookCommand = new(NewBook);

        SaveBookCommand = new(
            () => RunAsync(SaveBookAsync));

        DeleteBookCommand = new(
            () => RunAsync(DeleteBookAsync));

        RefreshCommand = new(InitializeAsync);
    }


    public Task RefreshAuthorsAsync()
    {
        return RunAsync(async () =>
        {
            var selectedIds = Authors
                .Where(a => a.IsSelected)
                .Select(a => a.Id)
                .ToHashSet();

            var authors = await _service.GetAuthorsAsync();

            Authors = authors.Select(a => new AuthorChoice
            {
                Id = a.Id,
                Name = $"{a.Förnamn} {a.Efternamn}",
                IsSelected = selectedIds.Contains(a.Id)
            }).ToList();
        });
    }


    public Task InitializeAsync()
    {
        return RunAsync(async () =>
        {
            Publishers = await _service.GetPublishersAsync();
            Genres = await _service.GetGenresAsync();

            var authors = await _service.GetAuthorsAsync();

            Authors = authors.Select(a => new AuthorChoice
            {
                Id = a.Id,
                Name = $"{a.Förnamn} {a.Efternamn}"
            }).ToList();

            await LoadBooksAsync();

            NewBook();
            Status = "Book catalogue loaded.";
        });
    }

    private async Task LoadBooksAsync()
    {
        _allBooks = await _service.GetBooksAsync();

        OnPropertyChanged(nameof(Books));
    }

    private void LoadBookDetails(Böcker book)
    {
        Isbn = book.Isbn13;
        Title = book.Titel;
        Language = book.Språk;
        Price = book.Pris.ToString();
        PageCount = book.AntalSidor?.ToString() ?? "";

        PublicationDate = book.Utgivningsdatum.ToDateTime(
            TimeOnly.MinValue);

        PublisherId = book.FörlagId;
        GenreId = book.GenreId;

        foreach (var author in Authors)
        {
            author.IsSelected = book.Författares
                .Any(a => a.Id == author.Id);
        }

        Status = "Editing selected book.";
    }

    private void NewBook()
    {
        SelectedBook = null;
        ClearForm();

        Status = "Enter details for a new book.";
    }

    private void ClearForm()
    {
        Isbn = "";
        Title = "";
        Language = "";
        Price = "";
        PageCount = "";
        PublicationDate = null;
        PublisherId = 0;
        GenreId = 0;

        foreach (var author in Authors)
            author.IsSelected = false;
    }

    private async Task SaveBookAsync()
    {
        if (!decimal.TryParse(Price, out decimal price))
            throw new ArgumentException("Enter a valid price.");

        if (!int.TryParse(PageCount, out int pageCount))
            throw new ArgumentException("Enter a valid page count.");

        if (PublicationDate == null)
            throw new ArgumentException("Select a publication date.");

        bool isEditing = IsEditing;

        var book = new Böcker
        {
            Isbn13 = isEditing
                ? SelectedBook!.Isbn13
                : Isbn.Trim(),

            Titel = Title.Trim(),
            Språk = Language.Trim(),
            Pris = price,
            AntalSidor = pageCount,

            Utgivningsdatum = DateOnly.FromDateTime(
                PublicationDate.Value),

            FörlagId = PublisherId,
            GenreId = GenreId
        };

        var authorIds = Authors
            .Where(a => a.IsSelected)
            .Select(a => a.Id)
            .ToList();

        if (isEditing)
            await _service.UpdateBookAsync(book, authorIds);
        else
            await _service.AddBookAsync(book, authorIds);

        await LoadBooksAsync();

        NewBook();

        Status = isEditing
            ? "Book updated successfully."
            : "Book added successfully.";
        await (CatalogueChanged?.Invoke() ?? Task.CompletedTask);
    }

    private async Task DeleteBookAsync()
    {
        if (SelectedBook == null)
            throw new InvalidOperationException("Select a book.");

        var result = MessageBox.Show(
            $"Delete {SelectedBook.Titel}?",
            "Confirm deletion",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning);

        if (result != MessageBoxResult.Yes)
            return;

        await _service.DeleteBookAsync(SelectedBook.Isbn13);

        await LoadBooksAsync();

        NewBook();

        Status = "Book deleted successfully.";
        await (CatalogueChanged?.Invoke() ?? Task.CompletedTask);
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