namespace AdventOfCode2026.Challenges;

public static class Day9
{
    [Flags]
    private enum Direction
    {
        None = 0,
        Up = 1 << 0,
        Right = 1 << 1,
        Down = 1 << 2,
        Left = 1 << 3
    }

    private static readonly Dictionary<char, Direction> Traces = new()
    {
        ['|'] = Direction.Up | Direction.Down,
        ['-'] = Direction.Left | Direction.Right,
        ['F'] = Direction.Down | Direction.Right,
        ['7'] = Direction.Down | Direction.Left,
        ['L'] = Direction.Up | Direction.Right,
        ['J'] = Direction.Up | Direction.Left
    };

    private static readonly Direction[] AllTraces = Traces.Values.ToArray();

    private static readonly Dictionary<Direction, char> Symbols = Traces.ToDictionary(x => x.Value, x => x.Key);

    private static readonly (int Row, int Col, Direction Side, Direction Opposite)[] Neighbors =
    [
        (-1,  0, Direction.Up,    Direction.Down),
        ( 0,  1, Direction.Right, Direction.Left),
        ( 1,  0, Direction.Down,  Direction.Up),
        ( 0, -1, Direction.Left,  Direction.Right)
    ];

    public static (long PartOne, long PartTwo) Solve()
    {
        var grid = File.ReadAllLines("Challenges/input_day9.txt")
            .Select(line => line.ToCharArray())
            .ToArray();

        RepairGrid(grid);

        long partOne = CalculatePrintTime(grid);

        var domains = CreateDomains(grid);

        var solution = Search(domains) ?? throw new InvalidOperationException("No solution found.");

        long partTwo = CalculatePrintTime(ToGrid(solution));

        return (partOne, partTwo);
    }

    // part one
    private static void RepairGrid(char[][] grid)
    {
        bool changed;

        do
        {
            changed = false;

            for (int row = 0; row < grid.Length; row++)
            {
                for (int col = 0; col < grid[row].Length; col++)
                {
                    if (grid[row][col] != '.')
                        continue;

                    var candidates = AllTraces
                        .Where(trace => IsCompatible(grid, row, col, trace))
                        .ToArray();

                    if (candidates.Length != 1)
                        continue;

                    grid[row][col] = Symbols[candidates[0]];
                    changed = true;
                }
            }
        }
        while (changed);
    }

    private static bool IsCompatible(char[][] grid, int row, int col, Direction trace)
    {
        foreach (var (dr, dc, side, opposite) in Neighbors)
        {
            int nr = row + dr;
            int nc = col + dc;

            bool connected = HasDirection(trace, side);

            if (!IsInBounds(grid, nr, nc) || grid[nr][nc] == '#')
            {
                if (connected)
                    return false;

                continue;
            }

            char neighbor = grid[nr][nc];

            if (neighbor == '.')
                continue;

            if (connected != HasDirection(Traces[neighbor], opposite))
                return false;
        }

        return true;
    }

    // part two
    private static Direction[][][] CreateDomains(char[][] grid)
        => grid.Select(row => row.Select(symbol => symbol switch
        {
            '#' => new[] { Direction.None },
            '.' => AllTraces.ToArray(),
            _ => new[] { Traces[symbol] }
        }).ToArray()).ToArray();

    private static Direction[][][]? Search(Direction[][][] domains)
    {
        if (!Propagate(domains))
            return null;

        if (!IsConnectivityValid(domains))
            return null;

        var cell = FindBranchingCell(domains);

        if (cell is null)
            return domains;

        var (row, col) = cell.Value;

        foreach (var candidate in domains[row][col])
        {
            var next = CloneDomains(domains);

            next[row][col] = [candidate];

            var solution = Search(next);

            if (solution is not null)
                return solution;
        }

        return null;
    }

