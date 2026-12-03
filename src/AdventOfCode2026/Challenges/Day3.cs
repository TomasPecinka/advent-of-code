namespace AdventOfCode2026.Challenges;


public static class Day3
{
    private const char Tree = '#';

    public static (int AxisAlignedCount, int TotalCount) Solve()
    {
        string[] grid = File.ReadAllLines("Challenges/input_day3.txt");

        int height = grid.Length;
        int width = grid[0].Length;

        var trees = new List<GridPoint>();

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                if (grid[row][col] == Tree)
                    trees.Add(new GridPoint(row, col));
            }
        }

        int axisAlignedCount = 0;
        int totalCount = 0;

        foreach (var a in trees)
        {
            foreach (var b in trees)
            {
                int dx = b.Col - a.Col;
                int dy = b.Row - a.Row;

                if (dx <= 0 || dy < 0)
                    continue;

                var c = new GridPoint(b.Row + dx, b.Col - dy);
                var d = new GridPoint(a.Row + dx, a.Col - dy);

                if (!IsTree(grid, c) || !IsTree(grid, d))
                    continue;

                totalCount++;

                if (dy == 0)
                    axisAlignedCount++;
            }
        }

        return (axisAlignedCount, totalCount);
    }

    private static bool IsTree(string[] grid, GridPoint point)
    {
        return point.Row >= 0 &&
               point.Row < grid.Length &&
               point.Col >= 0 &&
               point.Col < grid[point.Row].Length &&
               grid[point.Row][point.Col] == Tree;
    }
}

public readonly record struct GridPoint(int Row, int Col);