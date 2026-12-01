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
        input ??= ReadFullInput();

        return (Part1Day1(input), Part2Day1(input));
    }

    [TimePart]
    public static long Part1Day1(ReadOnlySpan<char> input)
    {
        var prio = new Day11FixedTripleMaxPriorityQueue();
        Dictionary<ushort, byte> counts = [];
        var lines = input.Split('\n');
        while (lines.MoveNext())
        {
            var number = ushort.Parse(input[lines.Current]);

            byte count = counts.GetValueOrDefault(number);
            count++;

            counts[number] = count;
            prio.Commit(number, count);
        }
        return prio.Calculate();
    }

    [TimePart]
    public static long Part2Day1(ReadOnlySpan<char> input)
    {
        Dictionary<ushort, byte> counts = [];
        var lines = input.Split('\n');
        while (lines.MoveNext())
        {
            var number = ushort.Parse(input[lines.Current]);

            byte count = counts.GetValueOrDefault(number);
            count++;

            counts[number] = count;
        }

        return counts.OrderBy(a => a.Value)
            .Take(3)
            .Select(a => (uint)a.Key)
            .Aggregate((a, b) => (uint)a * b);
    }

    private unsafe ref struct Day11FixedTripleMaxPriorityQueue
    {
        // ushort value, ushort count
        private fixed ushort Values[6];

        public void Commit(ushort value, byte count)
        {
            fixed(ushort* values = Values)
            {
                uint* intPtr = (uint*)values;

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
                    intPtr[2] = intPtr[1];
                    intPtr[1] = intPtr[0];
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
                    intPtr[2] = intPtr[1];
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
}