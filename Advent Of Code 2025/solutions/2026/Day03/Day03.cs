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
    public static (long, long) Day03(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day03(input), Part2Day03(input));
    }

    public static long Part1Day03(ReadOnlySpan<char> input)
    {
        uint count = 0;
        var map = new Day03Map(input);
        for (byte i = 0; i < map.LineLength; i++)
        {
            for (byte j = 0; j < map.LineLength; j++)
            {
                if (map.GetCharacter(i, j))
                {
                    for (byte k = 1; k < map.LineLength - (i > j ? i : j); k++)
                    {
                        if(map.GetCharacter(i, j + k) &&
                            map.GetCharacter(i + k, j) &&
                            map.GetCharacter(i + k, j + k))
                            count++;
                    }
                }
            }
        }

        return count;
    }

    public static long Part2Day03(ReadOnlySpan<char> input)
    {
        uint count = 0;
        var map = new Day03Map(input);
        for (byte i = 0; i < map.LineLength; i++)
        {
            for (byte j = 0; j < map.LineLength; j++)
            {
                if (map.GetCharacter(i, j))
                {
                    for (byte k = 1; k < map.LineLength; k++)
                    {
                        for(byte r = 0; r < k; r++)
                        {
                            if(map.GetCharacter(i - r, j + (k - r)) &&
                                map.GetCharacter(i - (k - r), j - r) &&
                                map.GetCharacter(i - r - (k - r), j + (k - r) - r))
                                count++;
                        }
                    }
                }
            }
        }

        return count;
    }

    private ref struct Day03Map
    {
        private ReadOnlySpan<char> Input;
        public byte LineLength;

        public Day03Map(ReadOnlySpan<char> input)
        {
            Input = input;
            LineLength = (byte)input.IndexOf('\n');
        }

        public readonly bool GetCharacter(int row, int column)
        {
            var index = column + row * (LineLength + 1);
            return index >= 0 && index < Input.Length && row < LineLength && column < LineLength && row >= 0 && column >= 0 && Input[index] == '#';
        }
    }
}