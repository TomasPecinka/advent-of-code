namespace AdventOfCode2026.Challenges;

public static class Day1
{
    public static (int MostCommonProduct, int LeastCommonProduct) Solve()
    {
        var frequencies = new Dictionary<int, int>(); // (ID, frequency) KV pair

        foreach (var line in File.ReadLines("Challenges/input_day1.txt"))
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            int id = int.Parse(line);
            frequencies[id] = frequencies.GetValueOrDefault(id) + 1;
        }

        // first puzzle
        var mostCommonProduct = frequencies
            .OrderByDescending(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, entry) => product * entry.Key);

        // second puzzle
        var leastCommonProduct = frequencies
            .OrderBy(x => x.Value)
            .Take(3)
            .Aggregate(1, (product, entry) => product * entry.Key);

        return (mostCommonProduct, leastCommonProduct);
    }
}
