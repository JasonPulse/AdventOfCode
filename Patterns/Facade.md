# Facade Pattern

**Category:** Structural

## What Is It?

The Facade pattern provides a **simplified interface** to a complex system of classes. It hides the complexity behind one easy-to-use class.

Think of it like a TV remote — you press "power" and it turns on the TV, sets the input, adjusts the volume, and connects to WiFi. You don't need to do each step manually.

## When Would You Use It?

- When a system is complex and clients only need a simple interface
- When you want to reduce dependencies between client code and a complex subsystem
- When you want to provide a simple default way to use a system while still allowing advanced users to go deeper

## The Problem It Solves

Without a facade, using a complex system requires knowing all its parts:

```csharp
// To send an email, you need to know about ALL of these
var smtp = new SmtpClient("mail.server.com", 587);
var credentials = new NetworkCredential("user", "pass");
smtp.Credentials = credentials;
smtp.EnableSsl = true;
var message = new MailMessage();
message.From = new MailAddress("from@test.com");
message.To.Add("to@test.com");
message.Subject = "Hi";
message.Body = "Hello!";
smtp.Send(message);

// Wouldn't ONE line be nicer?
```

## C# Example

### The Complex Subsystem

```csharp
public class FileReader
{
    public string[] ReadLines(string path) => File.ReadAllLines(path);
}

public class InputParser
{
    public int[][] ParseGrid(string[] lines)
    {
        return lines.Select(line =>
            line.Select(c => c - '0').ToArray()
        ).ToArray();
    }

    public List<(int x, int y)> FindPositions(int[][] grid, int value)
    {
        var positions = new List<(int, int)>();
        for (int y = 0; y < grid.Length; y++)
            for (int x = 0; x < grid[y].Length; x++)
                if (grid[y][x] == value)
                    positions.Add((x, y));
        return positions;
    }
}

public class PathFinder
{
    public int ShortestPath(int[][] grid, (int x, int y) start, (int x, int y) end)
    {
        // BFS implementation...
        return 42; // placeholder
    }
}

public class ResultFormatter
{
    public string Format(int result, int day, int part)
        => $"Day {day}, Part {part}: {result}";
}
```

### The Facade

```csharp
// One simple class that ties it all together
public class PuzzleSolverFacade
{
    private readonly FileReader _reader = new();
    private readonly InputParser _parser = new();
    private readonly PathFinder _pathFinder = new();
    private readonly ResultFormatter _formatter = new();

    public string SolveShortestPath(int day, int startValue, int endValue)
    {
        // Step 1: Read input
        string[] lines = _reader.ReadLines($"Inputs/day{day}.txt");

        // Step 2: Parse grid
        int[][] grid = _parser.ParseGrid(lines);

        // Step 3: Find start and end positions
        var start = _parser.FindPositions(grid, startValue).First();
        var end = _parser.FindPositions(grid, endValue).First();

        // Step 4: Find shortest path
        int result = _pathFinder.ShortestPath(grid, start, end);

        // Step 5: Format result
        return _formatter.Format(result, day, 1);
    }
}
```

### Using It

```csharp
// Without facade — caller needs to know every step
var reader = new FileReader();
var parser = new InputParser();
var pathFinder = new PathFinder();
var formatter = new ResultFormatter();
var lines = reader.ReadLines("Inputs/day12.txt");
var grid = parser.ParseGrid(lines);
var start = parser.FindPositions(grid, 0).First();
var end = parser.FindPositions(grid, 9).First();
var result = pathFinder.ShortestPath(grid, start, end);
Console.WriteLine(formatter.Format(result, 12, 1));

// With facade — one line!
var solver = new PuzzleSolverFacade();
Console.WriteLine(solver.SolveShortestPath(12, 0, 9));
```

## How It Works Step by Step

1. Identify a **complex subsystem** with many classes/steps
2. Create a **facade class** that wraps the subsystem
3. The facade provides **simple methods** that orchestrate the subsystem internally
4. Clients use the **facade** instead of dealing with the subsystem directly
5. Advanced users can still **bypass the facade** and use the subsystem directly if needed

## Real-World C# Examples

```csharp
// File.ReadAllText is a facade over FileStream + StreamReader + encoding
string text = File.ReadAllText("file.txt");

// HttpClient is a facade over sockets, DNS, SSL, HTTP parsing, etc.
var client = new HttpClient();
string html = await client.GetStringAsync("https://example.com");
```

## Watch Out For

- **God object** — don't let the facade grow into a massive class that does everything. Keep it focused
- **Don't hide too much** — sometimes callers need fine-grained control. Make the subsystem accessible for advanced use

## Further Reading

- [Refactoring Guru — Facade](https://refactoring.guru/design-patterns/facade)
- [DoFactory — Facade](https://www.dofactory.com/net/facade-design-pattern)
- [Source Making — Facade](https://sourcemaking.com/design_patterns/facade)
