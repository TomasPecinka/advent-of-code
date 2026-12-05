namespace AdventOfCode2026.Challenges;

public static class Day5
{
    public static (long PartOne, long PartTwo) Solve()
    {
        var buttons = File.ReadAllText("Challenges/input_day5.txt")
            .Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries)
            .Select(ParseButton)
            .ToArray();

        long partOne = SumReachableValues(buttons, maxPresses: 3);

        long partTwo = SumReachableValues(buttons, maxValue: 9999);

        return (partOne, partTwo);
    }

    private static long SumReachableValues(Func<long, long>[] buttons, int maxPresses = int.MaxValue, long maxValue = long.MaxValue)
    {
        HashSet<long> visited = [0];

        Queue<(long Value, int Presses)> queue = new();
        queue.Enqueue((0, 0));

        while (queue.Count > 0)
        {
            var (value, presses) = queue.Dequeue();

            if (presses == maxPresses)
                continue;

            foreach (var button in buttons)
            {
                long next = button(value);

                if (next > maxValue)
                    continue;

                if (visited.Add(next))
                    queue.Enqueue((next, presses + 1));
            }
        }

        return visited.Sum();
    }

    private static Func<long, long> ParseButton(string button)
    {
        button = button.Trim('[', ']');

        if (button.Contains("->"))
        {
            var parts = button.Split("->");

            return x => long.Parse(x.ToString().Replace(parts[0], parts[1]));
        }

        return button switch
        {
            "oct" => x => long.Parse(Convert.ToString(x, 8)),
            "bksp" => x => x / 10,
            ['*', .. var number] => CreateMultiply(long.Parse(number)),
            ['/', .. var number] => CreateDivide(long.Parse(number)),
            _ => CreateAppend(button)
        };
    }

    private static Func<long, long> CreateMultiply(long number)
        => x => x * number;

    private static Func<long, long> CreateDivide(long number)
        => x => x / number;

    private static Func<long, long> CreateAppend(string number)
        => x => long.Parse(x.ToString() + number);
}
