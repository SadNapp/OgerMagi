using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;

namespace Client.UI;

public static class RenderUI
{
    // Приватний допоміжний метод для відображення тексту по центру з кольором та зсувом
    private static void CenterAndColorText(string text, ConsoleColor color, int verticalOffset = 0, bool clearLine = true)
    {
        try
        {
            if (string.IsNullOrEmpty(text)) return;
            
            string[] lines = text.Split(new[] { Environment.NewLine }, StringSplitOptions.None);
            int windowWidth = Console.WindowWidth;
            int windowHeight = Console.WindowHeight;
            int cursorTop = Console.CursorTop;

            Console.ForegroundColor = color;
            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i];
                int leftPadding = (windowWidth - line.Length) / 2;
                int currentTop = cursorTop + verticalOffset + i;
                
                if (currentTop < 0) currentTop = 0;
                if (currentTop >= windowHeight) currentTop = windowHeight - 1;

                Console.SetCursorPosition(0, currentTop);
                if (clearLine) Console.Write(new string(' ', windowWidth));
                
                Console.SetCursorPosition(leftPadding, currentTop);
                Console.Write(line);
            }
            Console.SetCursorPosition(0, cursorTop + lines.Length + verticalOffset);
            Console.ResetColor();
        }
        catch (Exception)
        {
            Console.ResetColor();
            Console.WriteLine(text);
        }
    }

    // Приватний допоміжний метод для відображення стилізованих повідомлень
    private static void ShowStyledMessage(string text, ConsoleColor color)
    {
        Console.Clear();
        CenterAndColorText(text, color);
        Thread.Sleep(1500); // Додано паузу для кращої видимості
    }

    // Новий метод для відображення анімації завантаження
    public static void ShowLoadingAnimation()
    {
        string[] frames = { "|", "/", "-", "\\" };
        Console.CursorVisible = false;
        int frameIndex = 0;
        int originalTop = Console.CursorTop;
        int originalLeft = Console.CursorLeft;

        Console.Write("Завантаження ");
        for (int i = 0; i < 20; i++)
        {
            Console.SetCursorPosition(originalLeft + "Завантаження ".Length, originalTop);
            Console.Write(frames[frameIndex]);
            frameIndex = (frameIndex + 1) % frames.Length;
            Thread.Sleep(100);
        }
        Console.SetCursorPosition(originalLeft, originalTop);
        Console.Write(new string(' ', 20));
        Console.CursorVisible = true;
    }

    // Новий метод для відображення заголовка гри
    public static void ShowGameTitle(string title, ConsoleColor color)
    {
        Console.Clear();
        string border = new string('═', title.Length + 4);
        CenterAndColorText($"╔{border}╗", color);
        CenterAndColorText($"║  {title}  ║", color);
        CenterAndColorText($"╚{border}╝", color);
        Console.WriteLine();
    }
    
    public static void ShowGameMenu()
    {
        string asciiArt = @"
  __        ___                            _             
  \ \      / / | ___ ___  _ __ ___   ___  (_)_ __        
   \ \ /\ / /| |/ __/ _ \| '_ ` _ \ / _ \ | | '_ \       
    \ V  V / | | (_| (_) | | | | | |  __/ | | | | |      
    _\_/\_/  |_|\___\___/|_|_| |_|\___| |_|_| |_|      
   / _ \  __ _  ___ _ __ / ___|__ _ ___(_)_ __   ___     
  | | | |/ _` |/ _ \ '__| |   / _` / __| | '_ \ / _ \    
  | |_| | (_| |  __/ |  | |__| (_| |__ \ | | | | (_) |   
   \___/ \__, |\___|_|   \____\__, |___/_|_| |_|\___/    
         |___/                                           ";

        string updateText = "💰 Version 1.2 Console Casino 💰";
        Console.SetWindowSize(80, 60);
        Console.Clear();
        CenterAndColorText(asciiArt, ConsoleColor.DarkGreen);
        CenterAndColorText(updateText, ConsoleColor.Yellow, verticalOffset: 2);
    }

    public static void ShowAuthMenu()
    {
        Console.Clear();
        CenterAndColorText("╔══════════════════════════════════════╗", ConsoleColor.White, verticalOffset: -1);
        CenterAndColorText("║        Оберіть дію:                  ║", ConsoleColor.White);
        CenterAndColorText("║                                      ║", ConsoleColor.White);
        CenterAndColorText("║ 1. Реєстрація                        ║", ConsoleColor.White);
        CenterAndColorText("║ 2. Вихід                             ║", ConsoleColor.White);
        CenterAndColorText("╚══════════════════════════════════════╝", ConsoleColor.White);
        CenterAndColorText("\nНатисніть ESC, щоб вийти.", ConsoleColor.White, verticalOffset: 1);
    }
    
    public static void ShowWelcomeMessage(string user, int money)
    {
        Console.Clear();
        CenterAndColorText($"🎉 Вітаємо, {user}!", ConsoleColor.Cyan);
        CenterAndColorText($"У вас на рахунку: {money}$", ConsoleColor.Cyan, verticalOffset: 1);
        CenterAndColorText("🎲 Оберіть гру, щоб розпочати веселощі!", ConsoleColor.Cyan, verticalOffset: 2);
    }

    public static void ShowGameSelectionMenu()
    {
        Console.Clear();
        CenterAndColorText("╔═════════════════════════════╗", ConsoleColor.DarkMagenta);
        CenterAndColorText("║      ДОСТУПНІ ІГРИ          ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("╠═════════════════════════════╣", ConsoleColor.DarkMagenta);
        CenterAndColorText("║ 0. ІНФО                     ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("║ 1. Казино 🎰                ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("║ 2. UA Machine 🇺🇦            ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("║ 3. Game Aparat 🍒           ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("║ 4. Blackjack ♠️             ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("║ 5. HigherLower ✈️           ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("║ 6. Game of 13               ║", ConsoleColor.DarkMagenta);
        CenterAndColorText("╚═════════════════════════════╝", ConsoleColor.DarkMagenta);
        Console.ResetColor();
    }

    public static void CenterText(string text)
    {
        CenterAndColorText(text, Console.ForegroundColor);
    }
    
    public static List<string> infoMenu = new List<string>
    {
         "Це гра з колесом, що обертається, з числами від 0 до 36.\n0 - виплата 3x.\nЧисла від 1 до 18 - червоні, і дають виплату 1.5x.\nЧисла від 19 до 36 також дадуть виплату 1.5x.",
         "Це гра з високими ставками. Якщо ви виживаєте, ваш баланс множиться на 1.5x. Оберіть один з восьми барабанів і сподівайтеся на краще. Якщо ви програєте, ви не зможете продовжити грати в нашому казино.",
         "Це стандартний ігровий автомат. Отримайте 3 однакові символи підряд, щоб помножити свій виграш на 2! Або отримайте 2 однакові символи, щоб виграти в 1.5 рази більше вашої ставки.",
         "Це гра, де вам потрібно набрати загальну суму 21, або якомога ближче до неї. Якщо ваш опонент має вищу суму, ви програєте. Якщо ви виграєте, ви отримаєте 1.5x вашої ставки.",
         "Це гра, де ви повинні вгадати, яким буде наступне число. Ви повинні вибрати 'вище' або 'нижче'. Якщо ви виграєте, ви отримаєте 1.5x вашої ставки.",
         "Це гра, де ви повинні викинути 13 двома кубиками. Викинувши 13, ви отримуєте 1 очко.\nВи повинні набрати 10 очок швидше, ніж ваш опонент."
    };
    
    public static void ShowInfoMenu()
    {
        Console.Clear();
        CenterAndColorText("Тут є інформація про ігри!", ConsoleColor.Yellow);
        CenterAndColorText("Що ви хочете дізнатися?", ConsoleColor.Yellow, verticalOffset: 1);
        CenterAndColorText("0.Назад до меню", ConsoleColor.White, verticalOffset: 2);
        CenterAndColorText("1.Казино", ConsoleColor.White, verticalOffset: 3);
        CenterAndColorText("2.UA Machine", ConsoleColor.White, verticalOffset: 4);
        CenterAndColorText("3.Game Aparat", ConsoleColor.White, verticalOffset: 5);
        CenterAndColorText("4.Blackjack", ConsoleColor.White, verticalOffset: 6);
        CenterAndColorText("5.HigherLower", ConsoleColor.White, verticalOffset: 7);
        CenterAndColorText("6.Game of 13", ConsoleColor.White, verticalOffset: 8);
    }

    public static string GetInfo(int index)
    {
        if(index >= 0 && index < infoMenu.Count)
        {
            return infoMenu[index];
        }
        return "Помилка";
    }
    
    public static void ShowInvalidInput()
    {
        ShowStyledMessage("❌ Будь ласка, введіть число.", ConsoleColor.DarkRed);
    }

    public static void ShowInvalidGameChoice()
    {
        ShowStyledMessage("🤔 Такої гри не існує! Спробуйте ще раз.", ConsoleColor.Gray);
    }

    public static void ShowOutOfMoneyMessage()
    {
        CenterAndColorText("\n💔 У вас закінчились гроші. Гра завершена.", ConsoleColor.Red);
        CenterAndColorText("😭 Ви банкрут.", ConsoleColor.Red);
    }

    public static void ShowContinuePrompt()
    {
        CenterAndColorText("\nПродовжити гру в нашому Казино? 🤔", ConsoleColor.Green);
        CenterAndColorText("1. ТАК ✅", ConsoleColor.White, verticalOffset: 1);
        CenterAndColorText("2. НІ ❌", ConsoleColor.White, verticalOffset: 2);
        Console.ResetColor();
    }

    public static void ShowGoodbyeMessage()
    {
        ShowStyledMessage("👋 Дякую за гру! До зустрічі!", ConsoleColor.DarkRed);
    }

    public static void ShowRouletteColorOptions()
    {
        CenterAndColorText("🌈 Оберіть колір!", ConsoleColor.DarkMagenta);
        CenterAndColorText("1. Ставка на червоне ❤️", ConsoleColor.White, verticalOffset: 1);
        CenterAndColorText("2. Ставка на чорне 🖤", ConsoleColor.White, verticalOffset: 2);
        CenterAndColorText("3. Ставка на зелене 💚", ConsoleColor.White, verticalOffset: 3);
        Console.ResetColor();
    }

    public static void ShowBetPrompt(int money)
    {
        CenterAndColorText($"\n💸 Скільки будете ставити? У вас: {money}$", ConsoleColor.DarkMagenta);
    }

    public static void ShowRouletteBet(string color, int bet)
    {
        CenterAndColorText($"\nВи поставили на {color} {bet}$", ConsoleColor.DarkMagenta);
    }

    public static void ShowUkrainianRoulettePrompt()
    {
        CenterAndColorText("🥁 Оберіть місце в барабані ( 1 - 8 )!", ConsoleColor.DarkYellow);
    }

    public static void ShowChosenNumber(int number)
    {
        CenterAndColorText($"👉 Ви обрали: {number}", ConsoleColor.Green);
    }

    public static void ShowSlotBetOptions()
    {
        CenterAndColorText("💲Скільки ви ставите?", ConsoleColor.DarkGreen);
        CenterAndColorText("1. 50$", ConsoleColor.White, verticalOffset: 1);
        CenterAndColorText("2. 100$", ConsoleColor.White, verticalOffset: 2);
        CenterAndColorText("3. 1500$", ConsoleColor.White, verticalOffset: 3);
        Console.ResetColor();
    }

    public static void ShowSlotAllMatchWin(int newBalance)
    {
        ShowStyledMessage($"\n🎉 ВІТАЄМО! Всі три фрукти однакові! Ви отримуєте бонус!\n💰 Ваш новий баланс: {newBalance}$", ConsoleColor.Green);
    }

    public static void ShowSlotTwoMatchWin(int newBalance)
    {
        ShowStyledMessage($"\n🍒🍇🍎🍊 Виграшна комбінація! У вас два або більше однакових фруктів!\n💰 Ваш новий баланс: {newBalance}$", ConsoleColor.Cyan);
    }
    
    public static void ShowSpinningFruits(string[] fruits)
    {
        string slotLine = string.Join(" | ", fruits);
        CenterAndColorText($"| {slotLine} |", ConsoleColor.Yellow);
    }
    
    public static void ShowSlotResult(string[] fruits)
    {
        CenterAndColorText($"--- РЕЗУЛЬТАТ ---", ConsoleColor.Cyan);
        string slotLine = string.Join(" | ", fruits);
        CenterAndColorText($"| {slotLine} |", ConsoleColor.Cyan);
        CenterAndColorText($"-----------------", ConsoleColor.Cyan);
    }

    public static void ShowLossMessage(int newBalance)
    {
        ShowStyledMessage($"\n😞 Вибачте, ви програли. Спробуйте ще раз!\n💰 Ваш новий баланс: {newBalance}$", ConsoleColor.Red);
    }

    public static void ShowInsufficientFunds()
    {
        ShowStyledMessage("⛔ Недостатньо коштів для цієї ставки!", ConsoleColor.Red);
    }

    public static void ShowInvalidBet()
    {
        ShowStyledMessage("⛔ Невірно обрана ставка. Будь ласка, введіть 1, 2 або 3..", ConsoleColor.Red);
    }

    public static void ShowInvalidChoice()
    {
        ShowStyledMessage("⛔ Неправильний вибір. Будь ласка, введіть число..", ConsoleColor.Red);
    }

    public static void ShowSlotBet(int bet)
    {
        CenterAndColorText($"\nВи зробили ставку: {bet}$.", ConsoleColor.Yellow);
    }

    public static void ShowBJMenu()
    {
        CenterAndColorText("♠️ Ставте гроші та дивіться на свої карти!", ConsoleColor.Black);
    }

    public static void ShowBJCard(int[] bJcard)
    {
        CenterAndColorText("🃏 У вас зараз такі карти:", ConsoleColor.DarkRed);
        string cardString = string.Join(" ", bJcard.Select(c => $"[{c}]"));
        CenterAndColorText(cardString, ConsoleColor.DarkRed);
    }

    public static void AskToChange()
    {
        CenterAndColorText("🔄 Хочете змінити карти?", ConsoleColor.Gray);
        CenterAndColorText("1. Так ✅", ConsoleColor.White, verticalOffset: 1);
        CenterAndColorText("2. Ні ❌", ConsoleColor.White, verticalOffset: 2);
        Console.ResetColor();
    }

    public static void CangeCard()
    {
        CenterAndColorText("🎴 Яку карту ви хочете змінити?", ConsoleColor.Gray);
        CenterAndColorText("1. Першу", ConsoleColor.White, verticalOffset: 1);
        CenterAndColorText("2. Другу", ConsoleColor.White, verticalOffset: 2);
        CenterAndColorText("3. Третю", ConsoleColor.White, verticalOffset: 3);
        Console.ResetColor();
    }

    public static void ShowDeathMessage(int money)
    {
        ShowStyledMessage($"☠️ Ви загинули! Тепер у вас: {money}$", ConsoleColor.Red);
    }

    public static void ShowSurvivalMessage(int money)
    {
        ShowStyledMessage($"🍀 Ви ВИЖИЛИ! Тепер у вас: {money}$", ConsoleColor.Yellow);
    }

    public static void ShowContinueRulet()
    {
        CenterAndColorText("\nПродовжити гру в UA Machine?", ConsoleColor.Green);
        CenterAndColorText("1. ТАК ✅", ConsoleColor.White, verticalOffset: 1);
        CenterAndColorText("2. НІ ❌", ConsoleColor.White, verticalOffset: 2);
        Console.ResetColor();
    }

    public static void ShowWinMessage(int money)
    {
        ShowStyledMessage($"💰 Ви виграли! Тепер у вас: {money}$", ConsoleColor.Yellow);
    }

    // Новий метод для анімації вищого/нижчого
    public static void AnimateHigherLower(int currentNumber)
    {
        Console.Clear();
        string frame = $"--- {currentNumber} ---";
        CenterAndColorText(frame, ConsoleColor.White);
        Thread.Sleep(500);
        
        string[] animationFrames = { "↑", "↓" };
        int originalTop = Console.CursorTop;
        int originalLeft = Console.CursorLeft;

        for (int i = 0; i < 10; i++)
        {
            Console.SetCursorPosition(originalLeft, originalTop);
            CenterAndColorText($"--- {animationFrames[i % 2]} ---", ConsoleColor.Gray);
            Thread.Sleep(100);
        }
        CenterAndColorText(frame, ConsoleColor.White);
    }

    // Новий метод для анімації кидка кубиків
    public static void AnimateDiceRoll()
    {
        string[] diceFaces = { "⚀", "⚁", "⚂", "⚃", "⚄", "⚅" };
        Random rand = new Random();
        Console.CursorVisible = false;
        
        for (int i = 0; i < 10; i++)
        {
            Console.Clear();
            CenterAndColorText("Кидаємо кубики...", ConsoleColor.Yellow);
            CenterAndColorText($"{diceFaces[rand.Next(6)]}  {diceFaces[rand.Next(6)]}", ConsoleColor.White, verticalOffset: 1);
            Thread.Sleep(150);
        }
        Console.CursorVisible = true;
    }

    public static void ShowCurrentPlayerStats(string user, int money)
    {
        string border = new string('─', user.Length + money.ToString().Length + 19);
        CenterAndColorText($"┌{border}┐", ConsoleColor.Gray);
        CenterAndColorText($"│ Ваш поточний баланс: {money}$ │", ConsoleColor.Yellow);
        CenterAndColorText($"└{border}┘", ConsoleColor.Gray);
    }

    public static void ShowHigherLowerPrompt(int currentNumber)
    {
        ShowGameTitle("Higher/Lower", ConsoleColor.Magenta);
        CenterAndColorText($"Поточне число: {currentNumber}", ConsoleColor.Cyan, verticalOffset: 1);
        CenterAndColorText("Наступне число буде вищим чи нижчим?", ConsoleColor.White, verticalOffset: 2);
        CenterAndColorText("1. Вище", ConsoleColor.Green, verticalOffset: 3);
        CenterAndColorText("2. Нижче", ConsoleColor.Red, verticalOffset: 4);
    }
}
