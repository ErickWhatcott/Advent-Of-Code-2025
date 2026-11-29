using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace AdventOfCode;

public static partial class Solution2016
{
    [TimePart]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day11(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day11(input), Part2Day11(input));
    }

    public static int Part1Day11(ReadOnlySpan<char> input)
    {
        var map = Day11Map.Parse(input);
        HashSet<Day11Map> visited = [map];
        Span<Day11Map> range = stackalloc Day11Map[128];

        Queue<(Day11Map map, int steps)> queue = new();
        queue.Enqueue((map, 0));

        while (queue.TryDequeue(out var currentTuple))
        {
            var (currentMap, currentSteps) = currentTuple;
            var count = Day11Map.EnumeratePossibilities(currentMap, range);

            for (int i = 0; i < count; i++)
            {
                if (!Day11Map.HasCollisions(range[i]) && visited.Add(range[i]))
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
        var map = Day11Map.Parse(input);
        map.Pairs[map.PairCount++] = (int)new Day11Pair() { Type = Day11Map.HashTypeString("elerium"), GeneratorLevel = 0, MicrochipLevel = 0 };
        map.Pairs[map.PairCount++] = (int)new Day11Pair() { Type = Day11Map.HashTypeString("dilithium"), GeneratorLevel = 0, MicrochipLevel = 0 };

        HashSet<Day11Map> visited = [map];
        Span<Day11Map> range = stackalloc Day11Map[256];

        Queue<(Day11Map map, int steps)> queue = new();
        queue.Enqueue((map, 0));

        while (queue.TryDequeue(out var currentTuple))
        {
            var (currentMap, currentSteps) = currentTuple;
            var count = Day11Map.EnumeratePossibilities(currentMap, range);

            for (int i = 0; i < count; i++)
            {
                if (!Day11Map.HasCollisions(range[i]) && visited.Add(range[i]))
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
        public byte ElevatorIndex;
        public byte PairCount;
        public fixed int Pairs[7];

        public static Day11Map Copy(Day11Map map)
        {
            var newMap = new Day11Map();

            newMap.ElevatorIndex = map.ElevatorIndex;
            newMap.PairCount = map.PairCount;
            newMap.Pairs[0] = map.Pairs[0];
            newMap.Pairs[1] = map.Pairs[1];
            newMap.Pairs[2] = map.Pairs[2];
            newMap.Pairs[3] = map.Pairs[3];
            newMap.Pairs[4] = map.Pairs[4];
            newMap.Pairs[5] = map.Pairs[5];
            newMap.Pairs[6] = map.Pairs[6];

            return newMap;
        }

        public static bool IsFinished(Day11Map map)
        {
            return map.ElevatorIndex == 3 &&
                ((Day11Pair)map.Pairs[0]).Finished &&
                ((Day11Pair)map.Pairs[1]).Finished &&
                ((Day11Pair)map.Pairs[2]).Finished &&
                ((Day11Pair)map.Pairs[3]).Finished &&
                ((Day11Pair)map.Pairs[4]).Finished && 
                ((Day11Pair)map.Pairs[5]).Finished && 
                ((Day11Pair)map.Pairs[6]).Finished;
        }

        public static int EnumeratePossibilities(Day11Map map, Span<Day11Map> destination)
        {
            destination.Clear();
            int currentIndex = 0;

            if (map.ElevatorIndex > 0)
            { // You can either move down one or two items.
                byte newIndex = (byte)(map.ElevatorIndex - 1);
                for (byte i = 0; i < map.PairCount; i++)
                {
                    var currPair = (Day11Pair)map.Pairs[i];
                    if (currPair.GeneratorLevel != map.ElevatorIndex && currPair.MicrochipLevel != map.ElevatorIndex)
                        continue;

                    if (currPair.GeneratorLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(map, newIndex, i, true);

                    if (currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(map, newIndex, i, false);

                    if (currPair.GeneratorLevel == map.ElevatorIndex && currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(map, newIndex, i, true, i, false);

                    for (byte j = 0; j < i; j++)
                    {
                        var otherPair = (Day11Pair)map.Pairs[j];

                        if (otherPair.GeneratorLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, true, j, true);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, false, j, true);
                        }

                        if (otherPair.MicrochipLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, true, j, false);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, false, j, false);
                        }
                    }
                }
            }

            if (map.ElevatorIndex < 3)
            { // You can either move down one or two items.
                byte newIndex = (byte)(map.ElevatorIndex + 1);
                for (byte i = 0; i < map.PairCount; i++)
                {
                    var currPair = (Day11Pair)map.Pairs[i];
                    if (currPair.GeneratorLevel != map.ElevatorIndex && currPair.MicrochipLevel != map.ElevatorIndex)
                        continue;

                    if (currPair.GeneratorLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(map, newIndex, i, true);

                    if (currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(map, newIndex, i, false);

                    if (currPair.GeneratorLevel == map.ElevatorIndex && currPair.MicrochipLevel == map.ElevatorIndex)
                        destination[currentIndex++] = SimulateMove(map, newIndex, i, true, i, false);

                    for (byte j = 0; j < i; j++)
                    {
                        var otherPair = (Day11Pair)map.Pairs[j];

                        if (otherPair.GeneratorLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, true, j, true);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, false, j, true);
                        }

                        if (otherPair.MicrochipLevel == map.ElevatorIndex)
                        {
                            if (currPair.GeneratorLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, true, j, false);

                            if (currPair.MicrochipLevel == map.ElevatorIndex)
                                destination[currentIndex++] = SimulateMove(map, newIndex, i, false, j, false);
                        }
                    }
                }
            }

            return currentIndex;
        }

        public static Day11Map SimulateMove(Day11Map map, byte newLevel, byte index1, bool isGenerator1, byte index2, bool isGenerator2)
        {
            var copy = Copy(map);
            copy.ElevatorIndex = newLevel;

            var pair1 = (Day11Pair)copy.Pairs[index1];
            pair1.SetLevel(newLevel, isGenerator1);
            copy.Pairs[index1] = (int)pair1;

            var pair2 = (Day11Pair)copy.Pairs[index2];
            pair2.SetLevel(newLevel, isGenerator2);
            copy.Pairs[index2] = (int)pair2;

            return copy;
        }

        public static Day11Map SimulateMove(Day11Map map, byte newLevel, byte index1, bool isGenerator1)
        {
            var copy = Copy(map);
            copy.ElevatorIndex = newLevel;

            var pair1 = (Day11Pair)copy.Pairs[index1];
            pair1.SetLevel(newLevel, isGenerator1);
            copy.Pairs[index1] = (int)pair1;

            return copy;
        }

        public static bool HasCollisions(Day11Map map)
        {
            for (int i = 0; i < map.PairCount; i++)
            {
                var currPair = (Day11Pair)map.Pairs[i];
                if (currPair.GeneratorLevel == currPair.MicrochipLevel)
                    continue;

                for (int j = 0; j < i; j++)
                {
                    var otherPair = (Day11Pair)map.Pairs[j];
                    if (currPair.MicrochipLevel == otherPair.GeneratorLevel)
                        return true;
                }

                for (int j = i + 1; j < map.PairCount; j++)
                {
                    var otherPair = (Day11Pair)map.Pairs[j];
                    if (currPair.MicrochipLevel == otherPair.GeneratorLevel)
                        return true;
                }
            }

            return false;
        }

        public static Day11Map Parse(ReadOnlySpan<char> input)
        {
            var map = new Day11Map();
            map.ElevatorIndex = 0;

            var currentIndex = 0;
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

                    for (int i = 0; i < currentIndex; i++)
                    {
                        var snap = (Day11Pair)map.Pairs[i];
                        if (snap.Type == typeVal)
                        {
                            snap.SetLevel(currentFloor, isGenerator);
                            map.Pairs[i] = (int)snap;
                            goto found;
                        }
                    }

                    var pair = new Day11Pair();
                    pair.Type = typeVal;
                    pair.SetLevel(currentFloor, isGenerator);
                    map.Pairs[currentIndex++] = (int)pair;

                found:
                    continue;
                }

                currentFloor++;
            }

            map.PairCount = (byte)currentIndex;
            return map;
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

        public override bool Equals([NotNullWhen(true)] object? obj)
        {
            return obj is Day11Map other &&
                ElevatorIndex == other.ElevatorIndex &&
                Pairs[0] == other.Pairs[0] &&
                Pairs[1] == other.Pairs[1] &&
                Pairs[2] == other.Pairs[2] &&
                Pairs[3] == other.Pairs[3] &&
                Pairs[4] == other.Pairs[4] &&
                Pairs[5] == other.Pairs[5] &&
                Pairs[6] == other.Pairs[6];
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(ElevatorIndex, Pairs[0], Pairs[1], Pairs[2], Pairs[3], Pairs[4], Pairs[5], Pairs[6]);
        }
    }

    [StructLayout(LayoutKind.Sequential)]
    private ref struct Day11Pair
    {
        public ushort Type { get; set; }
        public byte GeneratorLevel { get; set; }
        public byte MicrochipLevel { get; set; }

        public readonly bool Finished => Type == 0 || (GeneratorLevel == 3 && MicrochipLevel == 3);

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public unsafe void SetLevel(byte level, bool isGenerator)
        {
            fixed (Day11Pair* ptr = &this)
            {
                byte* bytes = (byte*)ptr;
                bytes[isGenerator ? 2 : 3] = level;
            }
        }

        public static explicit operator int(Day11Pair pair)
            => Unsafe.BitCast<Day11Pair, int>(pair);

        public static explicit operator Day11Pair(int pair)
            => Unsafe.BitCast<int, Day11Pair>(pair);
    }
}