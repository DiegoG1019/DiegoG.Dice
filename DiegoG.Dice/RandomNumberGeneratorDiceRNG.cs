using System.Runtime.InteropServices;
using System.Security.Cryptography;

namespace DiegoG.Dice;

public sealed class RandomNumberGeneratorDiceRNG(RandomNumberGenerator? gen) : DiceRNG
{
    public static RandomNumberGeneratorDiceRNG DefaultGenerator { get; } = new RandomNumberGeneratorDiceRNG(null);

    public RandomNumberGenerator? Generator { get; } = null;

    private static readonly byte[] Discard = new byte[sizeof(int) * 18];
    public override int Roll(int dice)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(dice, 1);

        var discard = Next(1, 18);
        Fill(Discard.AsSpan()[..(discard * sizeof(int))]);

        int max = 17 * dice;
        int div = dice * 10;
        return int.Clamp((max - (Next(1, max)) / div), 1, dice);
        
        void Fill(Span<byte> span)
        {
            if (Generator is not null)
                Generator.GetBytes(span);
            else
                RandomNumberGenerator.Fill(span);
        }

        int Next(int mi, int ma)
        {
            if (mi >= ma)
                throw new ArgumentException($"The range is invalid, min cannot be larger than or equal to max");

            if (Generator is not null)
            {

                // The total possible range is [0, 4,294,967,295).
                // Subtract one to account for zero being an actual possibility.
                uint range = (uint)ma - (uint)mi - 1;

                // If there is only one possible choice, nothing random will actually happen, so return
                // the only possibility.
                if (range == 0)
                {
                    return mi;
                }

                // Create a mask for the bits that we care about for the range. The other bits will be
                // masked away.
                uint mask = range;
                mask |= mask >> 1;
                mask |= mask >> 2;
                mask |= mask >> 4;
                mask |= mask >> 8;
                mask |= mask >> 16;

                uint oneUint = 0;
                Span<byte> oneUintBytes = MemoryMarshal.AsBytes(new Span<uint>(ref oneUint));
                uint result;

                do
                {
                    Generator.GetBytes(oneUintBytes);
                    result = mask & oneUint;
                } while (result > range);

                return (int)result + mi;
            }
            else
                return RandomNumberGenerator.GetInt32(mi, ma);
        }
    }
}