namespace BackEnd.Core.Models.Repositories;

/// <summary>
/// Interface for user bank/balance repository.
/// Handles all financial operations with PostgreSQL.
/// </summary>
public interface IBalanceRepository
{
    Task<int> GetUserBalanceAsync(int userId);
    Task<bool> UpdateBalanceAsync(int userId, int newBalance);
    Task<bool> AddMoneyAsync(int userId, int amount);
    Task<bool> SubtractMoneyAsync(int userId, int amount);
}