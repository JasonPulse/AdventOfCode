using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day03 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 3;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var grid = lines.Select(line => line.ToCharArray()).ToArray();
        var partNumbers = new List<int>();

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                if (char.IsDigit(grid[row][col]))
                {
                    var (number, endCol) = ExtractNumber(grid[row], col);
                    if (IsPartNumber(grid, row, col, endCol))
                    {
                        partNumbers.Add(number);
                    }
                    col = endCol; // Skip to end of number
                }
            }
        }

        return partNumbers.Sum().ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var grid = lines.Select(line => line.ToCharArray()).ToArray();
        var gearRatios = new List<int>();

        for (int row = 0; row < grid.Length; row++)
        {
            for (int col = 0; col < grid[row].Length; col++)
            {
                if (grid[row][col] == '*')
                {
                    var adjacentNumbers = GetAdjacentNumbers(grid, row, col);
                    if (adjacentNumbers.Count == 2)
                    {
                        gearRatios.Add(adjacentNumbers[0] * adjacentNumbers[1]);
                    }
                }
            }
        }

        return gearRatios.Sum().ToString();
    }

    private (int number, int endCol) ExtractNumber(char[] row, int startCol)
    {
        int endCol = startCol;
        while (endCol < row.Length && char.IsDigit(row[endCol]))
        {
            endCol++;
        }
        
        var numberStr = new string(row, startCol, endCol - startCol);
        return (int.Parse(numberStr), endCol - 1);
    }

    private bool IsPartNumber(char[][] grid, int row, int startCol, int endCol)
    {
        for (int r = Math.Max(0, row - 1); r <= Math.Min(grid.Length - 1, row + 1); r++)
        {
            for (int c = Math.Max(0, startCol - 1); c <= Math.Min(grid[r].Length - 1, endCol + 1); c++)
            {
                if (grid[r][c] != '.' && !char.IsDigit(grid[r][c]))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private List<int> GetAdjacentNumbers(char[][] grid, int gearRow, int gearCol)
    {
        var numbers = new HashSet<(int row, int startCol, int number)>();

        for (int r = Math.Max(0, gearRow - 1); r <= Math.Min(grid.Length - 1, gearRow + 1); r++)
        {
            for (int c = Math.Max(0, gearCol - 1); c <= Math.Min(grid[r].Length - 1, gearCol + 1); c++)
            {
                if (char.IsDigit(grid[r][c]))
                {
                    // Find start of number
                    int startCol = c;
                    while (startCol > 0 && char.IsDigit(grid[r][startCol - 1]))
                    {
                        startCol--;
                    }

                    var (number, _) = ExtractNumber(grid[r], startCol);
                    numbers.Add((r, startCol, number));
                }
            }
        }

        return numbers.Select(n => n.number).ToList();
    }
}