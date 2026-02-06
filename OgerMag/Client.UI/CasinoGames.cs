using System;
using System.Linq;
using System.Collections.Generic;

namespace Client.UI;

/// <summary>
/// Manages all casino games available in the application.
/// </summary>
public class CasinoGames
{
    private readonly Enemy _enemy = new Enemy();
    private readonly Random _random = new Random();

    public void ShowInfo()
    {
        RenderUI.ShowInfoMenu();
        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            RenderUI.ShowInvalidChoice();
            return;
        }

        if (choice == 0) return;
        
        if (choice >= 1 && choice <= 6)
        {
            Console.WriteLine(RenderUI.GetInfo(choice - 1));
        }
        else
        {
            RenderUI.ShowInvalidChoice();
        }
    }
        
    public void PlayRoulette(User user)
    {
        RenderUI.ShowRouletteColorOptions();
        if (!int.TryParse(Console.ReadLine(), out int chooseColor) || chooseColor < 1 || chooseColor > 3)
        {
            RenderUI.ShowInvalidChoice();
            return;
        }

        RenderUI.ShowBetPrompt(user.Money);
        if (!int.TryParse(Console.ReadLine(), out int betMoney) || !IsValidBet(betMoney, user.Money))
        {
            RenderUI.ShowInvalidBet();
            return;
        }

        MoneyManager.SubtractMoney(user, betMoney);
        int casinoResult = _random.Next(37);
        ProcessRouletteBet(user, chooseColor, betMoney, casinoResult);
    }

    private void ProcessRouletteBet(User user, int chooseColor, int betMoney, int result)
    {
        bool won = false;
        string colorName = "";
        ConsoleColor color = ConsoleColor.White;

        switch (chooseColor)
        {
            case 1:
                color = ConsoleColor.Red;
                colorName = "Red";
                won = result > 0 && result <= 18;
                break;
            case 2:
                color = ConsoleColor.Black;
                colorName = "Black";
                won = result > 18 && result <= 36;
                break;
            case 3:
                color = ConsoleColor.Green;
                colorName = "Green";
                won = result == 0;
                break;
        }

        Console.ForegroundColor = color;
        RenderUI.ShowRouletteBet(colorName, betMoney);
        Console.ResetColor();

        if (won)
        {
            int multiplier = chooseColor == 3 ? 3 : 2;
            user.Money += betMoney * multiplier;
            RenderUI.ShowWinMessage(user.Money);
        }
        else
        {
            RenderUI.ShowLossMessage(user.Money);
        }
    }

    private bool IsValidBet(int betMoney, int userBalance)
    {
        return betMoney > 0 && betMoney <= userBalance;
    }

    public void PlayUkrainianRoulette(User user)
    {
        int maxValue = 8;
        const int minValue = 1;

        for (int i = 0; i < 8; i++)
        {
            RenderUI.ShowUkrainianRoulettePrompt();
            if (!int.TryParse(Console.ReadLine(), out int chooseDrum) || chooseDrum < minValue || chooseDrum > 8)
            {
                RenderUI.ShowInvalidChoice();
                return;
            }

            int deathChamber = _random.Next(minValue, maxValue);
            RenderUI.ShowChosenNumber(chooseDrum);

            if (chooseDrum == deathChamber)
            {
                user.Money = 0;
                RenderUI.ShowDeathMessage(user.Money);
                break;
            }

            maxValue--;
            int newBalance = user.Money * user.Money;
            if (newBalance > user.Money)
            {
                MoneyManager.AddMoney(user, newBalance - user.Money);
            }
            RenderUI.ShowSurvivalMessage(user.Money);

            RenderUI.ShowContinueRulet();
            if (int.TryParse(Console.ReadLine(), out int agree) && agree == 2)
            {
                break;
            }
        }
    }

    public void PlaySlotMachine(User user)
    {
        Console.Clear();
        RenderUI.CenterText("--- Slot Machine ---");
        RenderUI.ShowSlotBetOptions();
        
        if (!int.TryParse(Console.ReadLine(), out int slotChoice) || slotChoice < 1 || slotChoice > 3)
        {
            RenderUI.ShowInvalidChoice();
            return;
        }

        int betMoney = slotChoice switch
        {
            1 => 50,
            2 => 100,
            3 => 1500,
            _ => 0
        };

        if (!MoneyManager.CanAfford(user, betMoney))
        {
            RenderUI.ShowInsufficientFunds();
            return;
        }

        MoneyManager.SubtractMoney(user, betMoney);
        RenderUI.ShowSlotBet(betMoney);
        
        string[] fruitSymbols = { "🍒", "🍇", "🍊", "🍋", "🔔", "⭐" };
        var slotResult = SpinSlots(fruitSymbols);
        
        RenderUI.ShowSlotResult(slotResult);
        ProcessSlotResult(user, slotResult, betMoney);
    }

    private string[] SpinSlots(string[] symbols)
    {
        string[] slotResult = new string[3];
        Console.CursorVisible = false;
        RenderUI.CenterText("... STARTING! ...\n");
        
        for (int i = 0; i < 20; i++)
        {
            Console.Clear();
            for (int j = 0; j < slotResult.Length; j++)
            {
                slotResult[j] = symbols[_random.Next(symbols.Length)];
            }
            RenderUI.ShowSpinningFruits(slotResult);
            Thread.Sleep(50);
        }
        
        for (int i = 0; i < slotResult.Length; i++)
        {
            slotResult[i] = symbols[_random.Next(symbols.Length)];
        }
        Console.WriteLine();
        Console.CursorVisible = true;
        
        return slotResult;
    }

    private void ProcessSlotResult(User user, string[] slotResult, int betMoney)
    {
        bool allSame = slotResult.Distinct().Count() == 1;
        bool twoSame = slotResult.GroupBy(x => x).Any(g => g.Count() >= 2);

        Console.WriteLine();
        if (allSame)
        {
            int winnings = betMoney * 5;
            MoneyManager.AddMoney(user, winnings);
            RenderUI.ShowSlotAllMatchWin(user.Money);
        }
        else if (twoSame)
        {
            int winnings = betMoney * 2;
            MoneyManager.AddMoney(user, winnings);
            RenderUI.ShowSlotTwoMatchWin(user.Money);
        }
        else
        {
            RenderUI.ShowLossMessage(user.Money);
        }
    }

    public void BlackJack(User user)
    {
        RenderUI.ShowBJMenu();

        RenderUI.ShowBetPrompt(user.Money);
        if (!int.TryParse(Console.ReadLine(), out int betMoney) || !IsValidBet(betMoney, user.Money))
        {
            RenderUI.ShowInvalidBet();
            return;
        }

        MoneyManager.SubtractMoney(user, betMoney);

        int[] bjCards = new int[3];
        for (int i = 0; i < bjCards.Length; i++)
        {
            bjCards[i] = _random.Next(2, 12);
        }

        RenderUI.ShowBJCard(bjCards);

        RenderUI.AskToChange();
        if (int.TryParse(Console.ReadLine(), out int playerAgrees) && playerAgrees == 1)
        {
            RenderUI.CangeCard();
            if (int.TryParse(Console.ReadLine(), out int cardToChange) && cardToChange >= 1 && cardToChange <= 3)
            {
                bjCards[cardToChange - 1] = _random.Next(2, 12);
            }
            else
            {
                RenderUI.ShowInvalidChoice();
            }
        }

        int playerSum = bjCards.Sum();
        Console.WriteLine($"You have: {playerSum}");

        int dealerSum = _random.Next(15, 22);
        Console.WriteLine($"Dealer have: {dealerSum}");

        if (playerSum > 21)
        {
            Console.WriteLine("More than 21! You lost.");
            RenderUI.ShowLossMessage(user.Money);
        }
        else if (dealerSum > 21 || playerSum > dealerSum)
        {
            Console.WriteLine("You win!");
            MoneyManager.AddMoney(user, betMoney * 2);
            RenderUI.ShowWinMessage(user.Money);
        }
        else if (playerSum < dealerSum)
        {
            Console.WriteLine("You lost!");
            RenderUI.ShowLossMessage(user.Money);
        }
        else
        {
            Console.WriteLine("Draw!");
            MoneyManager.AddMoney(user, betMoney);
        }
    }

        public void PlayHigherLower(User user)
    {
        RenderUI.ShowBetPrompt(user.Money);
        if (!int.TryParse(Console.ReadLine(), out int betMoney) || !IsValidBet(betMoney, user.Money))
        {
            RenderUI.ShowInvalidBet();
            return;
        }

        MoneyManager.SubtractMoney(user, betMoney);

        int currentNumber = _random.Next(1, 101);
        Console.WriteLine($"Your current number: {currentNumber}");

        Console.WriteLine("Next number will be?:");
        Console.WriteLine("1. Higher");
        Console.WriteLine("2. Lower");

        if (!int.TryParse(Console.ReadLine(), out int choice) || (choice != 1 && choice != 2))
        {
            RenderUI.ShowInvalidChoice();
            return;
        }

        int nextNumber = _random.Next(1, 101);
        Console.WriteLine($"Next number: {nextNumber}");

        bool isHigher = nextNumber > currentNumber;
        bool isLower = nextNumber < currentNumber;

        if ((choice == 1 && isHigher) || (choice == 2 && isLower))
        {
            MoneyManager.AddMoney(user, betMoney * 2);
            RenderUI.ShowWinMessage(user.Money);
        }
        else
        {
            RenderUI.ShowLossMessage(user.Money);
        }
    }
}

