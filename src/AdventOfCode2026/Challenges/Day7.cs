namespace AdventOfCode2026.Challenges;

public static class Day7
{
    private const string Target = "SHOVEL";

    public static (string ShovelLocation, string XLocation) Solve()
    {
        var coordinates = new Dictionary<string, Point>();

        var instructions = File.ReadLines("Challenges/input_day7.txt")
            .Where(line => !string.IsNullOrWhiteSpace(line))
            .Select(line => line.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries))
            .ToArray();

        // part one
        while (!coordinates.ContainsKey(Target))
        {
            int previousCount = coordinates.Count;

            foreach (var instruction in instructions)
                TryResolve(instruction, coordinates);

            if (coordinates.Count == previousCount)
                throw new InvalidOperationException($"Cannot resolve {Target}.");
        }

        var shovel = coordinates[Target];

        // part two
        var (x, y) = SolvePartTwo(instructions);

        return ($"({shovel.X},{shovel.Y})", $"({x},{y})");
    }

    private static void TryResolve(string[] instruction, Dictionary<string, Point> coordinates)
    {
        string name = instruction[0];

        if (coordinates.ContainsKey(name))
            return;

        switch (instruction)
        {
            case [_, "is", "at", var x, var y]:
                coordinates[name] = new Point(long.Parse(x), long.Parse(y));
                break;

            case [_, "is", var dx, var dy, "from", var reference]
                when coordinates.TryGetValue(reference, out var origin):

                coordinates[name] = new Point(origin.X + long.Parse(dx), origin.Y + long.Parse(dy));
                break;

            case [_, "is", "between", var a, "and", var b]
                when coordinates.TryGetValue(a, out var first) && coordinates.TryGetValue(b, out var second):

                coordinates[name] = new Point((first.X + second.X) / 2, (first.Y + second.Y) / 2);
                break;
        }
    }

    private static (int X, int Y) SolvePartTwo(string[][] instructions)
    {
        var indices = instructions
            .SelectMany(instruction => instruction)
            .Where(token => token.All(char.IsUpper))
            .Distinct()
            .Select((name, index) => (name, index))
            .ToDictionary(p => p.name, p => p.index);

        int rows = instructions.Length;
        int cols = indices.Count;

        double[,] matrix = new double[rows, cols + 2];

        for (int i = 0; i < rows; i++)
        {
            var instruction = instructions[i];
            int a = indices[instruction[0]];

            switch (instruction[2])
            {
                case "at":
                    matrix[i, a] += 1;
                    matrix[i, cols] = int.Parse(instruction[3]);
                    matrix[i, cols + 1] = int.Parse(instruction[4]);
                    break;

                case "between":
                    matrix[i, a] += 2;
                    matrix[i, indices[instruction[3]]] -= 1;
                    matrix[i, indices[instruction[5]]] -= 1;
                    break;

                default:
                    matrix[i, a] += 1;
                    matrix[i, indices[instruction[5]]] -= 1;
                    matrix[i, cols] = int.Parse(instruction[2]);
                    matrix[i, cols + 1] = int.Parse(instruction[3]);
                    break;
            }
        }

        GaussElimination(matrix, rows, cols);

        int target = indices["X"];

        for (int i = 0; i < rows; i++)
        {
            if (Math.Abs(matrix[i, target] - 1) > 1e-9)
                continue;

            bool isSolved = true;

            for (int j = 0; j < cols; j++)
            {
                if (j != target && Math.Abs(matrix[i, j]) > 1e-9)
                    isSolved = false;
            }

            if (isSolved)
            {
                return ((int)Math.Round(matrix[i, cols]), (int)Math.Round(matrix[i, cols + 1]));
            }
        }

        throw new InvalidOperationException("X could not be resolved.");
    }

    private static void GaussElimination(double[,] matrix, int rows, int cols)
    {
        const double epsilon = 1e-9;

        int row = 0;

        for (int col = 0; col < cols && row < rows; col++)
        {
            // find pivot
            int pivot = row;

            for (int i = row + 1; i < rows; i++)
                if (Math.Abs(matrix[i, col]) > Math.Abs(matrix[pivot, col]))
                    pivot = i;

            if (Math.Abs(matrix[pivot, col]) < epsilon)
                continue;

            // swap rows
            for (int j = 0; j < cols + 2; j++)
                (matrix[row, j], matrix[pivot, j]) =
                    (matrix[pivot, j], matrix[row, j]);

            // normalize pivot row
            double divisor = matrix[row, col];

            for (int j = col; j < cols + 2; j++)
                matrix[row, j] /= divisor;

            // eliminate variable from other rows
            for (int i = 0; i < rows; i++)
            {
                if (i == row)
                    continue;

                double factor = matrix[i, col];

                if (Math.Abs(factor) < epsilon)
                    continue;

                for (int j = col; j < cols + 2; j++)
                    matrix[i, j] -= factor * matrix[row, j];
            }

            row++;
        }
    }

    private readonly record struct Point(long X, long Y);
}