    private static bool Propagate(Direction[][][] domains)
    {
        bool changed;

        do
        {
            changed = false;

            for (int row = 0; row < domains.Length; row++)
            {
                for (int col = 0; col < domains[row].Length; col++)
                {
                    var current = domains[row][col];

                    var remaining = current
                        .Where(trace => HasSupport(domains, row, col, trace))
                        .ToArray();

                    if (remaining.Length == 0)
                        return false;

                    if (remaining.Length == current.Length)
                        continue;

                    domains[row][col] = remaining;
                    changed = true;
                }
            }
        }
        while (changed);

        return true;
    }

    private static bool HasSupport(Direction[][][] domains, int row, int col, Direction trace)
    {
        foreach (var (dr, dc, side, opposite) in Neighbors)
        {
            int nr = row + dr;
            int nc = col + dc;

            bool connected = HasDirection(trace, side);

            if (!IsInBounds(domains, nr, nc))
            {
                if (connected)
                    return false;

                continue;
            }

            bool supported = domains[nr][nc].Any(neighbor =>
                HasDirection(neighbor, opposite) == connected);

            if (!supported)
                return false;
        }

        return true;
    }

    private static (int Row, int Col)? FindBranchingCell(Direction[][][] domains)
    {
        (int Row, int Col)? best = null;
        int minCandidates = int.MaxValue;

        for (int row = 0; row < domains.Length; row++)
        {
            for (int col = 0; col < domains[row].Length; col++)
            {
                int count = domains[row][col].Length;

                if (count <= 1 || count >= minCandidates)
                    continue;

                minCandidates = count;
                best = (row, col);

                if (count == 2)
                    return best;
            }
        }

        return best;
    }

    private static bool IsConnectivityValid(Direction[][][] domains)
    {
        int total = 0;

        (int Row, int Col)? start = null;

        for (int row = 0; row < domains.Length; row++)
        {
            for (int col = 0; col < domains[row].Length; col++)
            {
                if (IsObstacle(domains[row][col]))
                    continue;

                total++;
                start ??= (row, col);
            }
        }

        if (start is null)
            return false;

        var visited = new HashSet<(int Row, int Col)>();
        var queue = new Queue<(int Row, int Col)>();

        visited.Add(start.Value);
        queue.Enqueue(start.Value);

        while (queue.TryDequeue(out var cell))
        {
            var (row, col) = cell;

            foreach (var (dr, dc, side, opposite) in Neighbors)
            {
                int nr = row + dr;
                int nc = col + dc;

                if (!IsInBounds(domains, nr, nc))
                    continue;

                bool canConnect =
                    domains[row][col].Any(d => HasDirection(d, side)) &&
                    domains[nr][nc].Any(d => HasDirection(d, opposite));

                if (!canConnect)
                    continue;

                if (visited.Add((nr, nc)))
                    queue.Enqueue((nr, nc));
            }
        }

        return visited.Count == total;
    }

    private static bool HasDirection(Direction trace, Direction side)
        => (trace & side) != 0;

    private static bool IsObstacle(Direction[] domain)
        => domain.Length == 1 && domain[0] == Direction.None;

    private static bool IsInBounds<T>(T[][] grid, int row, int col)
        => row >= 0 && row < grid.Length
        && col >= 0 && col < grid[row].Length;

    private static Direction[][][] CloneDomains(Direction[][][] domains)
        => domains.Select(row => row.ToArray()).ToArray();

    private static char[][] ToGrid(Direction[][][] domains)
        => domains.Select(row => row.Select(domain =>
            domain[0] == Direction.None
                ? '#'
                : Symbols[domain[0]]
        ).ToArray()).ToArray();

    private static long CalculatePrintTime(char[][] grid)
    {
        long total = 0;

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                total += GetBasePrintTime(grid[row][col])
                    * (1 + row + 1000L * col);
            }
        }

        return total;
    }

    private static int GetBasePrintTime(char trace) => trace switch
    {
        '|' => 2,
        '-' => 3,
        'F' => 5,
        '7' => 7,
        'L' => 11,
        'J' => 13,
        _ => 0
    };
}
