using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day02 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 2;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var maxRed = 12;
        var maxGreen = 13;
        var maxBlue = 14;
        var validGameSum = 0;

        foreach (var line in lines)
        {
            var game = ParseGame(line);
            if (IsGameValid(game, maxRed, maxGreen, maxBlue))
            {
                validGameSum += game.Id;
            }
        }

        return validGameSum.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var totalPower = 0;

        foreach (var line in lines)
        {
            var game = ParseGame(line);
            var power = CalculateGamePower(game);
            totalPower += power;
        }

        return totalPower.ToString();
    }

    private class Game
    {
        public int Id { get; set; }
        public List<Draw> Draws { get; set; } = new();
    }

    private class Draw
    {
        public int Red { get; set; }
        public int Green { get; set; }
        public int Blue { get; set; }
    }

    private Game ParseGame(string line)
    {
        var parts = line.Split(':');
        var gameId = int.Parse(parts[0].Replace("Game ", ""));
        var drawsText = parts[1];

        var game = new Game { Id = gameId };
        var draws = drawsText.Split(';');

        foreach (var drawText in draws)
        {
            var draw = new Draw();
            var cubes = drawText.Split(',');

            foreach (var cube in cubes)
            {
                var cubeParts = cube.Trim().Split(' ');
                var count = int.Parse(cubeParts[0]);
                var color = cubeParts[1];

                switch (color)
                {
                    case "red":
                        draw.Red = count;
                        break;
                    case "green":
                        draw.Green = count;
                        break;
                    case "blue":
                        draw.Blue = count;
                        break;
                }
            }

            game.Draws.Add(draw);
        }

        return game;
    }

    private bool IsGameValid(Game game, int maxRed, int maxGreen, int maxBlue)
    {
        return game.Draws.All(draw => 
            draw.Red <= maxRed && 
            draw.Green <= maxGreen && 
            draw.Blue <= maxBlue);
    }

    private int CalculateGamePower(Game game)
    {
        var minRed = game.Draws.Max(d => d.Red);
        var minGreen = game.Draws.Max(d => d.Green);
        var minBlue = game.Draws.Max(d => d.Blue);

        return minRed * minGreen * minBlue;
    }
}