using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day05 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 5;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var (stacks, moves) = ParseInput(lines);
        
        foreach (var (count, from, to) in moves)
        {
            for (int i = 0; i < count; i++)
            {
                if (stacks[from].Count > 0)
                {
                    var crate = stacks[from].Pop();
                    stacks[to].Push(crate);
                }
            }
        }

        return GetTopCrates(stacks);
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var (stacks, moves) = ParseInput(lines);
        
        foreach (var (count, from, to) in moves)
        {
            var tempStack = new Stack<char>();
            for (int i = 0; i < count; i++)
            {
                if (stacks[from].Count > 0)
                {
                    tempStack.Push(stacks[from].Pop());
                }
            }
            
            while (tempStack.Count > 0)
            {
                stacks[to].Push(tempStack.Pop());
            }
        }

        return GetTopCrates(stacks);
    }

    private (Dictionary<int, Stack<char>> stacks, List<(int count, int from, int to)> moves) ParseInput(string[] lines)
    {
        var stacks = new Dictionary<int, Stack<char>>();
        var moves = new List<(int count, int from, int to)>();
        var parsingStacks = true;

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                parsingStacks = false;
                continue;
            }

            if (parsingStacks)
            {
                if (line.Contains('['))
                {
                    ParseStackLine(line, stacks);
                }
            }
            else if (line.StartsWith("move"))
            {
                moves.Add(ParseMove(line));
            }
        }

        return (stacks, moves);
    }

    private void ParseStackLine(string line, Dictionary<int, Stack<char>> stacks)
    {
        for (int i = 1; i < line.Length; i += 4)
        {
            if (line[i] != ' ')
            {
                int stackNum = (i - 1) / 4 + 1;
                if (!stacks.ContainsKey(stackNum))
                {
                    stacks[stackNum] = new Stack<char>();
                }
            }
        }

        // Need to process in reverse to build stacks from bottom up
        var tempStacks = new Dictionary<int, List<char>>();
        for (int i = 1; i < line.Length; i += 4)
        {
            if (line[i] != ' ')
            {
                int stackNum = (i - 1) / 4 + 1;
                if (!tempStacks.ContainsKey(stackNum))
                {
                    tempStacks[stackNum] = new List<char>();
                }
                tempStacks[stackNum].Add(line[i]);
            }
        }

        foreach (var kvp in tempStacks)
        {
            if (!stacks.ContainsKey(kvp.Key))
            {
                stacks[kvp.Key] = new Stack<char>();
            }
            // Add to a temp list to reverse later
            if (!stacks[kvp.Key].Any())
            {
                stacks[kvp.Key] = new Stack<char>();
            }
        }
    }

    private (int count, int from, int to) ParseMove(string line)
    {
        var parts = line.Split(' ');
        var count = int.Parse(parts[1]);
        var from = int.Parse(parts[3]);
        var to = int.Parse(parts[5]);
        return (count, from, to);
    }

    private string GetTopCrates(Dictionary<int, Stack<char>> stacks)
    {
        var result = "";
        for (int i = 1; i <= stacks.Keys.Max(); i++)
        {
            if (stacks.ContainsKey(i) && stacks[i].Count > 0)
            {
                result += stacks[i].Peek();
            }
        }
        return result;
    }
}