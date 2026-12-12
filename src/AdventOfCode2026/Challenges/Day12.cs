namespace AdventOfCode2026.Challenges;

public static class Day12
{
    private const int Expansions = 8;
    private const long Infinity = long.MaxValue;

    private const int North = 0;
    private const int East = 1;
    private const int South = 2;
    private const int West = 3;

    private static readonly (int Row, int Col)[] Directions =
    [
        (-1, 0),
        (0, 1),
        (1, 0),
        (0, -1)
    ];

    public static long Solve()
    {
        var rooms = ParseRooms("Challenges/input_day12.txt");

        var distances = rooms.ToDictionary(x => x.Key, x => CalculateMundaneDistances(x.Value.Mundane));

        for (int level = 0; level <= Expansions; level++)
        {
            distances = rooms.ToDictionary(
                x => x.Key,
                x => CalculateRecursiveDistances(
                    x.Value.Recursive,
                    distances));
        }

        return distances['T'][West, East];
    }

    private static Dictionary<char, Room> ParseRooms(string path)
    {
        var lines = File.ReadLines(path)
            .Select(line => line.Trim())
            .Where(line => line.Length > 0 && line != "```")
            .ToArray();

        var rooms = new Dictionary<char, Room>();

        int index = 0;

        while (index < lines.Length)
        {
            char name = lines[index++][6];

            int size = lines[index].Length;

            var recursive = lines[index..(index + size)];
            index += size;

            var mundane = lines[index..(index + size)];
            index += size;

            rooms.Add(name, new Room(recursive, mundane));
        }

        return rooms;
    }

    private static long[,] CalculateMundaneDistances(string[] grid)
    {
        var doors = GetDoorPositions(grid.Length);
        var distances = new long[4, 4];

        for (int from = 0; from < 4; from++)
        {
            var reachable = BFS(grid, doors[from]);

            for (int to = 0; to < 4; to++)
            {
                distances[from, to] =
                    reachable.TryGetValue(doors[to], out int distance)
                        ? distance
                        : Infinity;
            }
        }

        return distances;
    }

    private static Dictionary<(int Row, int Col), int> BFS(string[] grid, (int Row, int Col) start)
    {
        int size = grid.Length;

        var distances = new Dictionary<(int Row, int Col), int>
        {
            [start] = 0
        };

        var queue = new Queue<(int Row, int Col)>();
        queue.Enqueue(start);

        while (queue.TryDequeue(out var current))
        {
            int distance = distances[current];

            foreach (var direction in Directions)
            {
                var next = (Row: current.Row + direction.Row, Col: current.Col + direction.Col);

                if (!IsInside(next.Row, next.Col, size))
                    continue;

                if (grid[next.Row][next.Col] == '#')
                    continue;

                if (!distances.TryAdd(next, distance + 1))
                    continue;

                queue.Enqueue(next);
            }
        }

        return distances;
    }

    private static long[,] CalculateRecursiveDistances(string[] layout, Dictionary<char, long[,]> previousDistances)
    {
        int size = layout.Length;

        var graph = BuildGraph(layout, previousDistances);

        var doors = GetDoorPositions(size);

        var outerDoorNodes = Enumerable.Range(0, 4)
            .Select(direction => GetNodeId(
                doors[direction].Row,
                doors[direction].Col,
                direction,
                size))
            .ToArray();

        var distances = new long[4, 4];

        for (int from = 0; from < 4; from++)
        {
            var shortestPaths = Dijkstra(graph, outerDoorNodes[from]);

            for (int to = 0; to < 4; to++)
            {
                distances[from, to] = shortestPaths[outerDoorNodes[to]];
            }
        }

        return distances;
    }

    private static List<Edge>[] BuildGraph(string[] layout, Dictionary<char, long[,]> previousDistances)
    {
        int size = layout.Length;

        int nodeCount = size * size * 4;

        var graph = Enumerable.Range(0, nodeCount)
            .Select(_ => new List<Edge>())
            .ToArray();

        for (int row = 0; row < size; row++)
        {
            for (int col = 0; col < size; col++)
            {
                char roomName = layout[row][col];

                var roomDistances = previousDistances[roomName];

                for (int from = 0; from < 4; from++)
                {
                    int source = GetNodeId(row, col, from, size);

                    for (int to = 0; to < 4; to++)
                    {
                        if (from == to)
                            continue;

                        long cost = roomDistances[from, to];

                        if (cost == Infinity)
                            continue;

                        int target = GetNodeId(row, col, to, size);

                        graph[source].Add(new Edge(target, cost));
                    }

                    int nextRow = row + Directions[from].Row;
                    int nextCol = col + Directions[from].Col;

                    if (!IsInside(nextRow, nextCol, size))
                        continue;

                    int oppositeDoor = (from + 2) % 4;

                    int neighbor = GetNodeId(nextRow, nextCol, oppositeDoor, size);

                    graph[source].Add(new Edge(neighbor, 1));
                }
            }
        }

        return graph;
    }

    private static long[] Dijkstra(List<Edge>[] graph, int start)
    {
        var distances = new long[graph.Length];
        Array.Fill(distances, Infinity);

        distances[start] = 0;

        var queue = new PriorityQueue<int, long>();
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out int current, out long distance))
        {
            if (distance != distances[current])
                continue;

            foreach (var edge in graph[current])
            {
                long nextDistance = distance + edge.Cost;

                if (nextDistance >= distances[edge.Target])
                    continue;

                distances[edge.Target] = nextDistance;

                queue.Enqueue(edge.Target, nextDistance);
            }
        }

        return distances;
    }

    private static (int Row, int Col)[] GetDoorPositions(int size)
    {
        int middle = size / 2;

        return
        [
            (0, middle),         // N
            (middle, size - 1),  // E
            (size - 1, middle),  // S
            (middle, 0)          // W
        ];
    }

    private static int GetNodeId(int row, int col, int direction, int size)
    {
        return (row * size + col) * 4 + direction;
    }

    private static bool IsInside(int row, int col, int size)
    {
        return row >= 0 && row < size &&
               col >= 0 && col < size;
    }

    private sealed record Room(string[] Recursive, string[] Mundane);

    private readonly record struct Edge(int Target, long Cost);
}