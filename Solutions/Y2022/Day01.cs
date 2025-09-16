using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day01 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 1;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var groups = ParseElfGroups(lines);
        var maxCalories = groups.Max();
        return maxCalories.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var groups = ParseElfGroups(lines);
        var top3Total = groups.OrderByDescending(x => x).Take(3).Sum();
        return top3Total.ToString();
    }

    private List<int> ParseElfGroups(string[] lines)
    {
        var elfGroups = new List<int>();
        var currentElfTotal = 0;

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                elfGroups.Add(currentElfTotal);
                currentElfTotal = 0;
            }
            else
            {
                currentElfTotal += int.Parse(line);
            }
        }

        // Add the last elf's total if the file doesn't end with an empty line
        if (currentElfTotal > 0)
        {
            elfGroups.Add(currentElfTotal);
        }

        return elfGroups;
    }
}