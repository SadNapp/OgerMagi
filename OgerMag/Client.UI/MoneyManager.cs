namespace Client.UI;

/// <summary>
/// Manages user money operations.
/// In the future, this will use SQL UPDATE queries to PostgreSQL.
/// </summary>
public static class MoneyManager
{
    public static void AddMoney(User user, int amount)
    {
        if (amount <= 0) return;
        user.Money += amount;
    }

    public static void SubtractMoney(User user, int amount)
    {
        if (amount <= 0) return;
        user.Money = Math.Max(0, user.Money - amount);
    }

    public static bool CanAfford(User user, int amount)
    {
        return user.Money >= amount;
    }
}