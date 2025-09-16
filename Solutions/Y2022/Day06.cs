using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day06 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 6;

    public override string SolvePart1()
    {
        var input = GetInputText().Trim();
        return FindMarker(input, 4).ToString();
    }

    public override string SolvePart2()
    {
        var input = GetInputText().Trim();
        return FindMarker(input, 14).ToString();
    }

    private static int FindMarker(string input, int markerLength)
    {
        for (int i = markerLength - 1; i < input.Length; i++)
        {
            var window = input.Substring(i - markerLength + 1, markerLength);
            if (window.Distinct().Count() == markerLength)
            {
                return i + 1;
            }
        }
        return -1;
    }
}