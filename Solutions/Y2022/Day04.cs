using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day04 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 4;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var count = 0;

        foreach (var line in lines)
        {
            var pairs = line.Split(',');
            var range1 = ParseRange(pairs[0]);
            var range2 = ParseRange(pairs[1]);

            if (IsFullyContained(range1, range2) || IsFullyContained(range2, range1))
                count++;
        }

        return count.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var count = 0;

        foreach (var line in lines)
        {
            var pairs = line.Split(',');
            var range1 = ParseRange(pairs[0]);
            var range2 = ParseRange(pairs[1]);

            if (HasOverlap(range1, range2))
                count++;
        }

        return count.ToString();
    }

    private static (int start, int end) ParseRange(string range)
    {
        var parts = range.Split('-');
        return (int.Parse(parts[0]), int.Parse(parts[1]));
    }

    private static bool IsFullyContained((int start, int end) range1, (int start, int end) range2)
    {
        return range1.start >= range2.start && range1.end <= range2.end;
    }

    private static bool HasOverlap((int start, int end) range1, (int start, int end) range2)
    {
        return range1.start <= range2.end && range2.start <= range1.end;
    }
}