namespace AdventOfCode.Framework;

public interface ISolver
{
    string SolvePart1();
    string SolvePart2();
    int Year { get; }
    int Day { get; }
    bool IsEnabled => true; // Default to enabled, can be overridden
}