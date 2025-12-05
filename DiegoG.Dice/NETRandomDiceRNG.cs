namespace DiegoG.Dice;

public class NETRandomDiceRNG(Random random) : DiceRNG
{
    public static NETRandomDiceRNG Shared { get; } = new NETRandomDiceRNG(Random.Shared);

    public override int Roll(int dice)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dice, 1);
        
        for (int i = 0; i < random.Next(1, 18); i++)
            random.Next();

        int max = 17 * dice;
        int div = dice * 10;
        return int.Clamp((max - (random.Next(1, max)) / div), 1, dice);
    }
}