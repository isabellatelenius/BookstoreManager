# Bookstore Manager

## Project Overview

Bookstore Manager is a database-driven desktop application developed as part of Lab 2 in the Database Administration course at IT-Högskolan.

The application provides an administrative interface for managing bookstore inventories, books and authors. It uses the relational SQL Server database developed in Lab 1.

## Technologies

- C#
- .NET 10
- WPF (Windows Presentation Foundation)
- XAML
- Entity Framework Core 10
- Microsoft SQL Server
- LINQ (Language Integrated Query)
- MVVM (Model-View-ViewModel)
- Git and GitHub

## Features

### Inventory Management

- Select a bookstore.
- Display the inventory of the selected store.
- Add existing books to the inventory.
- Update stock quantities.
- Remove books from a store's inventory.

### Book Management

- Display and search the book catalogue.
- Create, update and delete books.
- Manage ISBN, title, language, price, publication date and number of pages.
- Select existing publishers and genres.
- Associate books with one or more authors.

### Author Management

- Display and search authors.
- Create, update and delete authors.
- Validate personal information and birth dates.
- Prevent deletion of authors associated with existing books.

## Application Architecture

The application follows the MVVM design pattern to separate the user interface, application logic and database operations.

| Folder | Responsibility |
|---|---|
| Data | Database context and connection configuration |
| Models | Entity Framework Core database entities |
| Services | Database operations and business logic |
| ViewModels | Presentation logic and data binding |
| Views | WPF user interface |
| Commands | Synchronous and asynchronous commands |

## Database Integration

The application uses a Database First approach with Entity Framework Core.

The database entities and database context were generated from the existing SQL Server database using reverse engineering.

The original database from Lab 1 was preserved, and a separate database named `Bokhandel_Lab2` was created for this application.

The Books table was extended with the `AntalSidor` column to support the number of pages.

Existing books may have an unspecified number of pages, while the application requires a positive page count when creating or editing books.

## Asynchronous Operations

Database queries and changes are performed asynchronously using async/await and Entity Framework Core methods such as `ToListAsync`, `AnyAsync` and `SaveChangesAsync`.

This helps maintain a responsive user interface during database operations.

## Validation and Error Handling

The application includes:

- Validation of required fields.
- ISBN format and uniqueness validation.
- Stock quantity validation.
- Price and page count validation.
- Birth date validation.
- Protection against deletion of referenced records.
- User-friendly error and status messages.

## Improvements Based on Lab 1 Feedback

The feedback from Lab 1 was considered during development.

Date validation was improved by preventing future birth dates when registering or editing authors.

The existing relational database structure, many-to-many relationships and historical order information were preserved.

Additional improvements concerning employee role restrictions and anonymous purchases were identified as future development opportunities, as these are outside the current application's scope.

## Installation and Setup

### Requirements

- Windows
- Visual Studio with .NET desktop development support
- .NET 10 SDK
- SQL Server 2025 or a compatible newer version
- SQL Server Management Studio (SSMS)

### Database Setup

1. Open SQL Server Management Studio.
2. Connect to your local SQL Server instance.
3. Restore the provided `Bokhandel_Lab2.bak` backup file.
4. Name the restored database `Bokhandel_Lab2`.

### Application Setup

1. Clone the GitHub repository.
2. Open the solution in Visual Studio.
3. Restore the NuGet packages.
4. Verify the database connection.
5. Build the solution.
6. Press F5 to start the application.

The default database connection uses localhost and Windows Authentication.

A custom connection string can be supplied through the `BOOKSTORE_CONNECTION_STRING` environment variable.

## Testing

Manual functional testing was performed for:

- Database connectivity.
- Inventory management.
- Book management.
- Author management.
- Search functionality.
- Input validation.
- Relationship management.
- Error handling.
- Data persistence.
- User interface navigation.

## Future Improvements

- Role-based access control.
- Support for anonymous customer purchases.
- Automated unit and integration tests.
- Additional reporting and statistics.

## Developer

Isabella Telenius

.NET Developer Student  
IT-Högskolan

Lab 2 – Database-driven .NET application with Entity Framework Core

December 2026