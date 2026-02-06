namespace Client.UI;

/// <summary>
/// Represents a user with authentication and money management.
/// Properties align with future PostgreSQL database schema.
/// </summary>
public class User
{
    // Will be set from database when PostgreSQL is integrated
    public int Id { get; set; }
    
    public required string Username { get; set; }
    public required string Password { get; set; }
    public int Money { get; set; }
    
    // Track when user registered and last login
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime LastLogin { get; set; } = DateTime.UtcNow;
}