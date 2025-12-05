using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace DiegoG.Dice;

public readonly partial struct DiceThrow(int diceCount, int dice, int modifier = 0, DiceRNG? rng = null)
    : IParsable<DiceThrow>, ISpanParsable<DiceThrow>
{
    public int Count { get; } = diceCount;
    public int Dice { get; } = dice;
    public int Modifier { get; } = modifier;
    public DiceRNG RNG { get; } = rng ?? DiceRNG.Default;

    public override string ToString()
        => Modifier == 0 ? $"{Count}d{Dice}" : Modifier > 0 ? $"{Count}d{Dice}+{Modifier}" : $"{Count}d{Dice}{Modifier}";
    
    public int RollTotal() 
        => RNG.RollTotal(Count, Dice) + Modifier;

    public List<DiceThrowResult> Roll(out int modifier, out int total, List<DiceThrowResult>? list = null)
    {
        modifier = Modifier;
        return RNG.Roll(Count, Dice, out total, list);
    }

    public static DiceThrow Parse(string s, IFormatProvider? provider)
        => Parse(s.AsSpan(), null);

    public static bool TryParse([NotNullWhen(true)] string? s, IFormatProvider? provider, out DiceThrow result)
        => TryParse(s.AsSpan(), provider, out result);

    public static DiceThrow Parse(ReadOnlySpan<char> s, IFormatProvider? provider) 
        => TryParse(s, DiceRNG.Default, out var result) ? result : throw new FormatException("The dice expression was in an invalid format");

    public static bool TryParse(ReadOnlySpan<char> s, IFormatProvider? provider, out DiceThrow result)
        => TryParse(s, DiceRNG.Default, out result);
    
    public static bool TryParse(ReadOnlySpan<char> s, DiceRNG? rng, out DiceThrow result)
    {
        int parts = 0;
        int c = 0;
        int n = 0;
        int m = 0;
        
        foreach (var part in DiceExpressionRegex.EnumerateMatches(s))
        {
            if (parts++ >= 3)
            {
                result = default;
                return false;
            }

            if (parts is 2 && part.Length == 1)
                break;
                
            if (int.TryParse(s.Slice(part.Index, part.Length), out var num))
            {
                switch (parts)
                {
                    case 0:
                        c = num;
                        break;
                    case 1:
                        n = num;
                        break;
                    case 2:
                        m = num;
                        break;
                }
            }
            else
            {
                result = default;
                return false;
            }
        }

        result = new DiceThrow(c, n, m, rng ?? DiceRNG.Default);
        return true;
    }
    
    [GeneratedRegex(@"^(\d+)+d(\d+)([+-]\d*)?$")]
    public static partial Regex DiceExpressionRegex { get; }
}