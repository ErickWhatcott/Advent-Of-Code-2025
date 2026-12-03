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
        const byte xTarget = 31, yTarget = 39;

        ushort favoriteNumber = ushort.Parse(input);
        var map = new Day13Map(favoriteNumber);

        while(map.TryDequeue(out var value))
        {
            value.steps++;

            if(map.TryMove(value.x - 1, value.y, value.steps))
                if(value.x - 1 == xTarget && value.y == yTarget)
                    return value.steps;

            if(map.TryMove(value.x + 1, value.y, value.steps))
                if(value.x + 1 == xTarget && value.y == yTarget)
                    return value.steps;

            if(map.TryMove(value.x, value.y - 1, value.steps))
                if(value.x == xTarget && value.y - 1 == yTarget)
                    return value.steps;

            if(map.TryMove(value.x, value.y + 1, value.steps))
                if(value.x == xTarget && value.y + 1 == yTarget)
                    return value.steps;
        }

        return 0;
    }

    public static unsafe long Part2Day13(ReadOnlySpan<char> input)
    {
        ushort favoriteNumber = ushort.Parse(input);
        var map = new Day13Map(favoriteNumber);

        while(map.TryDequeue(out var value))
        {
            if(value.steps++ == 50)
                continue;

            map.TryMove(value.x - 1, value.y, value.steps);
            map.TryMove(value.x + 1, value.y, value.steps);
            map.TryMove(value.x, value.y - 1, value.steps);
            map.TryMove(value.x, value.y + 1, value.steps);
        }

        return map.ExploredCount;
    }

    private ref struct Day13Map
    {
        private readonly ushort FavoriteNumber;

        private readonly Queue<(int x, int y, uint steps)> Queue;
        private readonly HashSet<(int x, int y)> MinSteps;

        public readonly uint ExploredCount => (uint)MinSteps.Count;

        public Day13Map(ushort favoriteNumber)
        {
            FavoriteNumber = favoriteNumber;
            Queue = [];
            MinSteps = [];

            Queue.Enqueue((1, 1, 0));
            MinSteps.Add((1, 1));
        }

        public readonly bool TryDequeue([MaybeNullWhen(false)] out (int x, int y, uint steps) result)
        {
            return Queue.TryDequeue(out result);
        }

        public readonly bool TryMove(int x, int y, uint steps)
        {
            if(x >= 0 && y >= 0 && !IsWall((uint)x, (uint)y) && MinSteps.Add((x, y)))
            {
                Queue.Enqueue((x, y, steps));
                return true;
            }

            return false;
        }

        private readonly bool IsWall(uint x, uint y)
        {
            return (BitOperations.PopCount(x * x + 3 * x + 2 * x * y + y + y * y + FavoriteNumber) & 1) == 1;
        }
    }
}