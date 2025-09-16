using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day04 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 4;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var totalPoints = 0;

        foreach (var line in lines)
        {
            var matches = CountMatches(line);
            if (matches > 0)
            {
                totalPoints += (int)Math.Pow(2, matches - 1);
            }
        }

        return totalPoints.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var cardCounts = new Dictionary<int, int>();

        // Initialize each card with 1 copy
        for (int i = 1; i <= lines.Length; i++)
        {
            cardCounts[i] = 1;
        }

        for (int i = 0; i < lines.Length; i++)
        {
            int cardNum = i + 1;
            var matches = CountMatches(lines[i]);
            
            // For each copy of this card
            for (int copy = 0; copy < cardCounts[cardNum]; copy++)
            {
                // Add copies to the next cards
                for (int j = 1; j <= matches && cardNum + j <= lines.Length; j++)
                {
                    cardCounts[cardNum + j]++;
                }
            }
        }

        return cardCounts.Values.Sum().ToString();
    }

    private int CountMatches(string line)
    {
        var parts = line.Split(':')[1].Split('|');
        var winningNumbers = parts[0].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse).ToHashSet();
        var yourNumbers = parts[1].Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse).ToHashSet();

        return winningNumbers.Intersect(yourNumbers).Count();
    }
}