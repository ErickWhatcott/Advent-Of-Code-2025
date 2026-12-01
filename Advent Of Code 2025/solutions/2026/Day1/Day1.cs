using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AdventOfCode;

public static partial class Solution2026
{
    [TimePart]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day1(string? input = null)
    {
        ReadOnlySpan<char> inputSpan = input ??= ReadFullInput();

        var maxQueue = new Day11FixedTripleMaxPriorityQueue();
        var minQueue = new Day11FixedTripleMinPriorityQueue();
        Span<byte> counts = stackalloc byte[1024];
        var lines = inputSpan.Split('\n');
        while (lines.MoveNext())
        {
            var number = ushort.Parse(inputSpan[lines.Current]);
            maxQueue.Commit(number, ++counts[number]);
        }

        for(ushort i = 0; i < 1024; i++)
            if(counts[i] > 0)
                minQueue.Commit(i, counts[i]);

        return (maxQueue.Calculate(), minQueue.Calculate());
    }

    [TimePart]
    public static long Part1Day1(ReadOnlySpan<char> input)
    {
        var queue = new Day11FixedTripleMaxPriorityQueue();
        Span<byte> counts = stackalloc byte[1024];
        var lines = input.Split('\n');
        while (lines.MoveNext())
        {
            var number = ushort.Parse(input[lines.Current]);
            queue.Commit(number, ++counts[number]);
        }
        return queue.Calculate();
    }

    [TimePart]
    public static long Part2Day1(ReadOnlySpan<char> input)
    {
        Span<byte> counts = stackalloc byte[1024];
        var lines = input.Split('\n');
        while (lines.MoveNext())
        {
            var number = ushort.Parse(input[lines.Current]);
            counts[number]++;
        }

        Day11FixedTripleMinPriorityQueue queue = new();
        for(ushort i = 0; i < 1024; i++)
            if(counts[i] > 0)
                queue.Commit(i, counts[i]);

        return queue.Calculate();
    }

    private unsafe ref struct Day11FixedTripleMaxPriorityQueue
    {
        // ushort value, ushort count
        private fixed ushort Values[8];

        public void Commit(ushort value, byte count)
        {
            fixed(ushort* values = Values)
            {
                if(values[0] == 0)
                {
                    values[0] = value;
                    values[1] = count;
                }
                else if(values[0] == value)
                {
                    values[1] = count;
                }
                else if(count > values[1])
                {
                    *(ulong*)(values + 2) = *(ulong*)values;
                    values[0] = value;
                    values[1] = count;
                }
                else if(values[2] == 0)
                {
                    values[2] = value;
                    values[3] = count;
                }
                else if(values[2] == value)
                {
                    values[3] = count;
                }
                else if(count > values[3])
                {
                    *(((uint*)values) + 2) = *(((uint*)values) + 1);
                    values[2] = value;
                    values[3] = count;
                }
                else if(values[4] == value)
                {
                    values[5] = count;
                }
                else if (values[4] == 0 || count > values[5])
                {
                    values[4] = value;
                    values[5] = count;
                }
            }
        }

        public uint Calculate()
        {
            return (uint)Values[0] * Values[2] * Values[4];
        }
    }

    private unsafe ref struct Day11FixedTripleMinPriorityQueue
    {
        // ushort value, ushort count
        private fixed ushort Values[8];

        public void Commit(ushort value, byte count)
        {
            fixed(ushort* values = Values)
            {
                if(values[0] == 0)
                {
                    values[0] = value;
                    values[1] = count;
                }
                else if(count < values[1])
                {
                    *(ulong*)(values + 2) = *(ulong*)values;
                    values[0] = value;
                    values[1] = count;
                }
                else if(values[2] == 0)
                {
                    values[2] = value;
                    values[3] = count;
                }
                else if(count < values[3])
                {
                    *(((uint*)values) + 2) = *(((uint*)values) + 1);
                    values[2] = value;
                    values[3] = count;
                }
                else if (values[4] == 0 || count < values[5])
                {
                    values[4] = value;
                    values[5] = count;
                }
            }
        }

        public uint Calculate()
        {
            return (uint)Values[0] * Values[2] * Values[4];
        }
    }
}