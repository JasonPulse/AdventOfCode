using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2022;

public class Day02 : BaseSolver
{
    public override int Year => 2022;
    public override int Day => 2;

    private enum Move
    {
        Rock = 1,
        Paper = 2,
        Scissors = 3
    }

    private enum Outcome
    {
        Lose = 0,
        Draw = 3,
        Win = 6
    }

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        var totalScore = 0;

        foreach (var line in lines)
        {
            var parts = line.Split(' ');
            var opponent = ParseOpponentMove(parts[0]);
            var our = ParseOurMove(parts[1]);
            
            var outcome = CalculateOutcome(our, opponent);
            totalScore += (int)our + (int)outcome;
        }

        return totalScore.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var totalScore = 0;

        foreach (var line in lines)
        {
            var parts = line.Split(' ');
            var opponent = ParseOpponentMove(parts[0]);
            var desiredOutcome = ParseDesiredOutcome(parts[1]);
            var our = CalculateRequiredMove(opponent, desiredOutcome);
            
            totalScore += (int)our + (int)desiredOutcome;
        }

        return totalScore.ToString();
    }

    private Move ParseOpponentMove(string input) => input switch
    {
        "A" => Move.Rock,
        "B" => Move.Paper,
        "C" => Move.Scissors,
        _ => throw new ArgumentException($"Invalid opponent move: {input}")
    };

    private Move ParseOurMove(string input) => input switch
    {
        "X" => Move.Rock,
        "Y" => Move.Paper,
        "Z" => Move.Scissors,
        _ => throw new ArgumentException($"Invalid our move: {input}")
    };

    private Outcome ParseDesiredOutcome(string input) => input switch
    {
        "X" => Outcome.Lose,
        "Y" => Outcome.Draw,
        "Z" => Outcome.Win,
        _ => throw new ArgumentException($"Invalid outcome: {input}")
    };

    private Outcome CalculateOutcome(Move our, Move opponent)
    {
        if (our == opponent) return Outcome.Draw;
        
        return (our, opponent) switch
        {
            (Move.Rock, Move.Scissors) => Outcome.Win,
            (Move.Paper, Move.Rock) => Outcome.Win,
            (Move.Scissors, Move.Paper) => Outcome.Win,
            _ => Outcome.Lose
        };
    }

    private Move CalculateRequiredMove(Move opponent, Outcome desired)
    {
        return desired switch
        {
            Outcome.Draw => opponent,
            Outcome.Win => opponent switch
            {
                Move.Rock => Move.Paper,
                Move.Paper => Move.Scissors,
                Move.Scissors => Move.Rock,
                _ => throw new ArgumentException($"Invalid opponent move: {opponent}")
            },
            Outcome.Lose => opponent switch
            {
                Move.Rock => Move.Scissors,
                Move.Paper => Move.Rock,
                Move.Scissors => Move.Paper,
                _ => throw new ArgumentException($"Invalid opponent move: {opponent}")
            },
            _ => throw new ArgumentException($"Invalid outcome: {desired}")
        };
    }
}