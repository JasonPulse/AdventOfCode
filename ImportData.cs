using System.Text;

namespace AdventOfCode;

public static class ImportData
{
    private static readonly string InputDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        ".adventofcode"
    );

    /// <summary>
    /// Imports input data from clipboard or file for a specific day
    /// </summary>
    public static void Import(int year, int day, string? data = null, string? filePath = null)
    {
        var targetFile = Path.Combine(InputDirectory, $"{year}", $"day{day:D2}.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(targetFile)!);

        string content;

        if (!string.IsNullOrEmpty(data))
        {
            content = data;
        }
        else if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
        {
            content = File.ReadAllText(filePath);
        }
        else
        {
            // Try to read from clipboard (this is macOS specific)
            try
            {
                var process = new System.Diagnostics.Process();
                process.StartInfo.FileName = "pbpaste";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.Start();
                content = process.StandardOutput.ReadToEnd();
                process.WaitForExit();
                
                if (string.IsNullOrWhiteSpace(content))
                {
                    throw new InvalidOperationException("Clipboard is empty");
                }
            }
            catch
            {
                Console.WriteLine("Could not read from clipboard. Please provide data manually.");
                Console.WriteLine($"Expected file location: {targetFile}");
                return;
            }
        }

        File.WriteAllText(targetFile, content.TrimEnd());
        Console.WriteLine($"✅ Imported data to: {targetFile}");
        Console.WriteLine($"📊 Lines: {content.Split('\n').Length}");
        Console.WriteLine($"📏 Characters: {content.Length}");
    }

    /// <summary>
    /// Imports sample data for a specific day
    /// </summary>
    public static void ImportSample(int year, int day, string sampleData)
    {
        var targetFile = Path.Combine(InputDirectory, $"{year}", $"day{day:D2}-sample.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(targetFile)!);

        File.WriteAllText(targetFile, sampleData.TrimEnd());
        Console.WriteLine($"✅ Imported sample data to: {targetFile}");
    }

    /// <summary>
    /// Quick import for current day (assumes December and current year)
    /// </summary>
    public static void ImportToday(string? data = null)
    {
        var now = DateTime.Now;
        var year = now.Month == 12 ? now.Year : now.Year - 1; // If not December, assume last year's AoC
        var day = now.Month == 12 ? Math.Min(now.Day, 25) : 25; // Current day or last day of AoC
        
        Import(year, day, data);
    }
}