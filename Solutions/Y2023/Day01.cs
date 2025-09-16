using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day01 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 1;

    // Sample data for testing (from AoC problem description)
    protected override string[] GetSampleLines()
    {
        return new[]
        {
            "1abc2",
            "pqr3stu8vwx", 
            "a1b2c3d4e5f",
            "treb7uchet"
        };
    }

    // Test method you can call to validate sample data
    public void RunSampleTests()
    {
        Console.WriteLine("=== Testing Part 1 ===");
        TestPart1Sample();
        
        Console.WriteLine("=== Testing Part 2 ===");
        TestPart2Sample();
    }

    private void TestPart1Sample()
    {
        var lines = GetSampleLines();
        var total = 0;

        foreach (var line in lines)
        {
            var digits = line.Where(char.IsDigit).ToArray();
            if (digits.Length > 0)
            {
                var first = digits.First() - '0';
                var last = digits.Last() - '0';
                total += first * 10 + last;
            }
        }

        Console.WriteLine($"Part 1 Sample Result: {total} (Expected: 142) {(total == 142 ? "✅" : "❌")}");
    }

    private void TestPart2Sample()
    {
        var sampleData = new[]
        {
            "two1nine",
            "eightwothree", 
            "abcone2threexyz",
            "xtwone3four",
            "4nineeightseven2",
            "zoneight234",
            "7pqrstsixteen"
        };

        var total = 0;
        foreach (var line in sampleData)
        {
            var digits = ExtractNumbers(line);
            if (digits.Count > 0)
            {
                total += digits.First() * 10 + digits.Last();
            }
        }

        Console.WriteLine($"Part 2 Sample Result: {total} (Expected: 281) {(total == 281 ? "✅" : "❌")}");
    }

    public override string SolvePart1()
    {
        // Uncomment this line to test with sample data during development:
        RunSampleTests();
        
        var lines = GetInputLines();
        var total = 0;

        foreach (var line in lines)
        {
            var digits = line.Where(char.IsDigit).ToArray();
            if (digits.Length > 0)
            {
                var first = digits.First() - '0';
                var last = digits.Last() - '0';
                total += first * 10 + last;
            }
        }

        return total.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var total = 0;

        foreach (var line in lines)
        {
            var digits = ExtractNumbers(line);
            if (digits.Count > 0)
            {
                total += digits.First() * 10 + digits.Last();
            }
        }

        return total.ToString();
    }

    private List<int> ExtractNumbers(string line)
    {
        var pattern = @"\d|one|two|three|four|five|six|seven|eight|nine";
        var matches = System.Text.RegularExpressions.Regex.Matches(line, pattern);
        var digits = new List<int>();

        // Need to find overlapping matches manually since Regex doesn't handle them
        for (int i = 0; i < line.Length; i++)
        {
            foreach (var word in new[] { "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" })
            {
                if (i + word.Length <= line.Length && line.Substring(i, word.Length) == word)
                {
                    digits.Add(ParseMatch(word));
                    break;
                }
            }
            
            if (char.IsDigit(line[i]))
            {
                digits.Add(line[i] - '0');
            }
        }

        return digits;
    }

    private static int ParseMatch(string st) => st switch
    {
        "one" => 1,
        "two" => 2,
        "three" => 3,
        "four" => 4,
        "five" => 5,
        "six" => 6,
        "seven" => 7,
        "eight" => 8,
        "nine" => 9,
        _ => int.Parse(st)
    };
}