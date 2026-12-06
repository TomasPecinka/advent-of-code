namespace AdventOfCode2026.Challenges;

public static class Day6
{
    public static (int PartOne, string PartTwo) Solve()
    {
        var lines = File.ReadLines("Challenges/input_day6.txt");

        var graph = BuildGraph(lines);

        int partOne = FindCenter(graph);

        Point point = FindLightCoordinates(graph, 2026);

        return (partOne, $"({point.X},{point.Y})");
    }

    private static Dictionary<int, HashSet<int>> BuildGraph(IEnumerable<string> lines)
    {
        var graph = new Dictionary<int, HashSet<int>>();

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
                continue;

            string[] parts = line.Split('-');

            int node = int.Parse(parts[0]);

            foreach (string value in parts[1].Split(','))
            {
                int neighbor = int.Parse(value);

                AddEdge(node, neighbor);
                AddEdge(neighbor, node);
            }
        }

        return graph;

        void AddEdge(int from, int to)
        {
            if (!graph.TryGetValue(from, out var neighbors))
            {
                neighbors = new HashSet<int>();
                graph[from] = neighbors;
            }

            neighbors.Add(to);
        }
    }

    private static int FindCenter(Dictionary<int, HashSet<int>> graph)
    {
        var queue = new Queue<int>();
        var visited = new HashSet<int>();

        foreach (var (node, neighbors) in graph)
        {
            if (neighbors.Count < 4)
            {
                queue.Enqueue(node);
                visited.Add(node);
            }
        }

        int lastNode = -1;

        while (queue.TryDequeue(out int current))
        {
            lastNode = current;

            foreach (int neighbor in graph[current])
            {
                if (visited.Add(neighbor))
                    queue.Enqueue(neighbor);
            }
        }

        return lastNode;
    }

    private static Point FindLightCoordinates(Dictionary<int, HashSet<int>> graph, int lightId)
    {
        var corners = graph
            .Where(pair => pair.Value.Count == 2)
            .Select(pair => pair.Key)
            .ToArray();

        int cornerA = corners[0];

        var distancesA = GetDistances(graph, cornerA);

        int cornerB = corners
            .Where(corner => corner != cornerA)
            .MinBy(corner => distancesA[corner]);

        var distancesB = GetDistances(graph, cornerB);

        int side = distancesA[cornerB];

        return Transform(
            GetPosition(1),
            GetPosition(2),
            GetPosition(3),
            new Point(47, 30),
            new Point(29, 59),
            new Point(56, 35),
            GetPosition(lightId));

        Point GetPosition(int id)
        {
            int x = (distancesA[id] - distancesB[id] + side) / 2;
            int y = distancesA[id] - x;

            return new Point(x, y);
        }
    }

    private static Dictionary<int, int> GetDistances(Dictionary<int, HashSet<int>> graph, int start)
    {
        var distances = new Dictionary<int, int>
        {
            [start] = 0
        };

        var queue = new Queue<int>();
        queue.Enqueue(start);

        while (queue.TryDequeue(out int current))
        {
            foreach (int neighbor in graph[current])
            {
                if (distances.TryAdd(neighbor, distances[current] + 1))
                    queue.Enqueue(neighbor);
            }
        }

        return distances;
    }

    private static Point Transform(Point a, Point b, Point c, Point targetA, Point targetB, Point targetC, Point p)
    {
        long ux = b.X - a.X;
        long uy = b.Y - a.Y;

        long vx = c.X - a.X;
        long vy = c.Y - a.Y;

        long px = p.X - a.X;
        long py = p.Y - a.Y;

        long determinant = ux * vy - uy * vx;

        long alpha = px * vy - py * vx;
        long beta = ux * py - uy * px;

        long x = targetA.X +
            (alpha * (targetB.X - targetA.X) +
             beta * (targetC.X - targetA.X)) / determinant;

        long y = targetA.Y +
            (alpha * (targetB.Y - targetA.Y) +
             beta * (targetC.Y - targetA.Y)) / determinant;

        return new Point(x, y);
    }

    private readonly record struct Point(long X, long Y);
}