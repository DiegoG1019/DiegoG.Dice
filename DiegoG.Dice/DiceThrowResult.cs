namespace DiegoG.Dice;

public readonly struct DiceThrowResult(int dice, int result)
{
    public int Dice { get; } = dice;
    public int Result { get; } = result;
}