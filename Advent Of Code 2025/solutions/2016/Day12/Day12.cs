using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AdventOfCode;

public static partial class Solution2016
{
    [TimePart]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day12(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day12(input), Part2Day12(input));
    }

    [TimePart]
    public static unsafe int Part1Day12(ReadOnlySpan<char> input)
    {
        var instructionSet = new Day12InstructionSet();
        instructionSet.Parse(input);
        instructionSet.Execute();
        return instructionSet.Registers[0];
    }

    [TimePart]
    public static unsafe int Part2Day12(ReadOnlySpan<char> input)
    {
        var instructionSet = new Day12InstructionSet();
        instructionSet.Parse(input);
        instructionSet.Registers[2] = 1;
        instructionSet.Execute();
        return instructionSet.Registers[0];
    }

    private unsafe ref struct Day12InstructionSet
    {
        private fixed ulong Instructions[32];
        private int InstructionCount;
        public fixed int Registers[4];

        public void Parse(ReadOnlySpan<char> span)
        {
            var split = span.Split('\n');
            while(split.MoveNext())
            {
                var line = span[split.Current];
                var instruction = new Day12Instruction();

                instruction.InstructionType = line[0];

                line = line[4..];
                var index = line.IndexOf(' ');
                instruction.Arg1Type = char.IsLetter(line[0]);
                instruction.Arg1Value = char.IsLetter(line[0]) ? (short)(line[0] - 'a') : short.Parse(line[..(index == -1 ? line.Length : index)]);

                if(index != -1)
                {
                    line = line[(index + 1)..];
                    instruction.Arg2Type = char.IsLetter(line[0]);
                    instruction.Arg2Value = char.IsLetter(line[0]) ? (short)(line[0] - 'a') : short.Parse(line);
                }

                Instructions[InstructionCount++] = (ulong)instruction;
            }
        }

        public void Execute()
        {
            fixed(ulong* startPtr = Instructions)
            {
                Day12Instruction* currPtr = (Day12Instruction*)startPtr;
                Day12Instruction* endPtr = currPtr + InstructionCount;

                while(currPtr < endPtr)
                {
                    var instruction = *currPtr;
                    switch(instruction.InstructionType)
                    {
                        case 'c':
                            // `cpy x y` copies x (either an integer or the value of a register) into register y.
                            Registers[instruction.Arg2Value] = instruction.Arg1Type ? Registers[instruction.Arg1Value] : instruction.Arg1Value;
                            currPtr++;
                            break;

                        case 'i':
                            // `inc x` increases the value of register x by one.
                            Registers[instruction.Arg1Value]++;
                            currPtr++;
                            break;

                        case 'd':
                            // `dec x` decreases the value of register x by one.
                            Registers[instruction.Arg1Value]--;
                            currPtr++;
                            break;

                        case 'j':
                            // `jnz x y` jumps to an instruction y away (positive means forward; negative means backward), but only if x is not zero.
                            currPtr += (instruction.Arg1Type ? Registers[instruction.Arg1Value] : instruction.Arg1Value) == 0
                                ? 1
                                :instruction.Arg2Type ? Registers[instruction.Arg2Value] : instruction.Arg2Value;
                            break;
                    }
                }
            }
        }
    }

    private ref struct Day12Instruction
    {
        public char InstructionType { get; set; }
        public bool Arg1Type { get; set; }
        public bool Arg2Type { get; set; }
        public short Arg1Value { get; set; }
        public short Arg2Value { get; set; }

        public static explicit operator ulong(Day12Instruction instruction)
        {
            return Unsafe.BitCast<Day12Instruction, ulong>(instruction);
        }

        public static explicit operator Day12Instruction(ulong instruction)
        {
            return Unsafe.BitCast<ulong, Day12Instruction>(instruction);
        }
    }
}