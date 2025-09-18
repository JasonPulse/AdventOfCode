using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day09 : BaseSolver
{

    protected override string[] GetSampleLines()
    {
        return new[]
        {
            "0 3 6 9 12 15",
            "1 3 6 10 15 21",
            "10 13 16 21 30 45",
            // "2 0 -2 -4 -6 -8 -10 -12 -14 -16 -18 -20 -22 -24 -26 -28 -30 -32 -34 -36 -38"
        };
    }
    
    public void RunSampleTests()
    {
        Console.WriteLine("=== Testing Part 1 Sample===");
        TestPart1Sample();
        
        Console.WriteLine("=== Testing Part 2 Sample===");
        TestPart2Sample();
    }

    private void TestPart1Sample()
    {
        var lines = GetSampleLines();

        var data = lines.Select(ExtrapolateData).ToList();

        var total = data.Sum(od => od.FinalReading);

        Console.WriteLine($"Part 1 Sample Result: {total} (Expected: 114) {(total == 114 ? "✅" : "❌")}");
    }

    private void TestPart2Sample()
    {
        var lines = GetSampleLines();

        var data = lines.Select(ExtrapolateData).ToList();

        var total = data.Sum(od => od.FirstReading);

        Console.WriteLine($"Part 1 Sample Result: {total} (Expected: 2) {(total == 2 ? "✅" : "❌")}");
    }

    public override string SolvePart1()
    {
        RunSampleTests();
        var lines = GetInputLines();
        var data = lines.Select(ExtrapolateData).ToList();

        var total = data.Sum(od => od.FinalReading);
        return total.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var data = lines.Select(ExtrapolateData).ToList();

        var total = data.Sum(od => od.FirstReading);
        return total.ToString();
    }

    private OasisData ExtrapolateData(string line)
    {
        var split = line.Split(' ').ToList();
        var intLine = split.Select(s => Convert.ToInt32(s)).ToList();
        var retData = new OasisData();

        retData.ReadingData = intLine;
        
        var firstPass = GetLineDif(intLine);
        if (firstPass.All(x => x == 0))
        {
            retData.FinalReading = 0;
            return retData;
        }

        int x = 1;
        List<int> lastRun = new List<int>();
        List<List<int>> allRuns = new List<List<int>>();
        lastRun = firstPass;
        allRuns.Add(intLine);
        allRuns.Add(firstPass);
        while (x != 0)
        {
            var d = GetLineDif(lastRun);
            allRuns.Add(d);
            lastRun = d;
            x = d.Last();
        }

        allRuns.Reverse();
        var prevRunAnalize = 0;
        var prevRunAnalizeFirst = 0;
        foreach (var run in allRuns)
        {
            if (run.All(x => x == 0))
            {
                continue;
            }

            if (prevRunAnalize == 0)
            {
                prevRunAnalize = run.Last();
                prevRunAnalizeFirst = run.First();
                continue;
            }

            if (allRuns.IndexOf(run) == allRuns.Count - 1)
            {
                // last run
                retData.FinalReading = run.Last() + prevRunAnalize;
                retData.FirstReading = run.First() - prevRunAnalizeFirst;
                return retData;
            }

            prevRunAnalize = run.Last() + prevRunAnalize;
            prevRunAnalizeFirst = run.First() - prevRunAnalizeFirst;

        }
        
        return retData;
    }
    
    private List<int> GetLineDif(List<int> lines)
    {
        var difs = new List<int>();
        if (lines.Distinct().Count() == 1)
        {
            return new List<int>(new int[lines.Count - 1]);
        }


        for (int i = 1; i < lines.Count; i++)
        {
            difs.Add(CalculateDif(lines[i-1], lines[i]));
        }

        return difs;
    }
    
    private int CalculateDif(int num1, int num2)
    {
        return num2 - num1;
    }

    record OasisData
    {
        public List<int> ReadingData { get; set; }
        public int FinalReading { get; set; }
        
        public int FirstReading { get; set; }
    }
    
    public override int Year => 2023;
    public override int Day => 9;
}