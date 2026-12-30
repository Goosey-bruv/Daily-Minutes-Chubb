using Dapper;
using Microsoft.Data.SqlClient;

const string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

using var connection = new SqlConnection(connectionString);
connection.Open();

// 4.1 Object mapping: Query<Book>()
Console.WriteLine("--- 4.1 All Books (Dapper) ---");
List<Book> books = connection.Query<Book>(
    "SELECT Id, Title, Category, AvailableCopies FROM Books ORDER BY Id").ToList();
foreach (var b in books)
{
    Console.WriteLine($"{b.Id}: {b.Title} | {b.Category} | Copies: {b.AvailableCopies}");
}

// 4.2 Read by ID
Console.Write("\n--- 4.2 Enter Book ID: ");
if (int.TryParse(Console.ReadLine(), out int lookupId))
{
    Book? book = connection.QuerySingleOrDefault<Book>(
        "SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Id = @Id",
        new { Id = lookupId });

    Console.WriteLine(book is null
        ? $"Book with ID {lookupId} does not exist."
        : $"Found: {book.Title} ({book.Category}) - {book.AvailableCopies} copies");
}

// 4.3 Insert & update using parameterized Execute()
int computerNetworksId = connection.ExecuteScalar<int>(
    @"INSERT INTO Books (Title, Category, AvailableCopies)
      OUTPUT INSERTED.Id
      VALUES (@Title, @Category, @AvailableCopies)",
    new { Title = "Computer Networks", Category = "Technology", AvailableCopies = 4 });

int updated = connection.Execute(
    "UPDATE Books SET AvailableCopies = @AvailableCopies WHERE Id = @Id",
    new { Id = computerNetworksId, AvailableCopies = 9 });
Console.WriteLine($"\n--- 4.3 Inserted ID {computerNetworksId}, updated rows: {updated} ---");

// 4.4 Delete by ID using Execute()
int deleted = connection.Execute(
    "DELETE FROM Books WHERE Id = @Id",
    new { Id = computerNetworksId });
Console.WriteLine($"--- 4.4 Deleted 'Computer Networks' rows: {deleted} ---");

// 4.5 Asynchronous operations
await RunAsyncExercisesAsync(connectionString);

static async Task RunAsyncExercisesAsync(string connStr)
{
    Console.WriteLine("\n--- 4.5 Async Operations ---");
    await using var asyncConn = new SqlConnection(connStr);
    await asyncConn.OpenAsync();

    IEnumerable<Book> asyncBooks = await asyncConn.QueryAsync<Book>(
        "SELECT Id, Title, Category, AvailableCopies FROM Books ORDER BY Id");
    foreach (var b in asyncBooks)
    {
        Console.WriteLine($"{b.Id}: {b.Title} ({b.AvailableCopies})");
    }

    int insertedAsync = await asyncConn.ExecuteAsync(
        @"INSERT INTO Books (Title, Category, AvailableCopies)
          VALUES (@Title, @Category, @AvailableCopies)",
        new { Title = "Nature Guide", Category = "Science", AvailableCopies = 3 });
    Console.WriteLine($"Inserted 'Nature Guide' async rows: {insertedAsync}");
}

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public int AvailableCopies { get; set; }
}
