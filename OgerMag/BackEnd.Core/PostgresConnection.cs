namespace BackEnd.Core;

/// <summary>
/// PostgreSQL connection and configuration.
/// This will be the main database connection for the application.
/// </summary>
public class PostgresConnection
{
    // Connection string template for PostgreSQL
    // Format: "Server=localhost;Port=5432;Database=ogermag;User Id=postgres;Password=password;"
    private readonly string _connectionString;

    public PostgresConnection(string connectionString)
    {
        _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
    }

    /// <summary>
    /// Gets the PostgreSQL connection string.
    /// </summary>
    public string GetConnectionString() => _connectionString;

    /// <summary>
    /// Validates the connection string format.
    /// </summary>
    public static bool IsValidConnectionString(string connectionString)
    {
        return !string.IsNullOrWhiteSpace(connectionString) &&
               connectionString.Contains("Server=") &&
               connectionString.Contains("Database=");
    }
}
