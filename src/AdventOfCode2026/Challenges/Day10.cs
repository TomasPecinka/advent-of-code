namespace AdventOfCode2026.Challenges;

public static class Day10
{
    private const int MaxPatternStates = 1_000_000;

    private static readonly (int Row, int Col)[] Directions =
    [
        (-1, 0),
        (1, 0),
        (0, -1),
        (0, 1)
    ];

    public static (long PartOne, long PartTwo) Solve()
    {
        string input = File.ReadAllText("Challenges/input_day10.txt")
            .ReplaceLineEndings("\n")
            .Trim();

        var regions = input.Split("\n\n", StringSplitOptions.RemoveEmptyEntries);

        long partOne = 1;
        long partTwo = 1;

        foreach (string region in regions)
        {
            string[] grid = region.Split('\n');

            var robots = ParseRobotMazes(grid);

            partOne *= CalculateMinimumInstructions(robots);
            partTwo *= CalculateMinimumBroadcastInstructions(robots);
        }

        return (partOne, partTwo);
    }

    // part one

    private static long CalculateMinimumInstructions(RobotMaze[] robots)
    {
        long result = 0;

        foreach (var robot in robots)
            result += robot.Distances[robot.Start];

        return result;
    }

    // part two

    private static int CalculateMinimumBroadcastInstructions(RobotMaze[] robots)
    {
        var patterns = BuildPatterns(robots);

        string initialState = new(robots.Select(robot => (char)robot.Start).ToArray());

        string targetState = new(robots.Select(robot => (char)robot.Target).ToArray());

        int initialHeuristic = GetHeuristic(initialState, patterns);

        if (initialHeuristic == int.MaxValue)
            throw new InvalidOperationException("No solution found.");

        // complete pattern already contains the exact solution
        if (patterns.Any(p => p.RobotIndices.Length == robots.Length))
            return initialHeuristic;

        var queue = new PriorityQueue<(string State, int Cost), (int F, int H)>();

        var distances = new Dictionary<string, int>
        {
            [initialState] = 0
        };

        queue.Enqueue((initialState, 0), (initialHeuristic, initialHeuristic));

        while (queue.TryDequeue(out var current, out _))
        {
            var (state, cost) = current;

            if (distances[state] != cost)
                continue;

            if (state == targetState)
                return cost;

            for (int direction = 0; direction < Directions.Length; direction++)
            {
                string nextState = Broadcast(state, robots, direction);

                int nextCost = cost + 1;

                if (distances.TryGetValue(nextState, out int knownCost) && knownCost <= nextCost)
                    continue;

                int heuristic = GetHeuristic(nextState, patterns);

                if (heuristic == int.MaxValue)
                    continue;

                distances[nextState] = nextCost;

                queue.Enqueue((nextState, nextCost), (nextCost + heuristic, heuristic));
            }
        }

        throw new InvalidOperationException("No solution found.");
    }

    private static string Broadcast(
        string state,
        RobotMaze[] robots,
        int direction)
    {
        return string.Create(
            robots.Length,
            (State: state, Robots: robots, Direction: direction),
            static (span, context) =>
            {
                for (int i = 0; i < span.Length; i++)
                {
                    span[i] = (char)context.Robots[i].Transitions[
                        context.State[i],
                        context.Direction];
                }
            });
    }

    private static int GetHeuristic(
        string state,
        PatternDatabase[] patterns)
    {
        int maxDistance = 0;

        foreach (var pattern in patterns)
        {
            int distance = pattern.GetDistance(state);

            if (distance == -1)
                return int.MaxValue;

            maxDistance = Math.Max(maxDistance, distance);
        }

        return maxDistance;
    }

    // Maze parsing

