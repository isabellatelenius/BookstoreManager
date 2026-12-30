using Microsoft.EntityFrameworkCore;

namespace BookstoreManager.Data;

public static class BookstoreContextFactory
{
    public static BookstoreContext Create()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("BOOKSTORE_CONNECTION_STRING")
            ?? "Server=localhost;Database=Bokhandel_Lab2;Trusted_Connection=True;TrustServerCertificate=True;";

        var options = new DbContextOptionsBuilder<BookstoreContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new BookstoreContext(options);
    }
}