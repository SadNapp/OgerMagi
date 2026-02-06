namespace OgerMag.Models;

public class Hero
{
    public required string Name { get; set; }
    public int Money { get; set; }
    public required string Description { get; set; }
    public int MaxMoney { get; set; }
    public int Life { get; set; }
    public double StealChance { get; set; }
}

public class HeroData
{
    public List<Hero> GetHeroes()
    {
        return new List<Hero>
        {
            new Hero
            {
                Name = "BigBoss",
                Money = 1000,
                Description = "A common rascal who wanted to come and get even more money than he already had. His pockets are so full that he can't take much with him, but despite this he bets big.",
                MaxMoney = 3000,
                Life = 1,
                StealChance = 0
            },
            new Hero
            {
                Name = "Churchman",
                Money = 200,
                Description = "This man was chosen by God himself! In his opinion, although casinos are a sin, if the money goes to the church, it is a gift from God. Thanks to the fact that this man was chosen by God, he has a second life. But when the game is over, you have to give it to the church too.",
                MaxMoney = 5000,
                Life = 2,
                StealChance = 0
            },
            new Hero
            {
                Name = "Pettythief",
                Money = 200,
                Description = "This man is not as simple as he looks. He came here not to play honestly as he is a petty thief and very clever with his fingers. Thanks to this he can steal small money from the party or from his opponent if he wins. He does not like crowded places very much so he can come to the casino only once.",
                MaxMoney = 5000,
                Life = 1,
                StealChance = 0.20
            }
        };
    }
}