    private static RobotMaze[] ParseRobotMazes(string[] grid)
    {
        var robots = new List<RobotMaze>();
        var visited = new HashSet<Point>();

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col] != '@')
                    continue;

                var start = new Point(row, col);

                if (visited.Contains(start))
                {
                    throw new InvalidOperationException(
                        "Multiple robots in one maze.");
                }

                robots.Add(BuildMaze(grid, start, visited));
            }
        }

        return robots.ToArray();
    }

    private static RobotMaze BuildMaze(
        string[] grid,
        Point start,
        HashSet<Point> visited)
    {
        var positions = new List<Point> { start };

        var indices = new Dictionary<Point, int>
        {
            [start] = 0
        };

        var queue = new Queue<Point>();

        queue.Enqueue(start);
        visited.Add(start);

        int target = -1;

        while (queue.TryDequeue(out var current))
        {
            if (grid[current.Row][current.Col] == 'S')
            {
                if (target != -1)
                {
                    throw new InvalidOperationException(
                        "Multiple shelters in one maze.");
                }

                target = indices[current];
            }

            foreach (var (dr, dc) in Directions)
            {
                var next = new Point(
                    current.Row + dr,
                    current.Col + dc);

                if (!IsWalkable(grid, next))
                    continue;

                if (!indices.TryAdd(next, positions.Count))
                    continue;

                positions.Add(next);
                visited.Add(next);
                queue.Enqueue(next);
            }
        }

        if (target == -1)
            throw new InvalidOperationException("Shelter not found.");

        if (positions.Count > char.MaxValue + 1)
            throw new InvalidOperationException("Maze is too large.");

        int count = positions.Count;

        var transitions = new int[count, Directions.Length];
        var predecessors = new List<int>[count, Directions.Length];

        for (int i = 0; i < count; i++)
        {
            for (int d = 0; d < Directions.Length; d++)
                predecessors[i, d] = [];
        }

        for (int i = 0; i < count; i++)
        {
            Point position = positions[i];

            for (int d = 0; d < Directions.Length; d++)
            {
                var (dr, dc) = Directions[d];

                var nextPoint = new Point(
                    position.Row + dr,
                    position.Col + dc);

                int next = indices.TryGetValue(nextPoint, out int index)
                    ? index
                    : i;

                transitions[i, d] = next;
                predecessors[next, d].Add(i);
            }
        }

        int[] distances = CalculateDistances(predecessors, target);

        return new RobotMaze(
            Start: 0,
            Target: target,
            Transitions: transitions,
            Predecessors: predecessors,
            Distances: distances);
    }

    private static bool IsWalkable(string[] grid, Point point)
    {
        return point.Row >= 0 &&
               point.Row < grid.Length &&
               point.Col >= 0 &&
               point.Col < grid[point.Row].Length &&
               grid[point.Row][point.Col] != '#';
    }

    // Single-robot reverse BFS

    private static int[] CalculateDistances(
        List<int>[,] predecessors,
        int target)
    {
        int count = predecessors.GetLength(0);

        var distances = new int[count];

        Array.Fill(distances, -1);

        var queue = new Queue<int>();

        distances[target] = 0;
        queue.Enqueue(target);

        while (queue.TryDequeue(out int current))
        {
            for (int d = 0; d < Directions.Length; d++)
            {
                foreach (int previous in predecessors[current, d])
                {
                    if (distances[previous] != -1)
                        continue;

                    distances[previous] = distances[current] + 1;
                    queue.Enqueue(previous);
                }
            }
        }

        return distances;
    }


    private static PatternDatabase[] BuildPatterns(RobotMaze[] robots)
    {
        var patterns = new List<PatternDatabase>();

        for (int i = 0; i < robots.Length; i++)
        {
            patterns.Add(new PatternDatabase([i], [robots[i].PositionCount], robots[i].Distances));

            for (int j = i + 1; j < robots.Length; j++)
            {
                long pairSize = (long)robots[i].PositionCount * robots[j].PositionCount;

                if (pairSize <= MaxPatternStates)
                    patterns.Add(BuildPattern(robots, [i, j]));

                if (robots.Length > 6)
                    continue;

                for (int k = j + 1; k < robots.Length; k++)
                {
                    long tripleSize = pairSize * robots[k].PositionCount;

                    if (tripleSize <= MaxPatternStates)
                        patterns.Add(BuildPattern(robots, [i, j, k]));
                }
            }
        }

        return patterns.ToArray();
    }

    private static PatternDatabase BuildPattern(RobotMaze[] robots, int[] robotIndices)
    {
        var selected = robotIndices
            .Select(index => robots[index])
            .ToArray();

        var sizes = selected
            .Select(robot => robot.PositionCount)
            .ToArray();

        int stateCount = sizes.Aggregate(1, (a, b) => checked(a * b));

        var distances = new int[stateCount];

        Array.Fill(distances, -1);

        var queue = new Queue<int>();
        var positions = new int[selected.Length];

        int target = 0;

        for (int i = 0; i < selected.Length; i++)
            target = target * sizes[i] + selected[i].Target;

        distances[target] = 0;
        queue.Enqueue(target);

        while (queue.TryDequeue(out int current))
        {
            int encoded = current;

            for (int i = positions.Length - 1; i >= 0; i--)
            {
                positions[i] = encoded % sizes[i];
                encoded /= sizes[i];
            }

            for (int direction = 0; direction < Directions.Length; direction++)
            {
                VisitPredecessors(robotIndex: 0, encodedState: 0, direction: direction, distance: distances[current] + 1);
            }
        }

        return new PatternDatabase(robotIndices, sizes, distances);

        void VisitPredecessors(int robotIndex, int encodedState, int direction, int distance)
        {
            if (robotIndex == selected.Length)
            {
                if (distances[encodedState] != -1)
                    return;

                distances[encodedState] = distance;
                queue.Enqueue(encodedState);

                return;
            }

            foreach (int previous in selected[robotIndex].Predecessors[positions[robotIndex], direction])
            {
                VisitPredecessors(robotIndex + 1, encodedState * sizes[robotIndex] + previous, direction, distance);
            }
        }
    }


    private readonly record struct Point(int Row, int Col);

    private sealed record RobotMaze(int Start, int Target, int[,] Transitions, List<int>[,] Predecessors, int[] Distances)
    {
        public int PositionCount => Transitions.GetLength(0);
    }

    private sealed record PatternDatabase(int[] RobotIndices, int[] Sizes, int[] Distances)
    {
        public int GetDistance(string state)
        {
            int index = 0;

            for (int i = 0; i < RobotIndices.Length; i++)
                index = index * Sizes[i] + state[RobotIndices[i]];

            return Distances[index];
        }
    }
}