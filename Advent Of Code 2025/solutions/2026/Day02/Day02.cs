using System.Collections;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AdventOfCode;

public static partial class Solution2026
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day02(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day02(input), Part2Day02(input));
    }

    public static long Part1Day02(ReadOnlySpan<char> input)
    {
        long distance = 0;
        byte current = 0;
        for(int i = 0; i < input.Length; i++)
        {
            var index = GetIndexDay02(input[i]);
            if(index == current)
                distance += 6;
            else if(index > current)
                distance += index - current;
            else
                distance += 6 - (current - index);

            current = index;
        }
        return distance;
    }

    public static long Part2Day02(ReadOnlySpan<char> input)
    {
        Span<short> counts = stackalloc short[6];
        for(int i = 0; i < input.Length; i++)
            counts[GetIndexDay02(input[i])]++;

        long distance = 0;
        byte current = 0;
        for(int i = 0; i < input.Length; i++)
        {
            byte index = 0;
            var enu = new Day02InverseEnumerator(current);
            while(enu.MoveNext())
            {
                if(counts[enu.Current] > 0)
                {
                    index = enu.Current;
                    counts[enu.Current]--;
                    break;
                }
            }

            if(index == current)
                distance += 6;
            else if(index > current)
                distance += index - current;
            else
                distance += 6 - (current - index);

            current = index;
        }
        return distance;
    }

    private static byte GetIndexDay02(char c)
    {
        return c switch
        {
            'r' => 0,
            'o' => 1,
            'y' => 2,
            'g' => 3,
            'b' => 4,
            'v' => 5,
            _ => throw new Exception()
        };
    }

    private ref struct Day02InverseEnumerator(byte current) : IEnumerator<byte>
    {
        public byte Count { get; private set; } = 0;
        public byte Current { get; private set; } = (byte)(current + 1);
        readonly object IEnumerator.Current => Current;

        public void Dispose()
        {
        }

        public bool MoveNext()
        {
            Current--;
            if(Current == byte.MaxValue)
                Current = 5;

            return Count++ < 6;
        }

        public void Reset()
        {
        }
    }
}