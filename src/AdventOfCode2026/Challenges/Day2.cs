namespace AdventOfCode2026.Challenges;

public static class Day2
{
    private const string Waypoints = "roygbv";
    private const string ReverseOrderWaypoints = "rvbgyo";

    public static (int Distance, int LongerDistance) Solve()
    {
        string robotProgram = File.ReadAllText("Challenges/input_day2.txt").Trim();

        int distance = CalculateDistance(robotProgram);

        int longerDistance = CalculateDistance(robotProgram
            .OrderBy(c => ReverseOrderWaypoints.IndexOf(c)));

        return (distance, longerDistance);
    }

    private static int CalculateDistance(IEnumerable<char> robotProgram)
    {
        int current = 0;
        int distance = 0;
        int length = Waypoints.Length;

        foreach (char waypoint in robotProgram)
        {
            int next = Waypoints.IndexOf(waypoint);

            if (next == -1)
                continue;

            distance += (length + next - current - 1) % length + 1;

            current = next;
        }

        return distance;
    }
}