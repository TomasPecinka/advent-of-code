namespace AdventOfCode2026.Challenges;

public static class Day8
{
    private const long PartTwoOffset = 100_000_000_000_000;

    public static (string PartOne, string PartTwo) Solve()
    {
        var (seed, passwordStart, passwordLength) = ParseInput();

        string partOne = GetPassword(seed, passwordStart, passwordLength);

        string partTwo = GetPassword(seed, passwordStart + PartTwoOffset, passwordLength);

        return (partOne, partTwo);
    }

    private static (string Seed, int PasswordStart, int PasswordLength) ParseInput()
    {
        var lines = File.ReadAllLines("Challenges/input_day8.txt")
            .Select(line => line.Split(':', StringSplitOptions.TrimEntries))
            .ToArray();

        return lines switch
        {
            [
                ["Seed", var seed],
                ["Password start", var start],
                ["Password length", var length]
            ] => (seed, int.Parse(start), int.Parse(length)),

            _ => throw new FormatException("Invalid puzzle input.")
        };
    }

    private static string GetPassword(string seed, long start, int length)
    {
        var password = new char[length];

        for (int i = 0; i < length; i++)
        {
            password[i] = GetCharacterAt(seed, start - 1 + i);
        }

        return new string(password);
    }

    private static char GetCharacterAt(string seed, long index)
    {
        while (index >= seed.Length)
        {
            long step = (long)Math.Ceiling((Math.Sqrt(1 + 8.0 * (index + 1 - seed.Length)) - 1) / 2);

            long previousLength = seed.Length + step * (step - 1) / 2;

            long offset = index - previousLength;

            index = 2 * step - 2 - offset;
        }

        return seed[(int)index];
    }
}
