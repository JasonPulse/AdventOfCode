using System.Reflection;
using AdventOfCode;
using AdventOfCode.Framework;

//ImportData.Import(2023, 10);
//return;

var solvers = Assembly.GetExecutingAssembly()
    .GetTypes()
    .Where(t => t.IsClass && !t.IsAbstract && typeof(ISolver).IsAssignableFrom(t))
    .Select(t => (ISolver)Activator.CreateInstance(t)!)
    .Where(s => s.IsEnabled) // Only include enabled solutions
    .OrderBy(s => s.Year)
    .ThenBy(s => s.Day)
    .ToList();

// Default to running all solutions when no args provided (for IDE play button)
if (args.Length == 0)
{
    args = new[] { "all" };
}

switch (args[0].ToLower())
{
    case "list":
        Console.WriteLine("Available solutions:");
        foreach (var solver in solvers)
        {
            Console.WriteLine($"  {solver.Year} Day {solver.Day}");
        }
        break;

    case "all":
        foreach (var solver in solvers)
        {
            RunSolver(solver);
        }
        break;

    default:
        if (int.TryParse(args[0], out int year))
        {
            if (args.Length == 1)
            {
                var yearSolvers = solvers.Where(s => s.Year == year).ToList();
                if (!yearSolvers.Any())
                {
                    Console.WriteLine($"No solutions found for year {year}");
                    return;
                }
                
                foreach (var solver in yearSolvers)
                {
                    RunSolver(solver);
                }
            }
            else if (args.Length == 2 && int.TryParse(args[1], out int day))
            {
                var solver = solvers.FirstOrDefault(s => s.Year == year && s.Day == day);
                if (solver == null)
                {
                    Console.WriteLine($"No solution found for {year} Day {day}");
                    return;
                }
                
                RunSolver(solver);
            }
            else
            {
                Console.WriteLine("Invalid arguments. Use 'dotnet run' for help.");
            }
        }
        else
        {
            Console.WriteLine("Invalid arguments. Use 'dotnet run' for help.");
        }
        break;
}

static void RunSolver(ISolver solver)
{
    Console.WriteLine($"=== {solver.Year} Day {solver.Day} ===");
    
    try
    {
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();
        var part1 = solver.SolvePart1();
        stopwatch.Stop();
        Console.WriteLine($"Part 1: {part1} ({stopwatch.ElapsedMilliseconds}ms)");
        
        stopwatch.Restart();
        var part2 = solver.SolvePart2();
        stopwatch.Stop();
        Console.WriteLine($"Part 2: {part2} ({stopwatch.ElapsedMilliseconds}ms)");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
    
    Console.WriteLine();
}