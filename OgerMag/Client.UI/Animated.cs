namespace Client.UI;

public static class Animated
{
    private static void DrawDice(int number, int verticalOffset = 0)
    {
        string[] diceFaces = new string[7];
        diceFaces[1] =
            "┌───────┐\n" +
            "│       │\n" +
            "│   ●   │\n" +
            "│       │\n" +
            "└───────┘";
        diceFaces[2] =
            "┌───────┐\n" +
            "│ ●     │\n" +
            "│       │\n" +
            "│     ● │\n" +
            "└───────┘";
        diceFaces[3] =
            "┌───────┐\n" +
            "│ ●     │\n" +
            "│   ●   │\n" +
            "│     ● │\n" +
            "└───────┘";
        diceFaces[4] =
            "┌───────┐\n" +
            "│ ●   ● │\n" +
            "│       │\n" +
            "│ ●   ● │\n" +
            "└───────┘";
        diceFaces[5] =
            "┌───────┐\n" +
            "│ ●   ● │\n" +
            "│   ●   │\n" +
            "│ ●   ● │\n" +
            "└───────┘";
        diceFaces[6] =
            "┌───────┐\n" +
            "│ ● ● ● │\n" +
            "│       │\n" +
            "│ ● ● ● │\n" +
            "└───────┘";

        var colors = new List<ConsoleColor>
        {
            ConsoleColor.Green, ConsoleColor.Red, ConsoleColor.Blue, ConsoleColor.Magenta, ConsoleColor.Yellow
        };
        var random = new Random();
        ConsoleColor chosenColor = colors[random.Next(colors.Count)];
        Console.ForegroundColor = chosenColor;

        string[] lines = diceFaces[number].Split('\n');
        int startX = (Console.WindowWidth - lines[0].Length) / 2;
        int startY = (Console.WindowHeight - lines.Length) / 2 + verticalOffset;

        for (int i = 0; i < lines.Length; i++)
        {
            Console.SetCursorPosition(startX, startY + i);
            Console.Write(lines[i]);
        }
        Console.ResetColor();
        Console.SetCursorPosition(startX, startY + lines.Length);
        Console.ForegroundColor = chosenColor;
        Console.Write("ROLLING!!!");
        Console.ResetColor();
    }
    
    public static void ShowDiceRollAnimation(int result)
    {
        var random = new Random();
        int rolls = 15;
        Console.CursorVisible = false;

        for (int i = 0; i < rolls; i++)
        {
            int die1 = random.Next(1, 7);
            Console.Clear();
            int offset = (int)(Math.Abs(Math.Sin(i * 0.5)) * 5);
            DrawDice(die1, -offset);
            Thread.Sleep(50);
        }

        Console.Clear();
        DrawDice(result);
        Thread.Sleep(1500);
        Console.Clear();
        Console.CursorVisible = true;
    }

    public static void CenterText(string text)
    {
        RenderUI.CenterText(text);
    }

    public static void AnimatedWaiting()
    {
        RenderUI.ShowLoadingAnimation();
    }
}
