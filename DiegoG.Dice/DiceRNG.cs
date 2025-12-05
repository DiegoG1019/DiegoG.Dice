namespace DiegoG.Dice;

public abstract class DiceRNG
{
    public static DiceRNG Default
    {
        get;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            field = value;
        }
    } = RandomNumberGeneratorDiceRNG.DefaultGenerator;

    public abstract int Roll(int dice);
    
    public virtual int RollTotal(int count, int dice)
    {
        int total = 0;
        for (int i = 0; i < count; i++)
            total += Roll(dice);
        return total;
    }
    
    public virtual List<DiceThrowResult> Roll(int count, int dice, out int total, List<DiceThrowResult>? list = null)
    {
        list ??= [];
        total = 0;
        for (int i = 0; i < count; i++)
        {
            var r = Roll(dice);
            total += r;
            list.Add(new DiceThrowResult(dice, r));
        }

        return list;
    }
}