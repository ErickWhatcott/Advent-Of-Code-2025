namespace AdventOfCode;

public static partial class Solution2026
{
    [Completed]
    [DefineInput(InputType.FullInput)]
    public static (long, long) Day05(string? input = null)
    {
        input ??= ReadFullInput();

        return (Part1Day05(input), Part2Day05(input));
    }

    public static long Part1Day05(ReadOnlySpan<char> input)
    {
        Span<byte> seen = stackalloc byte[1024];

        for (int iter = 0; iter < 3; iter++)
        {
            var split = input.Split('[');
            split.MoveNext();

            while (split.MoveNext())
            {
                var ind = input[split.Current];
                if (char.IsNumber(ind[0]))
                {
                    if (ind[1] == ']')
                    {
                        byte val = (byte)(ind[0] - '0');

                        for (int i = 1; i < 1024; i++)
                        {
                            if (seen[i] > 0 && seen[i] < 3)
                            {
                                var abutted = i * 10 + val;
                                if (seen[abutted] == 0 || seen[i] < seen[abutted])
                                    seen[abutted] = (byte)(seen[i] + 1);
                            }
                        }

                        seen[val] = 1;
                    }
                    else
                    {
                        byte from = (byte)(ind[0] - '0');
                        byte to = (byte)(ind[3] - '0');

                        for (int i = 1; i < 1024; i++)
                        {
                            if (seen[i] > 0 && seen[i] < 3)
                            {
                                // var abutted = ((from != 0 && i / 100 == from) ? to : (i / 100)) * 100 + ((from != 0 && (i / 10 % 10) == from) ? to : (i / 10 % 10)) * 10 + ((i % 10) == from ? to : i % 10);
                                int abutted = ((from != 0 && i / 100 == from) ? to : (i / 100)) * 100 + (((from != 0 || i / 100 != 0) && (i / 10 % 10) == from) ? to : (i / 10 % 10)) * 10 + ((i % 10) == from ? to : i % 10);
                                if (seen[abutted] == 0 || seen[i] < seen[abutted])
                                    seen[abutted] = (byte)(seen[i] + 1);
                            }
                        }
                    }
                }
                else if (ind[0] == '*')
                {
                    byte val = (byte)(ind[1] - '0');
                    for (int i = 1; i < 1024; i++)
                    {
                        if (seen[i] > 0 && seen[i] < 3)
                        {
                            var abutted = i * val;
                            if (seen[abutted] == 0 || seen[i] < seen[abutted])
                                seen[abutted] = (byte)(seen[i] + 1);
                        }
                    }
                }
                else if (ind[0] == '/')
                {
                    byte val = (byte)(ind[1] - '0');
                    for (int i = 1; i < 1024; i++)
                    {
                        if (seen[i] > 0 && seen[i] < 3)
                        {
                            var abutted = i / val;
                            if (seen[abutted] == 0 || seen[i] < seen[abutted])
                                seen[abutted] = (byte)(seen[i] + 1);
                        }
                    }
                }
                else if (ind[0] == 'o')
                {
                    for (int i = 1; i < 1024; i++)
                    {
                        if (seen[i] > 0 && seen[i] < 3)
                        {
                            var abutted = 100 * (i / 64) + 10 * (i / 8 % 8) + i % 8;
                            if (seen[abutted] == 0 || seen[i] < seen[abutted])
                                seen[abutted] = (byte)(seen[i] + 1);
                        }
                    }
                }
                else if (ind[0] == 'b')
                {
                    for (int i = 1; i < 1024; i++)
                    {
                        if (seen[i] > 0 && seen[i] < 3)
                        {
                            var abutted = i / 10;
                            if (seen[abutted] == 0 || seen[i] < seen[abutted])
                                seen[abutted] = (byte)(seen[i] + 1);
                        }
                    }
                }
            }
        }

        int count = 0;
        for (int i = 1; i < 1024; i++)
            if (seen[i] > 0)
                count += i;

        return count;
    }

    public static long Part2Day05(ReadOnlySpan<char> input)
    {
        checked
        {
            bool newFound;
            Span<bool> seen = stackalloc bool[10_000];
            seen[0] = true;

            do
            {
                newFound = false;
                var split = input.Split('[');
                split.MoveNext();

                while (split.MoveNext())
                {
                    var ind = input[split.Current];
                    if (char.IsNumber(ind[0]))
                    {
                        if (ind[1] == ']')
                        {
                            byte val = (byte)(ind[0] - '0');

                            for (int i = 1; i < 1_000; i++)
                            {
                                if (seen[i])
                                {
                                    var abutted = i * 10 + val;
                                    newFound |= !seen[abutted];
                                    seen[abutted] = true;
                                }
                            }

                            newFound |= !seen[val];
                            seen[val] = true;
                        }
                        else
                        {
                            byte from = (byte)(ind[0] - '0');
                            byte to = (byte)(ind[3] - '0');

                            for (int i = 0; i < 10_000; i++)
                            {
                                if (seen[i])
                                {
                                    var abutted = ((from != 0 && i / 1000 == from) ? to : (i / 1000)) * 1000 + (((from != 0 || i / 1000 != 0) && i / 100 % 10 == from) ? to : (i / 100 % 10)) * 100 + (((from != 0 || i / 100 != 0) && (i / 10 % 10) == from) ? to : (i / 10 % 10)) * 10 + ((i % 10) == from ? to : i % 10);
                                    newFound |= !seen[abutted];
                                    seen[abutted] = true;
                                }
                            }
                        }
                    }
                    else if (ind[0] == '*')
                    {
                        byte val = (byte)(ind[1] - '0');
                        for (int i = 1; i < 5_000; i++)
                        {
                            if (seen[i])
                            {
                                var abutted = i * val;
                                if(abutted <= 9999)
                                {
                                    newFound |= !seen[abutted];
                                    seen[abutted] = true;
                                }
                            }
                        }
                    }
                    else if (ind[0] == '/')
                    {
                        byte val = (byte)(ind[1] - '0');
                        for (int i = 1; i < 10_000; i++)
                        {
                            if (seen[i])
                            {
                                var abutted = i / val;
                                newFound |= !seen[abutted];
                                seen[abutted] = true;
                            }
                        }
                    }
                    else if (ind[0] == 'o')
                    {
                        for (int i = 1; i < 4096; i++)
                        {
                            if (seen[i])
                            {
                                var abutted = 1000 * (i / 512) + 100 * (i / 64 % 8) + 10 * (i / 8 % 8) + i % 8;
                                newFound |= !seen[abutted];
                                seen[abutted] = true;
                            }
                        }
                    }
                    else if (ind[0] == 'b')
                    {
                        for (int i = 1; i < 10_000; i++)
                        {
                            if (seen[i])
                            {
                                var abutted = i / 10;
                                newFound |= !seen[abutted];
                                seen[abutted] = true;
                            }
                        }
                    }
                }
            } while(newFound);
            

            int count = 0;
            for (int i = 1; i < 10_000; i++)
                if (seen[i])
                    count += i;

            return count;
        }
    }
}