namespace BackEnd.Core.Models.Repositories;

/// <summary>
/// Interface for user registration repository.
/// Will be implemented with PostgreSQL.
/// </summary>
public interface IRegistrationRepository
{
    Task<bool> RegisterAsync(string username, string password);
    Task<bool> UserExistsAsync(string username);
}