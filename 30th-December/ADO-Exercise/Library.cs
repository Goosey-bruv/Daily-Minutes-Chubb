using Dapper;
using Microsoft.Data.SqlClient;

const string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

// 3.1 Connection (open & close using a using block)
using (var connection = new SqlConnection(connectionString))
{
    connection.Open();
    Console.WriteLine($"Connected to: {connection.Database}\n");
}

// 3.2 Read all books
Console.WriteLine("--- 3.2 All Books ---");
using (var connection = new SqlConnection(connectionString))
{
    connection.Open();
    using var cmd = new SqlCommand(
        "SELECT Id, Title, Category, AvailableCopies FROM Books ORDER BY Id",
        connection);
    using SqlDataReader reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        Console.WriteLine(
            $"{reader.GetInt32(0)}: {reader.GetString(1)} | {reader.GetString(2)} | Copies: {reader.GetInt32(3)}");
    }
}

// 3.3 Filter by category (parameterized)
Console.Write("\n--- 3.3 Enter category to filter (e.g., Technology): ");
string category = Console.ReadLine()?.Trim() ?? string.Empty;

using (var connection = new SqlConnection(connectionString))
{
    connection.Open();
    using var cmd = new SqlCommand(
        "SELECT Id, Title, AvailableCopies FROM Books WHERE Category = @Category ORDER BY Id",
        connection);
    cmd.Parameters.AddWithValue("@Category", category);

    using SqlDataReader reader = cmd.ExecuteReader();
    bool any = false;
    while (reader.Read())
    {
        any = true;
        Console.WriteLine($"{reader.GetInt32(0)}: {reader.GetString(1)} (Copies: {reader.GetInt32(2)})");
    }
    if (!any) Console.WriteLine("No books found in that category.");
}

// 3.4 Insert book
int newBookId;
using (var connection = new SqlConnection(connectionString))
{
    connection.Open();
    using var cmd = new SqlCommand(
        @"INSERT INTO Books (Title, Category, AvailableCopies)
          OUTPUT INSERTED.Id
          VALUES (@Title, @Category, @Copies)",
        connection);
    cmd.Parameters.AddWithValue("@Title", "Data Structures");
    cmd.Parameters.AddWithValue("@Category", "Technology");
    cmd.Parameters.AddWithValue("@Copies", 5);

    newBookId = (int)cmd.ExecuteScalar()!;
    Console.WriteLine($"\n--- 3.4 Inserted 'Data Structures' with Id={newBookId} ---");
}

// 3.5 Update to 7 copies, then delete ONLY that book by ID
using (var connection = new SqlConnection(connectionString))
{
    connection.Open();

    using var updateCmd = new SqlCommand(
        "UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id",
        connection);
    updateCmd.Parameters.AddWithValue("@Copies", 7);
    updateCmd.Parameters.AddWithValue("@Id", newBookId);
    int updatedRows = updateCmd.ExecuteNonQuery();
    Console.WriteLine($"--- 3.5 Updated rows: {updatedRows} ---");

    using var deleteCmd = new SqlCommand(
        "DELETE FROM Books WHERE Id = @Id",
        connection);
    deleteCmd.Parameters.AddWithValue("@Id", newBookId);
    int deletedRows = deleteCmd.ExecuteNonQuery();
    Console.WriteLine($"Deleted rows: {deletedRows} ---");
}

// 3.6 Scalar COUNT(*)
using (var connection = new SqlConnection(connectionString))
{
    connection.Open();
    using var cmd = new SqlCommand("SELECT COUNT(*) FROM Books", connection);
    int totalBooks = (int)cmd.ExecuteScalar()!;
    Console.WriteLine($"\n--- 3.6 Total books: {totalBooks} ---");
}

// 3.7 Transaction: borrow BookId 1 with LoanCode 'L003', then retry 'L003' to force rollback
Console.WriteLine("\n--- 3.7 Transaction Test ---");
BorrowBook(connectionString, bookId: 1, loanCode: "L003", borrower: "Anil");
BorrowBook(connectionString, bookId: 1, loanCode: "L003", borrower: "Anil"); // Expected PK failure + rollback
PrintBookStock(connectionString, bookId: 1);

static void BorrowBook(string connStr, int bookId, string loanCode, string borrower)
{
    using var connection = new SqlConnection(connStr);
    connection.Open();
    using SqlTransaction tx = connection.BeginTransaction();

    try
    {
        using var decrementCmd = new SqlCommand(
            @"UPDATE Books
              SET AvailableCopies = AvailableCopies - 1
              WHERE Id = @BookId AND AvailableCopies > 0",
            connection,
            tx);
        decrementCmd.Parameters.AddWithValue("@BookId", bookId);

        int rowsAffected = decrementCmd.ExecuteNonQuery();
        if (rowsAffected == 0)
        {
            throw new InvalidOperationException($"No copies available for BookId {bookId}.");
        }

        using var insertLoanCmd = new SqlCommand(
            @"INSERT INTO BookLoans (LoanCode, BookId, Borrower)
              VALUES (@LoanCode, @BookId, @Borrower)",
            connection,
            tx);
        insertLoanCmd.Parameters.AddWithValue("@LoanCode", loanCode);
        insertLoanCmd.Parameters.AddWithValue("@BookId", bookId);
        insertLoanCmd.Parameters.AddWithValue("@Borrower", borrower);
        insertLoanCmd.ExecuteNonQuery();

        tx.Commit();
        Console.WriteLine($"Committed loan {loanCode} for {borrower}.");
    }
    catch (Exception ex)
    {
        tx.Rollback();
        Console.WriteLine($"Rolled back loan {loanCode}: {ex.Message}");
    }
}

static void PrintBookStock(string connStr, int bookId)
{
    using var connection = new SqlConnection(connStr);
    connection.Open();
    using var cmd = new SqlCommand(
        "SELECT AvailableCopies FROM Books WHERE Id = @Id",
        connection);
    cmd.Parameters.AddWithValue("@Id", bookId);
    object? result = cmd.ExecuteScalar();
    Console.WriteLine($"BookId {bookId} AvailableCopies after test: {result}");
}