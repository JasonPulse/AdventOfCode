namespace AdventOfCode.Framework;

public abstract class BaseSolver : ISolver
{
    public abstract int Year { get; }
    public abstract int Day { get; }
    public virtual bool IsEnabled => true;

    private static readonly string InputDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".adventofcode"
    );

    protected string[] GetInputLines(bool useSample = false)
    {
        if (useSample)
        {
            return GetSampleLines();
        }

        var inputFile = Path.Combine(InputDirectory, $"{Year}", $"day{Day:D2}.txt");
        
        if (!File.Exists(inputFile))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(inputFile)!);
            File.WriteAllText(inputFile, "");
            throw new FileNotFoundException($"Input file not found: {inputFile}\nPlease add your input data to this file.");
        }
        
        return File.ReadAllLines(inputFile);
    }

    protected string GetInputText(bool useSample = false)
    {
        if (useSample)
        {
            return GetSampleText();
        }

        var inputFile = Path.Combine(InputDirectory, $"{Year}", $"day{Day:D2}.txt");
        
        if (!File.Exists(inputFile))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(inputFile)!);
            File.WriteAllText(inputFile, "");
            throw new FileNotFoundException($"Input file not found: {inputFile}\nPlease add your input data to this file.");
        }
        
        return File.ReadAllText(inputFile);
    }

    protected virtual string[] GetSampleLines()
    {
        var sampleFile = Path.Combine(InputDirectory, $"{Year}", $"day{Day:D2}-sample.txt");
        
        if (!File.Exists(sampleFile))
        {
            Directory.CreateDirectory(Path.GetDirectoryName(sampleFile)!);
            File.WriteAllText(sampleFile, "");
            throw new FileNotFoundException($"Sample file not found: {sampleFile}\nPlease add sample data to this file or override GetSampleLines() method.");
        }
        
        return File.ReadAllLines(sampleFile);
    }

    protected virtual string GetSampleText()
    {
        return string.Join(Environment.NewLine, GetSampleLines());
    }

    // Helper methods for testing with inline sample data
    protected string[] GetInputLines(string sampleData)
    {
        return sampleData.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);
    }

    protected void TestSample(string sampleData, string expectedPart1, string? expectedPart2 = null)
    {
        Console.WriteLine($"=== Testing {Year} Day {Day} with Sample Data ===");
        
        var originalGetInputLines = GetInputLines();
        try
        {
            var sampleLines = GetInputLines(sampleData);
            
            // Temporarily override input for testing
            var part1Result = SolvePart1WithData(sampleLines);
            Console.WriteLine($"Part 1: {part1Result} (Expected: {expectedPart1}) {(part1Result == expectedPart1 ? "✅" : "❌")}");
            
            if (expectedPart2 != null)
            {
                var part2Result = SolvePart2WithData(sampleLines);
                Console.WriteLine($"Part 2: {part2Result} (Expected: {expectedPart2}) {(part2Result == expectedPart2 ? "✅" : "❌")}");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error during sample testing: {ex.Message}");
        }
        Console.WriteLine();
    }

    // Virtual methods that can be overridden for custom sample testing
    protected virtual string SolvePart1WithData(string[] data)
    {
        // Override this if you need custom sample testing logic
        return SolvePart1();
    }

    protected virtual string SolvePart2WithData(string[] data)
    {
        // Override this if you need custom sample testing logic  
        return SolvePart2();
    }

    public abstract string SolvePart1();
    public abstract string SolvePart2();
}