using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day05 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 5;
    public override bool IsEnabled => false; // Disabled due to slow brute force solution

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var seeds = ParseSeeds(lines[0]);
        var maps = ParseMaps(lines.Skip(2).ToArray());

        var locations = seeds.Select(seed => MapSeedToLocation(seed, maps));
        return locations.Min().ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var seedRanges = ParseSeedRanges(lines[0]);
        var maps = ParseMaps(lines.Skip(2).ToArray());

        long minLocation = long.MaxValue;

        foreach (var (start, length) in seedRanges)
        {
            for (long seed = start; seed < start + length; seed++)
            {
                var location = MapSeedToLocation(seed, maps);
                minLocation = Math.Min(minLocation, location);
            }
        }

        return minLocation.ToString();
    }

    private List<long> ParseSeeds(string line)
    {
        return line.Split(':')[1].Trim()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(long.Parse).ToList();
    }

    private List<(long start, long length)> ParseSeedRanges(string line)
    {
        var numbers = ParseSeeds(line);
        var ranges = new List<(long start, long length)>();

        for (int i = 0; i < numbers.Count; i += 2)
        {
            ranges.Add((numbers[i], numbers[i + 1]));
        }

        return ranges;
    }

    private List<List<(long destStart, long srcStart, long length)>> ParseMaps(string[] lines)
    {
        var maps = new List<List<(long destStart, long srcStart, long length)>>();
        var currentMap = new List<(long destStart, long srcStart, long length)>();

        foreach (var line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                if (currentMap.Any())
                {
                    maps.Add(currentMap);
                    currentMap = new List<(long destStart, long srcStart, long length)>();
                }
            }
            else if (line.Contains("map:"))
            {
                // Start of new map
                continue;
            }
            else
            {
                var parts = line.Split(' ');
                currentMap.Add((long.Parse(parts[0]), long.Parse(parts[1]), long.Parse(parts[2])));
            }
        }

        if (currentMap.Any())
        {
            maps.Add(currentMap);
        }

        return maps;
    }

    private long MapSeedToLocation(long seed, List<List<(long destStart, long srcStart, long length)>> maps)
    {
        long current = seed;

        foreach (var map in maps)
        {
            current = ApplyMap(current, map);
        }

        return current;
    }

    private long ApplyMap(long value, List<(long destStart, long srcStart, long length)> map)
    {
        foreach (var (destStart, srcStart, length) in map)
        {
            if (value >= srcStart && value < srcStart + length)
            {
                return destStart + (value - srcStart);
            }
        }

        return value; // If no mapping found, value stays the same
    }
}