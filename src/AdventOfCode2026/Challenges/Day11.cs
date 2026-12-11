namespace AdventOfCode2026.Challenges;

public static class Day11
{
    private const long ItemNumber = 2026;

    public static (long PartOne, long PartTwo) Solve()
    {
        var instructions = File.ReadLines("Challenges/input_day11.txt")
            .Select(ParseInstruction)
            .ToArray();

        // part one
        long acc = ItemNumber;

        foreach (var instruction in instructions)
        {
            if (instruction.ShouldExecute(acc))
                acc = instruction.Execute(acc);
        }

        // part two
        Node? candidates = new Node(ItemNumber, ItemNumber, 1);

        foreach (var instruction in instructions.Reverse())
        {
            var inverse = Transform(candidates, instruction.Sign, -instruction.Sign * instruction.Operand);

            candidates = instruction.Comparison switch
            {
                '<' => Join(
                    Keep(inverse, instruction.Threshold - 1, true),
                    Keep(candidates, instruction.Threshold, false)),

                '>' => Join(
                    Keep(candidates, instruction.Threshold, true),
                    Keep(inverse, instruction.Threshold + 1, false)),

                _ => inverse
            };
        }

        return (acc, candidates?.Count ?? 0);
    }

    private static Instruction ParseInstruction(string line)
    {
        var tokens = line.Split([' ', '='], StringSplitOptions.RemoveEmptyEntries);

        var (sign, operand) = tokens switch
        {
            ["acc", "acc", "+", var x, ..] => (1, long.Parse(x)),
            ["acc", var x, "-", "acc", ..] => (-1, long.Parse(x)),
            _ => throw new FormatException(line)
        };

        var (comparison, threshold) = tokens switch
        {
            [.., "if", "acc", "<", var y] => ('<', long.Parse(y)),
            [.., "if", "acc", ">", var y] => ('>', long.Parse(y)),
            _ => ('\0', 0L)
        };

        return new Instruction(sign, operand, comparison, threshold);
    }

    private static Node? Transform(Node? node, int sign, long offset)
    {
        if (node is null)
            return null;

        if (sign == 1 && offset == 0)
            return node;

        return node with
        {
            Min = sign == 1 ? node.Min + offset : offset - node.Max,

            Max = sign == 1 ? node.Max + offset : offset - node.Min,

            Sign = sign * node.Sign,
            Offset = sign * node.Offset + offset
        };
    }

    private static Node? Join(Node? left, Node? right)
    {
        if (left is null)
            return right;

        if (right is null)
            return left;

        return new Node(Min: left.Min, Max: right.Max, Count: left.Count + right.Count, Left: left, Right: right);
    }

    private static Node? Keep(Node? node, long threshold, bool keepBelow)
    {
        if (node is null)
            return null;

        if (keepBelow ? node.Max <= threshold : node.Min >= threshold)
        {
            return node;
        }

        if (keepBelow ? node.Min > threshold : node.Max < threshold)
        {
            return null;
        }

        var left = Transform(node.Sign == 1 ? node.Left : node.Right, node.Sign, node.Offset);

        var right = Transform(node.Sign == 1 ? node.Right : node.Left, node.Sign, node.Offset);

        return Join(Keep(left, threshold, keepBelow), Keep(right, threshold, keepBelow));
    }

    private sealed record Node(long Min, long Max, long Count, Node? Left = null, Node? Right = null, int Sign = 1, long Offset = 0);

    private readonly record struct Instruction(int Sign, long Operand, char Comparison, long Threshold)
    {
        public bool ShouldExecute(long acc) => Comparison switch
        {
            '<' => acc < Threshold,
            '>' => acc > Threshold,
            _ => true
        };

        public long Execute(long acc) => Sign * acc + Operand;
    }
}