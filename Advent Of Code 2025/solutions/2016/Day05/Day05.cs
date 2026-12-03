using System.Buffers.Text;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace AdventOfCode;

public static partial class Solution2016
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static unsafe (string, string) Day05(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day05(input), Part2Day05(input));
    }

    public static unsafe string Part1Day05(ReadOnlySpan<char> input)
    {
        Span<byte> inputBuf = stackalloc byte[16];
        Span<byte> outputBuf = stackalloc byte[16];
        for (int i = 0; i < input.Length; i++)
            inputBuf[i] = (byte)input[i];

        Span<byte> passwordPortion = inputBuf[input.Length..];

        byte passwordIndex = 0;
        int currentPosition = 0;
        Span<char> password = stackalloc char[8];
        while (passwordIndex < 8)
        {
            Utf8Formatter.TryFormat(currentPosition, passwordPortion, out var written);
            MD5.HashData(inputBuf[..(written + input.Length)], outputBuf);

            if (outputBuf[0] == 0 && outputBuf[1] == 0 && (outputBuf[2] & 0xF0) == 0)
                password[passwordIndex++] = Day05ConvertToHex(outputBuf[2] & 0x0F);

            currentPosition++;
        }

        return new string(password);
    }

    public static unsafe string Part2Day05(ReadOnlySpan<char> input)
    {
        Span<byte> inputBuf = stackalloc byte[16];
        Span<byte> outputBuf = stackalloc byte[16];
        for (int i = 0; i < input.Length; i++)
            inputBuf[i] = (byte)input[i];

        Span<byte> passwordPortion = inputBuf[input.Length..];

        byte passwordIndex = 0;
        int currentPosition = 0;
        Span<char> password = stackalloc char[8];
        while (passwordIndex < 8)
        {
            Utf8Formatter.TryFormat(currentPosition, passwordPortion, out var written);
            MD5.HashData(inputBuf[..(written + input.Length)], outputBuf);

            if (outputBuf[0] == 0 && outputBuf[1] == 0 && (outputBuf[2] & 0xF0) == 0)
            {
                var index = outputBuf[2] & 0x0F;
                if (index < 8 && password[index] == 0)
                {
                    password[index] = Day05ConvertToHex((outputBuf[3] & 0xF0) >> 4);
                    passwordIndex++;
                }
            }

            currentPosition++;
        }

        return new string(password);
    }

    private static char Day05ConvertToHex(int b)
    {
        return b switch
        {
            0 => '0',
            1 => '1',
            2 => '2',
            3 => '3',
            4 => '4',
            5 => '5',
            6 => '6',
            7 => '7',
            8 => '8',
            9 => '9',
            10 => 'a',
            11 => 'b',
            12 => 'c',
            13 => 'd',
            14 => 'e',
            15 => 'f',
            _ => throw new Exception()
        };
    }
}