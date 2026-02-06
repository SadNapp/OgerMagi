namespace Client.UI;

/// <summary>
/// Represents an enemy in the casino game with dice-rolling logic.
/// </summary>
public class Enemy
{
    private readonly Random _random = new Random();
    public int EPoints { get; private set; } = 0;
    public int CurrentSum { get; private set; } = 0;

    public int MakeMove()
    {
        int cube1 = _random.Next(1, 7);
        int cube2 = _random.Next(1, 7);

        Console.WriteLine($"Enemy rolled: {cube1} and {cube2}");

        // Enemy logic: manipulate dice if they're low to try to get a higher sum
        if (cube1 < 4)
        {
            Console.WriteLine("Enemy manipulates first die (multiplies by 2)");
            cube1 *= 2;
        }
        else if (cube2 < 4)
        {
            Console.WriteLine("Enemy manipulates second die (multiplies by 2)");
            cube2 *= 2;
        }
        else
        {
            Console.WriteLine("Enemy doesn't manipulate the dice");
        }

        CurrentSum += cube1 + cube2;
        Console.WriteLine($"Enemy's dice sum: {CurrentSum}");

        int pointGain = CurrentSum / 13;
        if (pointGain > 0)
        {
            CurrentSum -= 13;
            EPoints++;
            Console.WriteLine("Enemy scored 1 point.");
        }
        else
        {
            Console.WriteLine("Enemy scored 0 points.");
        }

        return 0;
    }
}