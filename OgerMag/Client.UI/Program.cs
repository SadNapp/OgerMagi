using System;
using System.Text;
using BackEnd.mongo;
using OgerMag.Models;

namespace Client.UI;

internal class Program
{
    private static async Task Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Animated.AnimatedWaiting();
        RenderUI.ShowGameMenu();

        User? currentUser = AuthenticateUser();
        
        if (currentUser == null)
        {
            RenderUI.ShowGoodbyeMessage();
            return;
        }

        RunGameSession(currentUser);
        await Mongo.DataBase();
    }

    private static User? AuthenticateUser()
    {
        while (true)
        {
            RenderUI.ShowAuthMenu();
            var keyInfo = Console.ReadKey(true);
            Console.WriteLine();

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                return null;
            }

            if (!char.IsDigit(keyInfo.KeyChar))
            {
                RenderUI.ShowInvalidInput();
                Thread.Sleep(1500);
                continue;
            }

            if (!int.TryParse(keyInfo.KeyChar.ToString(), out int choice) || (choice != 1 && choice != 2))
            {
                RenderUI.ShowInvalidInput();
                Thread.Sleep(1500);
                continue;
            }

            Console.WriteLine("Enter username:");
            string? username = Console.ReadLine();
            Console.WriteLine("Enter password:");
            string? password = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                RenderUI.ShowInvalidInput();
                Thread.Sleep(1500);
                continue;
            }

            User? user = choice == 1
                ? AuthManager.Register(username, password)
                : AuthManager.Login(username, password);

            Thread.Sleep(1500);

            if (user != null)
                return user;
        }
    }

    private static void RunGameSession(User currentUser)
    {
        RenderUI.ShowWelcomeMessage(currentUser.Username, currentUser.Money);
        var games = new CasinoGames();
        bool continuePlaying = true;

        while (continuePlaying)
        {
            RenderUI.ShowGameSelectionMenu();
            Console.WriteLine($"Current balance: {currentUser.Money}");

            var keyInfo = Console.ReadKey(true);
            Console.WriteLine();

            if (keyInfo.Key == ConsoleKey.Escape)
            {
                continuePlaying = false;
                RenderUI.ShowGoodbyeMessage();
                break;
            }

            if (char.IsDigit(keyInfo.KeyChar) && int.TryParse(keyInfo.KeyChar.ToString(), out int choice))
            {
                HandleGameChoice(choice, games, currentUser);
            }
            else
            {
                RenderUI.ShowInvalidInput();
            }

            if (currentUser.Money <= 0)
            {
                RenderUI.ShowOutOfMoneyMessage();
                continuePlaying = false;
            }
            else
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey(true);
            }
        }
    }

    private static void HandleGameChoice(int choice, CasinoGames games, User currentUser)
    {
        switch (choice)
        {
            case 0:
                games.ShowInfo();
                break;
            case 1:
                games.PlayRoulette(currentUser);
                break;
            case 2:
                games.PlayUkrainianRoulette(currentUser);
                break;
            case 3:
                games.PlaySlotMachine(currentUser);
                break;
            case 4:
                games.BlackJack(currentUser);
                break;
            case 5:
                games.PlayHigherLower(currentUser);
                break;
            default:
                RenderUI.ShowInvalidGameChoice();
                break;
        }
    }
}