using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day08 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 8;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var instructions = lines[0];
        var network = ParseNetwork(lines.Skip(2).ToArray());

        var current = "AAA";
        var steps = 0;
        var instructionIndex = 0;

        while (current != "ZZZ")
        {
            var direction = instructions[instructionIndex];
            current = direction == 'L' ? network[current].Left : network[current].Right;
            steps++;
            instructionIndex = (instructionIndex + 1) % instructions.Length;
        }

        return steps.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var instructions = lines[0];
        var network = ParseNetwork(lines.Skip(2).ToArray());

        var startNodes = network.Keys.Where(k => k.EndsWith('A')).ToList();
        var cycleLengths = new List<long>();

        foreach (var startNode in startNodes)
        {
            var current = startNode;
            var steps = 0L;
            var instructionIndex = 0;

            while (!current.EndsWith('Z'))
            {
                var direction = instructions[instructionIndex];
                current = direction == 'L' ? network[current].Left : network[current].Right;
                steps++;
                instructionIndex = (instructionIndex + 1) % instructions.Length;
            }

            cycleLengths.Add(steps);
        }

        return LCM(cycleLengths).ToString();
    }

    private class Node
    {
        public string Left { get; set; } = "";
        public string Right { get; set; } = "";
    }

    private Dictionary<string, Node> ParseNetwork(string[] lines)
    {
        var network = new Dictionary<string, Node>();

        foreach (var line in lines)
        {
            var parts = line.Split(" = ");
            var name = parts[0];
            var connections = parts[1].Trim('(', ')').Split(", ");
            
            network[name] = new Node
            {
                Left = connections[0],
                Right = connections[1]
            };
        }

        return network;
    }

    private long GCD(long a, long b)
    {
        while (b != 0)
        {
            long temp = b;
            b = a % b;
            a = temp;
        }
        return a;
    }

    private long LCM(long a, long b)
    {
        return (a * b) / GCD(a, b);
    }

    private long LCM(List<long> numbers)
    {
        return numbers.Aggregate(LCM);
    }
}