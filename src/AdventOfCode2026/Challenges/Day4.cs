namespace AdventOfCode2026.Challenges;

public static class Day4
{
    public static (int PartOne, int PartTwo) Solve()
    {
        int sumPartOne = 0;

        var lines = File.ReadLines("Challenges/input_day4.txt");

        // part one
        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            sumPartOne += FindShortestPeriod(line);
        }

        // part two
        string longBarcode = string.Concat(lines);
        int partTwo = FindShortestPeriod(longBarcode);

        return (sumPartOne, partTwo);
    }

    private static int FindShortestPeriod(string input)
    {
        for (int period = 1; period < input.Length; period++)
        {
            if (IsValidPeriod(input, period))
                return period;
        }

        return input.Length;
    }

    private static bool IsValidPeriod(string input, int period)
    {
        char[] pattern = new char[period];

        for (int i = 0; i < input.Length; i++)
        {
            char current = input[i];

            if (current == '?')
                continue;

            int pos = i % period;

            if (pattern[pos] == '\0')
                pattern[pos] = current;
            else if (pattern[pos] != current)
                return false;
        }

        return true;
    }
}
