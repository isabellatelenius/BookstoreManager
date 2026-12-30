using BookstoreManager.Data;
using BookstoreManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreManager.Services;

// Handles book catalogue operations and maintains relationships with authors, publishers and genres.

public class BookService
{
    // Retrieve books with related entities
    public async Task<List<Böcker>> GetBooksAsync()
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<Böcker>()
            .AsNoTracking()
            .Include(b => b.Författares)
            .Include(b => b.Förlag)
            .Include(b => b.Genre)
            .OrderBy(b => b.Titel)
            .ToListAsync();
    }

    // Retrieve available authors
    public async Task<List<Författare>> GetAuthorsAsync()
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<Författare>()
            .AsNoTracking()
            .OrderBy(a => a.Efternamn)
            .ThenBy(a => a.Förnamn)
            .ToListAsync();
    }

    // Retrieve available publishers
    public async Task<List<Förlag>> GetPublishersAsync()
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<Förlag>()
            .AsNoTracking()
            .OrderBy(p => p.Namn)
            .ToListAsync();
    }

    // Retrieve available genres
    public async Task<List<Genrer>> GetGenresAsync()
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<Genrer>()
            .AsNoTracking()
            .OrderBy(g => g.Namn)
            .ToListAsync();
    }

    // Create a new book
    public async Task AddBookAsync(
        Böcker book, List<int> authorIds)
    {
        ValidateBook(book, authorIds);

        await using var context = BookstoreContextFactory.Create();

        bool exists = await context.Set<Böcker>()
            .AnyAsync(b => b.Isbn13 == book.Isbn13);

        if (exists)
            throw new InvalidOperationException(
                "A book with this ISBN already exists.");

        var authors = await context.Set<Författare>()
            .Where(a => authorIds.Contains(a.Id))
            .ToListAsync();

        if (authors.Count != authorIds.Distinct().Count())
            throw new InvalidOperationException(
                "One or more selected authors no longer exist.");

        book.Författares.Clear();

        foreach (var author in authors)
        {
            book.Författares.Add(author);
        }

        context.Set<Böcker>().Add(book);

        await context.SaveChangesAsync();
    }

    // Update an existing book
    public async Task UpdateBookAsync(
        Böcker updatedBook, List<int> authorIds)
    {
        ValidateBook(updatedBook, authorIds);

        await using var context = BookstoreContextFactory.Create();

        var book = await context.Set<Böcker>()
            .Include(b => b.Författares)
            .SingleOrDefaultAsync(
                b => b.Isbn13 == updatedBook.Isbn13);

        if (book == null)
            throw new InvalidOperationException("Book not found.");

        var authors = await context.Set<Författare>()
            .Where(a => authorIds.Contains(a.Id))
            .ToListAsync();

        if (authors.Count != authorIds.Distinct().Count())
            throw new InvalidOperationException(
                "One or more selected authors no longer exist.");

        book.Titel = updatedBook.Titel;
        book.Språk = updatedBook.Språk;
        book.Pris = updatedBook.Pris;
        book.Utgivningsdatum = updatedBook.Utgivningsdatum;
        book.AntalSidor = updatedBook.AntalSidor;
        book.FörlagId = updatedBook.FörlagId;
        book.GenreId = updatedBook.GenreId;

        book.Författares.Clear();

        foreach (var author in authors)
        {
            book.Författares.Add(author);
        }

        await context.SaveChangesAsync();
    }

    // Delete a book safely
    public async Task DeleteBookAsync(string isbn)
    {
        await using var context = BookstoreContextFactory.Create();

        var book = await context.Set<Böcker>()
            .Include(b => b.Författares)
            .SingleOrDefaultAsync(b => b.Isbn13 == isbn);

        if (book == null)
            throw new InvalidOperationException("Book not found.");

        bool hasOrders = await context.Set<Orderrader>()
            .AnyAsync(o => o.Isbn == isbn);

        if (hasOrders)
            throw new InvalidOperationException(
                "This book cannot be deleted because it has order history.");

        bool hasStock = await context.Set<LagerSaldo>()
            .AnyAsync(s => s.Isbn == isbn);

        if (hasStock)
            throw new InvalidOperationException(
                "Remove the book from all store inventories first.");

        book.Författares.Clear();

        context.Set<Böcker>().Remove(book);

        await context.SaveChangesAsync();
    }

    // Validate book information
    private static void ValidateBook(
        Böcker book, List<int> authorIds)
    {
        if (string.IsNullOrWhiteSpace(book.Isbn13)
            || book.Isbn13.Length != 13
            || !book.Isbn13.All(c => c >= '0' && c <= '9'))
        {
            throw new ArgumentException(
                "ISBN must contain exactly 13 digits.");
        }

        if (string.IsNullOrWhiteSpace(book.Titel))
            throw new ArgumentException("Title is required.");

        if (string.IsNullOrWhiteSpace(book.Språk))
            throw new ArgumentException("Language is required.");

        if (book.Pris < 0)
            throw new ArgumentException(
                "Price cannot be negative.");

        if (book.AntalSidor == null || book.AntalSidor <= 0)
            throw new ArgumentException(
                "Page count must be greater than zero.");

        if (book.Utgivningsdatum == default)
            throw new ArgumentException(
                "Publication date is required.");

        if (book.FörlagId <= 0)
            throw new ArgumentException("Select a publisher.");

        if (book.GenreId <= 0)
            throw new ArgumentException("Select a genre.");

        if (authorIds.Count == 0)
            throw new ArgumentException(
                "Select at least one author.");
    }
}