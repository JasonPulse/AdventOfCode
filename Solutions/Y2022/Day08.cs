using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day08 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 8;

    public override string SolvePart1()
    {
        var grid = ParseGrid();
        var visible = CountVisibleTrees(grid);
        return visible.ToString();
    }

    public override string SolvePart2()
    {
        var grid = ParseGrid();
        var maxScore = CalculateMaxScenicScore(grid);
        return maxScore.ToString();
    }

    private int[,] ParseGrid()
    {
        var lines = GetInputLines();
        var height = lines.Length;
        var width = lines[0].Length;
        var grid = new int[height, width];

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                grid[row, col] = lines[row][col] - '0';
            }
        }

        return grid;
    }

    private int CountVisibleTrees(int[,] grid)
    {
        int height = grid.GetLength(0);
        int width = grid.GetLength(1);
        int visible = 0;

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                if (IsTreeVisible(grid, row, col))
                {
                    visible++;
                }
            }
        }

        return visible;
    }

    private bool IsTreeVisible(int[,] grid, int row, int col)
    {
        int height = grid.GetLength(0);
        int width = grid.GetLength(1);
        int treeHeight = grid[row, col];

        // Check if on edge
        if (row == 0 || row == height - 1 || col == 0 || col == width - 1)
            return true;

        // Check from left
        bool visibleFromLeft = true;
        for (int c = 0; c < col; c++)
        {
            if (grid[row, c] >= treeHeight)
            {
                visibleFromLeft = false;
                break;
            }
        }

        // Check from right
        bool visibleFromRight = true;
        for (int c = col + 1; c < width; c++)
        {
            if (grid[row, c] >= treeHeight)
            {
                visibleFromRight = false;
                break;
            }
        }

        // Check from top
        bool visibleFromTop = true;
        for (int r = 0; r < row; r++)
        {
            if (grid[r, col] >= treeHeight)
            {
                visibleFromTop = false;
                break;
            }
        }

        // Check from bottom
        bool visibleFromBottom = true;
        for (int r = row + 1; r < height; r++)
        {
            if (grid[r, col] >= treeHeight)
            {
                visibleFromBottom = false;
                break;
            }
        }

        return visibleFromLeft || visibleFromRight || visibleFromTop || visibleFromBottom;
    }

    private int CalculateMaxScenicScore(int[,] grid)
    {
        int height = grid.GetLength(0);
        int width = grid.GetLength(1);
        int maxScore = 0;

        for (int row = 0; row < height; row++)
        {
            for (int col = 0; col < width; col++)
            {
                int score = CalculateScenicScore(grid, row, col);
                maxScore = Math.Max(maxScore, score);
            }
        }

        return maxScore;
    }

    private int CalculateScenicScore(int[,] grid, int row, int col)
    {
        int height = grid.GetLength(0);
        int width = grid.GetLength(1);
        int treeHeight = grid[row, col];

        int leftScore = 0, rightScore = 0, upScore = 0, downScore = 0;

        // Look left
        for (int c = col - 1; c >= 0; c--)
        {
            leftScore++;
            if (grid[row, c] >= treeHeight) break;
        }

        // Look right
        for (int c = col + 1; c < width; c++)
        {
            rightScore++;
            if (grid[row, c] >= treeHeight) break;
        }

        // Look up
        for (int r = row - 1; r >= 0; r--)
        {
            upScore++;
            if (grid[r, col] >= treeHeight) break;
        }

        // Look down
        for (int r = row + 1; r < height; r++)
        {
            downScore++;
            if (grid[r, col] >= treeHeight) break;
        }

        return leftScore * rightScore * upScore * downScore;
    }
}