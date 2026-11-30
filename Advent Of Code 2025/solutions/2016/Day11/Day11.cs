using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AdventOfCode;

public static partial class Solution2016
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day11(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day11(input), Part2Day11(input));
    }

    public static int Part1Day11(ReadOnlySpan<char> input)
    {
        var (map, pairCount) = Day11Map.Parse(input);

        HashSet<uint> visited = [(uint)map];
        Span<Day11Pair> expand = stackalloc Day11Pair[8];
        Span<Day11Map> range = stackalloc Day11Map[128];

        Queue<(Day11Map map, int steps)> queue = new();
        queue.Enqueue((map, 0));

        while (queue.TryDequeue(out var currentTuple))
        {
            var (currentMap, currentSteps) = currentTuple;
            var count = Day11Map.EnumeratePossibilities(currentMap, pairCount, expand, range);

            for (int i = 0; i < count; i++)
            {
                if (!Day11Map.HasCollisions(range[i], pairCount) && visited.Add((uint)range[i]))
                {
                    if (Day11Map.IsFinished(range[i]))
                        return currentSteps + 1;
                    queue.Enqueue((range[i], currentSteps + 1));
                }
            }
        }

        return 0;
    }

    public static unsafe int Part2Day11(ReadOnlySpan<char> input)
    {
        var (map, pairCount) = Day11Map.Parse(input);
        map.AddBlankPair(pairCount++);
        map.AddBlankPair(pairCount++);

        HashSet<uint> visited = [(uint)map];
        Span<Day11Pair> expand = stackalloc Day11Pair[8];
        Span<Day11Map> range = stackalloc Day11Map[255];

        Queue<(Day11Map map, int steps)> queue = new();
        queue.Enqueue((map, 0));

        while (queue.TryDequeue(out var currentTuple))
        {
            var (currentMap, currentSteps) = currentTuple;
            var count = Day11Map.EnumeratePossibilities(currentMap, pairCount, expand, range);

            for (int i = 0; i < count; i++)
            {
                if (!Day11Map.HasCollisions(range[i], pairCount) && visited.Add((uint)range[i]))
                {
                    if (Day11Map.IsFinished(range[i]))
                        return currentSteps + 1;
                    queue.Enqueue((range[i], currentSteps + 1));
                }
            }
        }

        return 0;
    }

    private unsafe struct Day11Map
    {
        public const byte NIBBLE_MAX = 15;
        public const int MAX_PAIRS = 7;
        public uint Value;

        public byte ElevatorIndex 
        {
            get => GetNibble(7);
            set => SetNibble(7, value);
        }

        private byte GetNibble(byte nibbleIndex)
        {
            return (byte)((Value >> (nibbleIndex << 2)) & NIBBLE_MAX);
        }
        
        private void SetNibble(byte nibbleIndex, byte value)
        {
            Value = (uint)((Value & ~(NIBBLE_MAX << (nibbleIndex << 2))) | (uint)((value & NIBBLE_MAX) << (nibbleIndex << 2)));
        }
        

        public Day11Map(uint value = 0)
            => Value = value;

        public void AddBlankPair(byte nibbleIndex)
            => SetNibble(nibbleIndex, 0);

        public static bool IsFinished(Day11Map map)
        {
            return (uint)map == 0x3FFFFFFF;
        }

        public static int EnumeratePossibilities(Day11Map map, byte pairCount, Span<Day11Pair> expand, Span<Day11Map> destination)
        {
            byte currentIndex = 0;
            for(byte i = 0; i < 8; i++)
                expand[i] = (Day11Pair)map.GetNibble(i);

            if (map.ElevatorIndex > 0)
            { // You can either move down one or two items.
                byte newIndex = (byte)(map.ElevatorIndex - 1);
                for (byte i = 0; i < pairCount; i++)
                {
                    var currPair = expand[i];
                    if (currPair.GeneratorLevel != map.ElevatorIndex && currPair.MicrochipLevel != map.ElevatorIndex)
                        continue;

                    if (currPair.GeneratorLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true);

                    if (currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, false);

                    if (currPair.GeneratorLevel == map.ElevatorIndex && currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true, i, false);

                    for (byte j = 0; j < i; j++)
                    {
                        var otherPair = expand[j];

                        if (otherPair.GeneratorLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true, j, true);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, false, j, true);
                        }

                        if (otherPair.MicrochipLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true, j, false);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, false, j, false);
                        }
                    }
                }
            }

            if (map.ElevatorIndex < 3)
            { // You can either move down one or two items.
                byte newIndex = (byte)(map.ElevatorIndex + 1);
                for (byte i = 0; i < pairCount; i++)
                {
                    var currPair = expand[i];
                    if (currPair.GeneratorLevel != map.ElevatorIndex && currPair.MicrochipLevel != map.ElevatorIndex)
                        continue;

                    if (currPair.GeneratorLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true);

                    if (currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, false);

                    if (currPair.GeneratorLevel == map.ElevatorIndex && currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true, i, false);

                    for (byte j = 0; j < i; j++)
                    {
                        var otherPair = expand[j];

                        if (otherPair.GeneratorLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true, j, true);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, false, j, true);
                        }

                        if (otherPair.MicrochipLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, true, j, false);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(expand, pairCount, newIndex, i, false, j, false);
                        }
                    }
                }
            }

            return currentIndex;
        }

        public static Day11Map SimulateMove(Span<Day11Pair> map, byte pairCount, byte newLevel, byte index1, bool isGenerator1, byte index2, bool isGenerator2)
        {
            Span<Day11Pair> copySpan = stackalloc Day11Pair[7];
            map[..7].CopyTo(copySpan);

            copySpan[index1].SetLevel(newLevel, isGenerator1);
            copySpan[index2].SetLevel(newLevel, isGenerator2);
            copySpan[..pairCount].Sort();

            Day11Map copyMap = new();
            for(byte i = 0; i < 7; i++)
                copyMap.SetNibble(i, (byte)copySpan[i]);
            copyMap.ElevatorIndex = newLevel;

            return copyMap;
        }

        public static Day11Map SimulateMove(Span<Day11Pair> map, byte pairCount, byte newLevel, byte index1, bool isGenerator1)
        {
            Span<Day11Pair> copySpan = stackalloc Day11Pair[7];
            map[..7].CopyTo(copySpan);

            copySpan[index1].SetLevel(newLevel, isGenerator1);
            copySpan[..pairCount].Sort();

            Day11Map copyMap = new();
            for(byte i = 0; i < 7; i++)
                copyMap.SetNibble(i, (byte)copySpan[i]);
            copyMap.ElevatorIndex = newLevel;

            return copyMap;
        }

        public static bool HasCollisions(Day11Map map, byte pairCount)
        {
            for (byte i = 0; i < pairCount; i++)
            {
                var currPair = (Day11Pair)map.GetNibble(i);
                if (currPair.GeneratorLevel == currPair.MicrochipLevel)
                    continue;

                for (byte j = 0; j < i; j++)
                {
                    var otherPair = (Day11Pair)map.GetNibble(j);
                    if (currPair.MicrochipLevel == otherPair.GeneratorLevel)
                        return true;
                }

                for (byte j = (byte)(i + 1); j < pairCount; j++)
                {
                    var otherPair = (Day11Pair)map.GetNibble(j);
                    if (currPair.MicrochipLevel == otherPair.GeneratorLevel)
                        return true;
                }
            }

            return false;
        }

        public static (Day11Map, byte) Parse(ReadOnlySpan<char> input)
        {
            var map = new Day11Map();
            map.ElevatorIndex = 0;

            Span<ushort> types = stackalloc ushort[MAX_PAIRS];

            byte currentIndex = 0;
            byte currentFloor = 0;
            var lines = input.Split('\n');
            while (lines.MoveNext())
            {
                var currentLine = input[lines.Current];
                currentLine = currentLine[(currentLine.IndexOf("contains") + "contains".Length)..];
                currentLine = currentLine.Trim([' ', '.']);

                if (currentLine.Equals("nothing relevant", StringComparison.Ordinal))
                    continue;

                var items = currentLine.Split(" a ");
                while (items.MoveNext())
                {
                    var currentItem = currentLine[items.Current].Trim("and").Trim([',', ' ']);

                    var isGenerator = currentItem.EndsWith("generator", StringComparison.Ordinal);
                    var typeVal = HashTypeString(currentItem[..currentItem.IndexOfAny(['-', ' '])]);

                    for (byte i = 0; i < currentIndex; i++)
                    {
                        if (types[i] == typeVal)
                        {
                            var snap = (Day11Pair)map.GetNibble(i);
                            snap.SetLevel(currentFloor, isGenerator);
                            map.SetNibble(i, (byte)snap);
                            goto found;
                        }
                    }

                    var pair = new Day11Pair();
                    pair.SetLevel(currentFloor, isGenerator);
                    types[currentIndex] = typeVal;
                    map.SetNibble(currentIndex++, (byte)pair);

                found:
                    continue;
                }

                currentFloor++;
            }

            for(byte i = currentIndex; i < MAX_PAIRS; i++)
                map.SetNibble(i, 0x0F);

            return (map, currentIndex);
        }

        public static ushort HashTypeString(ReadOnlySpan<char> str)
        {
            fixed (char* typeStr = str)
            {
                var firstChar = *(int*)typeStr;
                var secondChar = *((int*)typeStr + 1);
                ushort typeVal = (ushort)((((short)firstChar) * ((short)firstChar << 4)) | (((short)secondChar) * ((short)secondChar << 4)));

                return typeVal;
            }
        }

        public static explicit operator uint(Day11Map map)
            => map.Value;

        public static explicit operator Day11Map(uint map)
            => new(map);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct Day11Pair : IEquatable<Day11Pair>, IComparable<Day11Pair>
    {
        public byte Value;
        public readonly byte GeneratorLevel;
        public readonly byte MicrochipLevel;

        public Day11Pair(byte value)
        {
            Value = value;
            GeneratorLevel = (byte)(value >> 2);
            MicrochipLevel = (byte)(value & 3);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void SetLevel(byte level, bool isGenerator)
            => Value = (byte)((Value & ~(3 << (isGenerator ? 2 : 0))) | (level << (isGenerator ? 2 : 0)));

        public readonly bool Equals(Day11Pair other)
            => Value == other.Value;

        public static explicit operator byte(Day11Pair pair)
            => pair.Value;

        public static explicit operator Day11Pair(byte pair)
            => new(pair);

        public static bool operator ==(Day11Pair pair1, Day11Pair pair2)
            => pair1.Value == pair2.Value;

        public static bool operator !=(Day11Pair pair1, Day11Pair pair2)
            => pair1.Value != pair2.Value;

        public override readonly bool Equals(object? obj)
            => obj is not null && Equals((Day11Pair)(byte)obj);

        public override int GetHashCode()
            => Value;

        public int CompareTo(Day11Pair other)
            => Value.CompareTo(other.Value);
    }
}