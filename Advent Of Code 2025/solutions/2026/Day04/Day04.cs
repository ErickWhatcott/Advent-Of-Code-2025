namespace AdventOfCode;

public static partial class Solution2026
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day04(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day04(input), Part2Day04(input));
    }

    public static long Part1Day04(ReadOnlySpan<char> input)
    {
        uint count = 0;
        var printer = new Day04BarcodePrinter();
        Span<byte> buf = stackalloc byte[8];

        var split = input.Split('\n');
        while(split.MoveNext())
        {
            var line = input[split.Current];
            count += printer.PrintBarcode(line, buf);
        }

        return count;
    }

    public static long Part2Day04(ReadOnlySpan<char> input)
    {

        int offset = 0;
        Span<char> withoutNewlines = new char[input.Length];

        var split = input.Split('\n');
        while(split.MoveNext())
        {
            var line = input[split.Current];
            line.CopyTo(withoutNewlines[offset..]);
            offset += line.Length;
        }

        Span<byte> buf = stackalloc byte[offset];
        var printer = new Day04BarcodePrinter();
        return printer.PrintBarcode(withoutNewlines[..offset], buf);
    }


    private ref struct Day04BarcodePrinter
    {
        private const string Colors = "roygbv";
        public readonly uint PrintBarcode(ReadOnlySpan<char> line, Span<byte> buf)
        {
            for(uint i = 1; i <= line.Length; i++)
                if(TryWithLength(i, line, buf))
                    return i;

            throw new Exception();
        }

        private readonly bool TryWithLength(uint length, ReadOnlySpan<char> line, Span<byte> buf)
        {
            for(uint index = 0; index < length; index++)
                if(!TryMatchIndex(length, index, line, buf))
                    return false;

            return true;
        }

        private readonly bool TryMatchIndex(uint length, uint index, ReadOnlySpan<char> line, Span<byte> buf)
        {
            for(byte i = 0; i < 6; i++)
            {
                buf[(int)index] = (byte)Colors[i];
                if(IndexCanWork(length, index, line, buf))
                    return true;
            }

            return false;
        }

        private readonly bool IndexCanWork(uint length, uint index, ReadOnlySpan<char> line, Span<byte> buf)
        {
            for(uint i = index; i < line.Length; i+=length)
                if(line[(int)i] != '?' && line[(int)i] != buf[(int)index])
                    return false;

            return true;
        }
    }
}