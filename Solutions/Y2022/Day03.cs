using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day03 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 3;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var totalPriority = 0;

        foreach (var line in lines)
        {
            var mid = line.Length / 2;
            var compartment1 = line.Substring(0, mid);
            var compartment2 = line.Substring(mid);
            
            var common = compartment1.Intersect(compartment2).First();
            totalPriority += GetPriority(common);
        }

        return totalPriority.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var totalPriority = 0;

        for (int i = 0; i < lines.Length; i += 3)
        {
            var group = lines.Skip(i).Take(3).ToArray();
            var common = group[0].Intersect(group[1]).Intersect(group[2]).First();
            totalPriority += GetPriority(common);
        }

        return totalPriority.ToString();
    }

    private static int GetPriority(char item)
    {
        if (char.IsLower(item))
            return item - 'a' + 1;
        else
            return item - 'A' + 27;
    }
}