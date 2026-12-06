using System.Diagnostics;

namespace AdventOfCode;

public static partial class Solution2026
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static (long, string) Day06(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day06(input), Part2Day06(input));
    }

    public static long Part1Day06(ReadOnlySpan<char> input)
    {
        Dictionary<ushort, HashSet<ushort>> connections = [];
        var split = input.Split('\n');
        while (split.MoveNext())
        {
            var line = input[split.Current];
            var index = line.IndexOf('-');
            var from = ushort.Parse(line[..index]);

            var tos = line[(index + 1)..];
            var csv = tos.Split(',');
            while (csv.MoveNext())
            {
                var to = ushort.Parse(tos[csv.Current]);
                if (connections.TryGetValue(from, out var fromList))
                    fromList.Add(to);
                else
                    connections[from] = [to];

                if (connections.TryGetValue(to, out var toList))
                    toList.Add(from);
                else
                    connections[to] = [from];
            }
        }

        var width = (int)Math.Sqrt(connections.Count);
        ushort[,] grid = new ushort[width, width];
        HashSet<ushort> twoConnections = [];
        HashSet<ushort> threeConnections = [];
        HashSet<ushort> fourConnections = [];

        foreach (var value in connections)
        {
            if (value.Value.Count == 2)
                twoConnections.Add(value.Key);
            else if (value.Value.Count == 3)
                threeConnections.Add(value.Key);
            else if (value.Value.Count == 4)
                fourConnections.Add(value.Key);
            else
                throw new Exception("This can't be happening...");
        }

        ushort last = grid[0, 0] = twoConnections.First();
        twoConnections.Remove(last);

        for (int i = 1; i < width - 1; i++)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[i, 0] = current;
            last = current;
        }

        last = grid[width - 1, 0] = connections[last].First(twoConnections.Contains);
        twoConnections.Remove(last);

        for (int j = 1; j < width - 1; j++)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[width - 1, j] = current;
            last = current;
        }

        last = grid[width - 1, width - 1] = connections[last].First(twoConnections.Contains);
        twoConnections.Remove(last);

        for (int i = width - 2; i > 0; i--)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[i, width - 1] = current;
            last = current;
        }

        last = grid[0, width - 1] = connections[last].First(twoConnections.Contains);
        twoConnections.Remove(last);

        for (int j = width - 2; j > 0; j--)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[0, j] = current;
            last = current;
        }

        for (int i = 1; i < width - 1; i++)
        {
            for (int j = 1; j < width - 1; j++)
            {
                ushort v1 = grid[i + 1, j], v2 = grid[i, j + 1], v3 = grid[i - 1, j], v4 = grid[i, j - 1];
                var current = fourConnections.First(a => (v1 == 0 || connections[v1].Contains(a)) && (v2 == 0 || connections[v2].Contains(a)) && (v3 == 0 || connections[v3].Contains(a)) && (v4 == 0 || connections[v4].Contains(a)));
                fourConnections.Remove(current);
                grid[i, j] = current;
            }
        }

        return grid[width / 2, width / 2];
    }

    public static string Part2Day06(ReadOnlySpan<char> input)
    {
        Dictionary<ushort, HashSet<ushort>> connections = [];
        var split = input.Split('\n');
        while (split.MoveNext())
        {
            var line = input[split.Current];
            var index = line.IndexOf('-');
            var from = ushort.Parse(line[..index]);

            var tos = line[(index + 1)..];
            var csv = tos.Split(',');
            while (csv.MoveNext())
            {
                var to = ushort.Parse(tos[csv.Current]);
                if (connections.TryGetValue(from, out var fromList))
                    fromList.Add(to);
                else
                    connections[from] = [to];

                if (connections.TryGetValue(to, out var toList))
                    toList.Add(from);
                else
                    connections[to] = [from];
            }
        }

        var width = (int)Math.Sqrt(connections.Count);
        ushort[,] grid = new ushort[width, width];
        HashSet<ushort> twoConnections = [];
        HashSet<ushort> threeConnections = [];
        HashSet<ushort> fourConnections = [];

        foreach (var value in connections)
        {
            if (value.Value.Count == 2)
                twoConnections.Add(value.Key);
            else if (value.Value.Count == 3)
                threeConnections.Add(value.Key);
            else if (value.Value.Count == 4)
                fourConnections.Add(value.Key);
            else
                throw new Exception("This can't be happening...");
        }

        ushort last = grid[0, 0] = twoConnections.First();
        twoConnections.Remove(last);

        for (int i = 1; i < width - 1; i++)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[i, 0] = current;
            last = current;
        }

        last = grid[width - 1, 0] = connections[last].First(twoConnections.Contains);
        twoConnections.Remove(last);

        for (int j = 1; j < width - 1; j++)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[width - 1, j] = current;
            last = current;
        }

        last = grid[width - 1, width - 1] = connections[last].First(twoConnections.Contains);
        twoConnections.Remove(last);

        for (int i = width - 2; i > 0; i--)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[i, width - 1] = current;
            last = current;
        }

        last = grid[0, width - 1] = connections[last].First(twoConnections.Contains);
        twoConnections.Remove(last);

        for (int j = width - 2; j > 0; j--)
        {
            var current = connections[last].First(threeConnections.Contains);
            threeConnections.Remove(current);
            grid[0, j] = current;
            last = current;
        }

        for (int i = 1; i < width - 1; i++)
        {
            for (int j = 1; j < width - 1; j++)
            {
                ushort v1 = grid[i + 1, j], v2 = grid[i, j + 1], v3 = grid[i - 1, j], v4 = grid[i, j - 1];
                var current = fourConnections.First(a => (v1 == 0 || connections[v1].Contains(a)) && (v2 == 0 || connections[v2].Contains(a)) && (v3 == 0 || connections[v3].Contains(a)) && (v4 == 0 || connections[v4].Contains(a)));
                fourConnections.Remove(current);
                grid[i, j] = current;
            }
        }

        int trackedId = 2026;
        (int, int) loc1 = (47, 30), loc2 = (29, 59), loc3 = (56, 35);
        (int, int) cur1 = (-1, -1), cur2 = (-1, -1), cur3 = (-1, -1), tracked = (-1, -1);
        for (int i = 0; i < width; i++)
            for (int j = 0; j < width; j++)
                if (grid[i, j] == 1)
                    cur1 = (i, j);
                else if (grid[i, j] == 2)
                    cur2 = (i, j);
                else if (grid[i, j] == 3)
                    cur3 = (i, j);
                else if (grid[i, j] == trackedId)
                    tracked = (i, j);

        var diff = (loc1.Item1 - cur1.Item1, loc1.Item2 - cur1.Item2);
        cur1 = loc1;
        cur2 = (cur2.Item1 + diff.Item1, cur2.Item2 + diff.Item2);
        cur3 = (cur3.Item1 + diff.Item1, cur3.Item2 + diff.Item2);
        tracked = (tracked.Item1 + diff.Item1, tracked.Item2 + diff.Item2);

        var rand = new Random();
        while (cur2 != loc2)
        {
            var flipOrRotate = rand.Next(2);
            if (flipOrRotate == 0)
            {
                var horizontalOrVertical = rand.Next(2);
                if (horizontalOrVertical == 0)
                {
                    cur2 = (cur1.Item1 - (cur2.Item1 - cur1.Item1), cur2.Item2);
                    cur3 = (cur1.Item1 - (cur3.Item1 - cur1.Item1), cur3.Item2);
                    tracked = (cur1.Item1 - (tracked.Item1 - cur1.Item1), tracked.Item2);
                }
                else
                {
                    cur2 = (cur2.Item1, cur1.Item2 - (cur2.Item2 - cur1.Item2));
                    cur3 = (cur3.Item1, cur1.Item2 - (cur3.Item2 - cur1.Item2));
                    tracked = (tracked.Item1, cur1.Item2 - (tracked.Item2 - cur1.Item2));
                }
            }
            else
            {
                var degrees = rand.Next(3);
                if (degrees == 0)
                {
                    cur2 = (cur1.Item1 - (cur2.Item2 - cur1.Item2), cur1.Item2 + (cur2.Item1 - cur1.Item1));
                    cur3 = (cur1.Item1 - (cur3.Item2 - cur1.Item2), cur1.Item2 + (cur3.Item1 - cur1.Item1));
                    tracked = (cur1.Item1 - (tracked.Item2 - cur1.Item2), cur1.Item2 + (tracked.Item1 - cur1.Item1));
                }
                else if (degrees == 1)
                {
                    cur2 = (cur1.Item1 - (cur2.Item1 - cur1.Item1), cur1.Item2 - (cur2.Item2 - cur1.Item2));
                    cur3 = (cur1.Item1 - (cur3.Item1 - cur1.Item1), cur1.Item2 - (cur3.Item2 - cur1.Item2));
                    tracked = (cur1.Item1 - (tracked.Item1 - cur1.Item1), cur1.Item2 - (tracked.Item2 - cur1.Item2));
                }
                else
                {
                    cur2 = (cur1.Item1 + (cur2.Item2 - cur1.Item2), cur1.Item2 - (cur2.Item1 - cur1.Item1));
                    cur3 = (cur1.Item1 + (cur3.Item2 - cur1.Item2), cur1.Item2 - (cur3.Item1 - cur1.Item1));
                    tracked = (cur1.Item1 + (tracked.Item2 - cur1.Item2), cur1.Item2 - (tracked.Item1 - cur1.Item1));
                }
            }
        }

        Debug.Assert(cur3 == loc3);
        return tracked.Item1 + "," + tracked.Item2;
    }
}