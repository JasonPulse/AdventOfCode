# Advent of Code C# Framework

A clean, rule-compliant framework for solving Advent of Code challenges in C#.

## Features

- ✅ **Private Input Data**: Input files stored in `~/.adventofcode/` (not in source control)
- ✅ **Console Application**: Direct execution, no unit tests needed
- ✅ **Simple Structure**: Easy inheritance pattern, no dependency injection
- ✅ **Performance Timing**: Automatic timing for both parts
- ✅ **Clean Organization**: Year-based folders with consistent naming

## Usage

### Running Solutions

```bash
# Run all enabled solutions (default when no args - perfect for IDE play button!)
dotnet run

# List all available solutions
dotnet run list

# Run a specific day
dotnet run 2023 1

# Run all days for a year
dotnet run 2023

# Run all solutions
dotnet run all
```

### Temporarily Disabling Solutions

To exclude slow solutions from running (perfect for hitting the play button in your IDE):

```csharp
public class Day05 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 5;
    public override bool IsEnabled => false; // Disable this solution
    
    // ... rest of solution
}
```

Disabled solutions won't appear in the list and won't run when using `dotnet run` or `dotnet run all`.

### Working with Sample Data (Perfect for Development!)

You can develop and test against the sample data from problem descriptions before getting your actual input:

**Method 1: Override GetSampleLines() in your solution**
```csharp
public class Day01 : BaseSolver
{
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
    
    public override string SolvePart1()
    {
        var lines = GetInputLines(useSample: true); // Uses sample data!
        // ... your solution logic
    }
}
```

**Method 2: Create sample test methods**
```csharp
public void RunSampleTests()
{
    var sampleData = @"sample line 1
sample line 2
sample line 3";
    
    TestWithSampleData(sampleData, "expected_part1", "expected_part2");
}
```

**Method 3: Use sample files**
```bash
# Sample files are stored alongside input files
~/.adventofcode/2023/day01-sample.txt
```

### Adding Your Input Data

Input files are stored privately in your home directory at `~/.adventofcode/<year>/day<day>.txt`

**Quick Import Methods:**

```csharp
// Add this to your Program.cs main method (before the switch statement):

// Example 1: Import from clipboard (copy your input from AoC website first)
ImportData.Import(2023, 1);

// Example 2: Import directly with data
ImportData.Import(2023, 1, @"1000
2000
3000

4000

5000
6000");

// Example 3: Auto-detect current day
ImportData.ImportToday();

// Example 4: Import sample data  
ImportData.ImportSample(2023, 1, @"1abc2
pqr3stu8vwx
a1b2c3d4e5f
treb7uchet");
```

**How to use ImportData:**

1. **Temporarily add import code to Program.cs:**
```csharp
// Add this right at the top of Program.cs, before the existing code:
using AdventOfCode;

// Then add one of these import calls:
ImportData.Import(2023, 1); // Replace with your year/day
return; // Exit early to just import

// ... rest of your existing Program.cs code
```

2. **Run the program once** to import the data
3. **Remove the import code** and run normally

**Manual Method:**
1. Copy your input data from the Advent of Code website
2. The framework will show you the exact file path when you first run a solution
3. Paste your data into that file

Example structure:
```
~/.adventofcode/
├── 2023/
│   ├── day01.txt          # Your actual input
│   ├── day01-sample.txt   # Sample data for testing
│   ├── day02.txt
│   └── ...
└── 2024/
    ├── day01.txt
    └── ...
```

### Creating New Solutions

1. Create a new folder for the year under `Solutions` (e.g., `Solutions/Y2024`)
2. Add a new class inheriting from `BaseSolver`

Example:
```csharp
using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2024;

public class Day01 : BaseSolver
{
    public override int Year => 2024;
    public override int Day => 1;

    public override string SolvePart1()
    {
        var lines = GetInputLines();
        // Your solution here
        return "answer";
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        // Your solution here
        return "answer";
    }
}
```

### Available Methods

- `GetInputLines()`: Returns input as array of strings (one per line)
- `GetInputText()`: Returns input as single string

## Project Structure

```
AdventOfCode/
├── AdventOfCode.csproj
├── AdventOfCode.sln
├── Program.cs              # Main entry point and CLI
├── Framework/              # Core framework files
│   ├── ISolver.cs         # Solver interface
│   └── BaseSolver.cs      # Base class with input handling
├── Solutions/              # All solution implementations
│   ├── Y2023/             # Year 2023 solutions
│   │   ├── Day01.cs
│   │   └── Day02.cs
│   └── Y2024/             # Year 2024 solutions
│       └── Day01.cs
└── README.md
```

## 🚀 Complete Development Workflow

### **Step 1: Create New Solution**
```csharp
// Create Solutions/Y2023/Day01.cs
public class Day01 : BaseSolver
{
    public override int Year => 2023;
    public override int Day => 1;
    
    // Add sample data from problem description
    protected override string[] GetSampleLines()
    {
        return new[] { "sample", "data", "here" };
    }
    
    public override string SolvePart1()
    {
        var lines = GetInputLines(useSample: true); // Start with sample
        // Develop your solution logic here
        return "42";
    }
    
    public override string SolvePart2()
    {
        var lines = GetInputLines(useSample: true);
        return "84";
    }
}
```

### **Step 2: Test with Sample Data**
Hit the play button in Rider - it will use your sample data and show expected vs actual results.

### **Step 3: Import Real Input Data**
```csharp
// Temporarily add to Program.cs:
ImportData.Import(2023, 1); // Copy from AoC website to clipboard first
return;
```

### **Step 4: Switch to Real Data**
```csharp
// Change useSample: true to just GetInputLines()
var lines = GetInputLines(); // Now uses real data
```

### **Step 5: Get Your Answer**
Hit play button in Rider and submit your answer!

## Rules Compliance

This framework follows Advent of Code rules:

- ✅ Input data is stored privately (not in the repository)
- ✅ No automated submission of answers
- ✅ Personal input data is never shared publicly
- ✅ Solutions can be shared without exposing input data

## Getting Started

1. Clone or download this framework
2. Run `dotnet run list` to see available solutions
3. Create your first solution by copying the example above
4. Add your input data to the appropriate file in `~/.adventofcode/`
5. Run your solution with `dotnet run <year> <day>`

Happy coding! 🎄