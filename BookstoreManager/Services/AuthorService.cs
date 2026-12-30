using BookstoreManager.Data;
using BookstoreManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreManager.Services;

public class AuthorService
{
    // Retrieve all authors
    public async Task<List<Författare>> GetAuthorsAsync()
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<Författare>()
            .AsNoTracking()
            .OrderBy(a => a.Efternamn)
            .ThenBy(a => a.Förnamn)
            .ToListAsync();
    }

    // Create a new author
    public async Task AddAuthorAsync(
        string firstName,
        string lastName,
        DateOnly birthDate)
    {
        ValidateAuthor(firstName, lastName, birthDate);

        await using var context = BookstoreContextFactory.Create();

        var author = new Författare
        {
            Förnamn = firstName.Trim(),
            Efternamn = lastName.Trim(),
            Födelsedatum = birthDate
        };

        context.Set<Författare>().Add(author);

        await context.SaveChangesAsync();
    }

    // Update an existing author
    public async Task UpdateAuthorAsync(
        int id,
        string firstName,
        string lastName,
        DateOnly birthDate)
    {
        ValidateAuthor(firstName, lastName, birthDate);

        await using var context = BookstoreContextFactory.Create();

        var author = await context.Set<Författare>()
            .SingleOrDefaultAsync(a => a.Id == id);

        if (author == null)
            throw new InvalidOperationException("Author not found.");

        author.Förnamn = firstName.Trim();
        author.Efternamn = lastName.Trim();
        author.Födelsedatum = birthDate;

        await context.SaveChangesAsync();
    }

    // Delete an author safely
    public async Task DeleteAuthorAsync(int id)
    {
        await using var context = BookstoreContextFactory.Create();

        var author = await context.Set<Författare>()
            .SingleOrDefaultAsync(a => a.Id == id);

        if (author == null)
            throw new InvalidOperationException("Author not found.");

        bool hasBooks = await context.Set<Böcker>()
            .AnyAsync(b => b.Författares.Any(a => a.Id == id));

        if (hasBooks)
            throw new InvalidOperationException(
                "This author is linked to existing books. " +
                "Remove these relationships before deleting the author.");

        context.Set<Författare>().Remove(author);

        await context.SaveChangesAsync();
    }

    // Validate author details
    private static void ValidateAuthor(
        string firstName,
        string lastName,
        DateOnly birthDate)
    {
        if (string.IsNullOrWhiteSpace(firstName))
            throw new ArgumentException("First name is required.");

        if (string.IsNullOrWhiteSpace(lastName))
            throw new ArgumentException("Last name is required.");

        if (birthDate == default)
            throw new ArgumentException("Birth date is required.");

        if (birthDate > DateOnly.FromDateTime(DateTime.Today))
            throw new ArgumentException(
                "Birth date cannot be in the future.");
    }
}