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
        private fixed ushort Values[3];
        private fixed byte Counts[3];

        public void Commit(ushort value, byte count)
        {
            for (int i = 0; i < 3; i++)
            {
                if (Values[i] == 0)
                {
                    Values[i] = value;
                    Counts[i] = count;
                    break;
                }
                else if (Values[i] == value)
                {
                    Counts[i] = count;
                    break;
                }
                else if (count > Counts[i])
                {
                    ushort oldValue = Values[i];
                    byte oldCount = Counts[i];

                    Values[i] = value;
                    Counts[i] = count;

                    if (++i < 3)
                    {
                        value = oldValue;
                        count = oldCount;

                        oldValue = Values[i];
                        oldCount = Counts[i];

                        Values[i] = value;
                        Counts[i] = count;

                        if (++i < 3)
                        {
                            Values[i] = oldValue;
                            Counts[i] = oldCount;
                        }
                    }

                    break;
                }
            }
        }

        public uint Calculate()
        {
            return (uint)Values[0] * Values[1] * Values[2];
        }
    }
}