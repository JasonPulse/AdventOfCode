using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day06 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 6;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var times = ParseNumbers(lines[0]);
        var distances = ParseNumbers(lines[1]);

        int result = 1;
        for (int i = 0; i < times.Count; i++)
        {
            var waysToWin = CountWaysToWin(times[i], distances[i]);
            result *= waysToWin;
        }

        return result.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var time = ParseSingleNumber(lines[0]);
        var distance = ParseSingleNumber(lines[1]);

        var waysToWin = CountWaysToWin(time, distance);
        return waysToWin.ToString();
    }

    private List<long> ParseNumbers(string line)
    {
        return line.Split(':')[1].Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse).ToList();
    }

    private long ParseSingleNumber(string line)
    {
        var numberStr = line.Split(':')[1].Replace(" ", "");
        return long.Parse(numberStr);
    }

    private int CountWaysToWin(long time, long recordDistance)
    {
        int ways = 0;

        for (long holdTime = 1; holdTime < time; holdTime++)
        {
            long travelTime = time - holdTime;
            long distance = holdTime * travelTime;

            if (distance > recordDistance)
            {
                ways++;
            }
        }

        return ways;
    }
}