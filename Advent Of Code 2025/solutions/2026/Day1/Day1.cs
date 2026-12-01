using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AdventOfCode;

public static partial class Solution2026
{
    [TimePart]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day1(string? input = null)
    {
        Day1InputEnumerator inputSpan = new(input ??= ReadFullInput());

        var maxQueue = new Day1FixedTripleMaxPriorityQueue();
        var minQueue = new Day1FixedTripleMinPriorityQueue();

        Span<byte> counts = stackalloc byte[1024];
        while (inputSpan.MoveNext())
        {
            var number = inputSpan.Current;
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
        Day1InputEnumerator inputSpan = new(input);

        var queue = new Day1FixedTripleMaxPriorityQueue();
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
        Day1InputEnumerator inputSpan = new(input);

        Span<byte> counts = stackalloc byte[1024];
        var lines = input.Split('\n');
        while (lines.MoveNext())
        {
            var number = ushort.Parse(input[lines.Current]);
            counts[number]++;
        }

        Day1FixedTripleMinPriorityQueue queue = new();
        for(ushort i = 0; i < 1024; i++)
            if(counts[i] > 0)
                queue.Commit(i, counts[i]);

        return queue.Calculate();
    }

    private ref struct Day1InputEnumerator(ReadOnlySpan<char> input) : IEnumerator<ushort>
    {
        private ReadOnlySpan<char> Input = input;
        private ushort Length = (ushort)(input.Length / 4);
        private ushort Iterations = 0;

        public ushort Current { get; private set; }
        object IEnumerator.Current => Current;

        public void Dispose()
        {
            
        }

        public unsafe bool MoveNext()
        {
            if(Iterations++ >= Length)
                return false;

            fixed(char* ptr = Input)
            {
                long* InputPtr = (long*)ptr;
                Current = ushort.Parse(new Span<char>((char*)(InputPtr + Iterations), 3));
                return true;
            }
        }

        public void Reset()
        {
            throw new InvalidOperationException();
        }
    }

    private unsafe ref struct Day1FixedTripleMaxPriorityQueue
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

    private unsafe ref struct Day1FixedTripleMinPriorityQueue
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