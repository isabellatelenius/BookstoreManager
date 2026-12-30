using BookstoreManager.Data;
using BookstoreManager.Models;
using Microsoft.EntityFrameworkCore;

namespace BookstoreManager.Services;

public record InventoryRow(
    string Isbn,
    string Title,
    int Quantity);

public class InventoryService
{
    // Retrieve all stores
    public async Task<List<Butiker>> GetStoresAsync()
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<Butiker>()
            .AsNoTracking()
            .OrderBy(s => s.Butiksnamn)
            .ToListAsync();
    }

    // Retrieve all available books
    public async Task<List<Böcker>> GetBooksAsync()
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<Böcker>()
            .AsNoTracking()
            .OrderBy(b => b.Titel)
            .ToListAsync();
    }

    // Retrieve inventory for a selected store
    public async Task<List<InventoryRow>> GetInventoryAsync(int storeId)
    {
        await using var context = BookstoreContextFactory.Create();

        return await context.Set<LagerSaldo>()
            .AsNoTracking()
            .Where(s => s.ButikId == storeId)
            .Join(
                context.Set<Böcker>(),
                stock => stock.Isbn,
                book => book.Isbn13,
                (stock, book) => new
                {
                    stock.Isbn,
                    book.Titel,
                    stock.Antal
                })
            .OrderBy(row => row.Titel)
            .Select(row => new InventoryRow(
                row.Isbn,
                row.Titel,
                row.Antal))
            .ToListAsync();
    }

    // Add books to inventory
    public async Task AddStockAsync(
        int storeId, string isbn, int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException(
                "Quantity must be greater than zero.");

        await using var context = BookstoreContextFactory.Create();

        var stock = await context.Set<LagerSaldo>()
            .SingleOrDefaultAsync(s =>
                s.ButikId == storeId && s.Isbn == isbn);

        if (stock == null)
        {
            context.Set<LagerSaldo>().Add(new LagerSaldo
            {
                ButikId = storeId,
                Isbn = isbn,
                Antal = quantity
            });
        }
        else
        {
            stock.Antal = checked(stock.Antal + quantity);
        }

        await context.SaveChangesAsync();
    }

    // Update stock quantity
    public async Task UpdateStockAsync(
        int storeId, string isbn, int quantity)
    {
        if (quantity < 0)
            throw new ArgumentException(
                "Quantity cannot be negative.");

        await using var context = BookstoreContextFactory.Create();

        var stock = await context.Set<LagerSaldo>()
            .SingleOrDefaultAsync(s =>
                s.ButikId == storeId && s.Isbn == isbn);

        if (stock == null)
            throw new InvalidOperationException(
                "Inventory record not found.");

        stock.Antal = quantity;

        await context.SaveChangesAsync();
    }

    // Remove a book from a store's inventory
    public async Task RemoveStockAsync(
        int storeId, string isbn)
    {
        await using var context = BookstoreContextFactory.Create();

        var stock = await context.Set<LagerSaldo>()
            .SingleOrDefaultAsync(s =>
                s.ButikId == storeId && s.Isbn == isbn);

        if (stock == null)
            throw new InvalidOperationException(
                "Inventory record not found.");

        context.Set<LagerSaldo>().Remove(stock);

        await context.SaveChangesAsync();
    }
}