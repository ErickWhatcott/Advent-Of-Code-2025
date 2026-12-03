using System.Buffers.Text;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AdventOfCode;

public static partial class Solution2016
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day14(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day14(input), Part2Day14(input));
    }

    public static unsafe long Part1Day14(ReadOnlySpan<char> input)
    {
        Span<byte> inputBuf = stackalloc byte[16];
        Span<byte> outputBuf = stackalloc byte[16];
        for (int i = 0; i < input.Length; i++)
            inputBuf[i] = (byte)input[i];

        fixed(byte* outputPtr = outputBuf)
        {
            LinkedList<(uint position, byte value)> linked = [];
            PriorityQueue<byte, uint> queue = new();

            uint currentPosition = 0;
            while (queue.Count < 64 || linked.Count > 0)
            {
                var node = linked.First;
                while(node is not null)
                {
                    if(node.Value.position < currentPosition)
                        linked.Remove(node);

                    node = node.Next;
                }

                Utf8Formatter.TryFormat(currentPosition, inputBuf[input.Length..], out var written);
                MD5.HashData(inputBuf[..(written + input.Length)], outputBuf);

                for(int i = 0; i < 14; i++)
                {
                    uint val = *(uint*)(outputPtr + i);
                    byte target = (byte)(val & 0x000F);
                    if(target == ((val >> 8) & 0x000F) && target == ((val >> 12) & 0x000F) && target == ((val >> 20) & 0x000F))
                    {
                        if(target == ((val >> 4) & 0x000F) || target == ((val >> 16) & 0x000F))
                        {
                            node = linked.First;
                            while(node is not null)
                            {
                                var currentNode = node;
                                node = node.Next;
                                if(currentNode.Value.value == target)
                                {
                                    linked.Remove(currentNode);
                                    queue.Enqueue(currentNode.Value.value, currentNode.Value.position - 1000);
                                }

                            }
                        }
                    }
                }

                if(queue.Count < 64)
                {
                    for(int i = 0; i < 15; i++)
                    {
                        ushort val = *(ushort*)(outputPtr + i);
                        byte target = (byte)(val & 0x000F);
                        if(target == ((val >> 4) & 0x000F) && target == ((val >> 12) & 0x000F))
                        {
                            linked.AddLast((currentPosition + 1000, target));
                            break;
                        }
                        
                        if(target == ((val >> 12) & 0x000F) && target == ((val >> 8) & 0x000F))
                        {
                            linked.AddLast((currentPosition + 1000, (byte)(val & 0x000F)));
                            break;
                        }
                    }
                }

                currentPosition++;
            }

            for(int i = 0; i < 63; i++)
                queue.Dequeue();
            
            queue.TryDequeue(out _, out var position);
            return position;
        }
    }

    public static unsafe long Part2Day14(ReadOnlySpan<char> input)
    {
        Span<byte> inputBuf = stackalloc byte[16];
        Span<byte> outputBuf = stackalloc byte[16];
        Span<byte> tempBuf = stackalloc byte[32];
        for (int i = 0; i < input.Length; i++)
            inputBuf[i] = (byte)input[i];

        fixed(byte* outputPtr = outputBuf)
        {
            LinkedList<(uint position, byte value)> linked = [];
            PriorityQueue<byte, uint> queue = new();

            uint currentPosition = 0;
            while (queue.Count < 64 || linked.Count > 0)
            {
                var node = linked.First;
                while(node is not null)
                {
                    if(node.Value.position < currentPosition)
                        linked.Remove(node);

                    node = node.Next;
                }

                Utf8Formatter.TryFormat(currentPosition, inputBuf[input.Length..], out var written);
                MD5.HashData(inputBuf[..(written + input.Length)], outputBuf);
                for(int j = 0; j < 16; j++)
                {
                    tempBuf[j << 1] = (byte)Day14ConvertToHex((byte)(outputBuf[j] >> 4));
                    tempBuf[(j << 1) + 1] = (byte)Day14ConvertToHex((byte)(outputBuf[j] & 0x0F));
                }

                for(int i = 0; i < 2016; i++)
                {
                    MD5.HashData(tempBuf, outputBuf);
                    for(int j = 0; j < 16; j++)
                    {
                        tempBuf[j << 1] = (byte)Day14ConvertToHex((byte)(outputBuf[j] >> 4));
                        tempBuf[(j << 1) + 1] = (byte)Day14ConvertToHex((byte)(outputBuf[j] & 0x0F));
                    }
                }

                for(int i = 0; i < 14; i++)
                {
                    uint val = *(uint*)(outputPtr + i);
                    byte target = (byte)(val & 0x000F);
                    if(target == ((val >> 8) & 0x000F) && target == ((val >> 12) & 0x000F) && target == ((val >> 20) & 0x000F))
                    {
                        if(target == ((val >> 4) & 0x000F) || target == ((val >> 16) & 0x000F))
                        {
                            node = linked.First;
                            while(node is not null)
                            {
                                var currentNode = node;
                                node = node.Next;
                                if(currentNode.Value.value == target)
                                {
                                    linked.Remove(currentNode);
                                    queue.Enqueue(currentNode.Value.value, currentNode.Value.position - 1000);
                                }

                            }
                        }
                    }
                }

                if(queue.Count < 64)
                {
                    for(int i = 0; i < 15; i++)
                    {
                        ushort val = *(ushort*)(outputPtr + i);
                        byte target = (byte)(val & 0x000F);
                        if(target == ((val >> 4) & 0x000F) && target == ((val >> 12) & 0x000F))
                        {
                            linked.AddLast((currentPosition + 1000, target));
                            break;
                        }
                        
                        if(target == ((val >> 12) & 0x000F) && target == ((val >> 8) & 0x000F))
                        {
                            linked.AddLast((currentPosition + 1000, (byte)(val & 0x000F)));
                            break;
                        }
                    }
                }

                currentPosition++;
            }

            for(int i = 0; i < 63; i++)
                queue.Dequeue();
            
            queue.TryDequeue(out _, out var position);
            return position;
        }
    }

    private static char Day14ConvertToHex(int b)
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