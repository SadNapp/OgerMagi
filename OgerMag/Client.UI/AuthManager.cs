using System;
using System.Collections.Generic;
using System.Linq;

namespace Client.UI;

/// <summary>
/// Manages user authentication and registration.
/// In the future, this will connect to a PostgreSQL database.
/// </summary>
public class AuthManager
{
    private static readonly List<User> Users = new List<User>();

    static AuthManager()
    {
        // Initialize with test users
        InitializeTestUsers();
    }

    private static void InitializeTestUsers()
    {
        if (!Users.Any())
        {
            Users.Add(new User { Username = "Anna", Password = "123", Money = 500 });
            Users.Add(new User { Username = "test", Password = "456", Money = 200 });
            Users.Add(new User { Username = "admin", Password = "111", Money = 999 });
        }
    }
    
    /// <summary>
    /// Registers a new user. In the future, this will use INSERT SQL query to PostgreSQL.
    /// </summary>
    public static User? Register(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Username and password cannot be empty.");
            return null;
        }

        if (Users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            Console.WriteLine("User with this name already exists.");
            return null;
        }

        var newUser = new User
        {
            Username = username,
            Password = password,
            Money = 100 // Starting balance for new users
        };
        
        Users.Add(newUser);
        Console.WriteLine($"Registration successful! Welcome, {username}");
        return newUser;
    }

    /// <summary>
    /// Logs in an existing user. In the future, this will use SELECT SQL query from PostgreSQL.
    /// </summary>
    public static User? Login(string username, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            Console.WriteLine("Username and password cannot be empty.");
            return null;
        }

        var user = Users.FirstOrDefault(u => 
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) && 
            u.Password == password);
        
        if (user != null)
        {
            Console.WriteLine("Login successful!");
            return user;
        }
        
        Console.WriteLine("Invalid username or password.");
        return null;
    }

    /// <summary>
    /// Updates user balance. In the future, this will use UPDATE SQL query.
    /// </summary>
    public static void UpdateUserBalance(User user)
    {
        var existingUser = Users.FirstOrDefault(u => u.Username.Equals(user.Username, StringComparison.OrdinalIgnoreCase));
        if (existingUser != null)
        {
            existingUser.Money = user.Money;
        }
    }
}

