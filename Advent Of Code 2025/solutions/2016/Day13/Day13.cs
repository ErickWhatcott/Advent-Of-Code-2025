using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AdventOfCode;

public static partial class Solution2016
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day13(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day13(input), Part2Day13(input));
    }

    public static unsafe long Part1Day13(ReadOnlySpan<char> input)
    {
        ushort favoriteNumber = ushort.Parse(input);
        for (uint i = 0; i < 10; i++)
        {
            for (uint j = 0; j < 10; j++)
                Console.Write(IsWallDay13(i, j, favoriteNumber));

            Console.WriteLine();
        }
        return 0;
    }

    public static unsafe long Part2Day13(ReadOnlySpan<char> input)
    {
        return 0;
    }

    private static bool IsWallDay13(uint x, uint y, ushort input)
    {
        return (BitOperations.PopCount(x * x + 3 * x + 2 * x * y + y + y * y + input) & 1) == 1;
    }
}