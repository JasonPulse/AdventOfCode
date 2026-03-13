# Strategy Pattern

**Category:** Behavioral

## What Is It?

The Strategy pattern lets you define a family of algorithms, put each one in its own class, and **swap them interchangeably at runtime**. The object using the algorithm doesn't need to know which one it's using.

Think of it like navigation apps — you pick a strategy (fastest route, shortest distance, avoid tolls) and the app uses that algorithm. The map doesn't change, just the route-finding strategy.

## When Would You Use It?

- When you have multiple ways to do the same thing and want to switch between them
- When you have a class with a big `if/else` or `switch` that picks different behavior
- When you want to isolate algorithm logic from the code that uses it
- Sorting, pathfinding, validation, compression, pricing — anything with multiple approaches

## The Problem It Solves

Without Strategy, you end up with bloated classes full of conditionals:

```csharp
// This gets worse with every new pathfinding algorithm
public int FindPath(string algorithm, Grid grid)
{
    if (algorithm == "bfs") { /* 50 lines of BFS */ }
    else if (algorithm == "dfs") { /* 50 lines of DFS */ }
    else if (algorithm == "dijkstra") { /* 80 lines of Dijkstra */ }
    else if (algorithm == "astar") { /* 100 lines of A* */ }
    // ... keeps growing forever
}
```

## C# Example

### The Strategy Interface

```csharp
// All pathfinding strategies must follow this contract
public interface IPathStrategy
{
    List<(int x, int y)> FindPath(int[][] grid, (int x, int y) start, (int x, int y) end);
}
```

### Concrete Strategies

```csharp
public class BfsStrategy : IPathStrategy
{
    public List<(int x, int y)> FindPath(int[][] grid, (int x, int y) start, (int x, int y) end)
    {
        Console.WriteLine("Using BFS — finds shortest path in unweighted graphs");
        var queue = new Queue<(int x, int y)>();
        var visited = new HashSet<(int, int)>();
        var parent = new Dictionary<(int, int), (int, int)>();

        queue.Enqueue(start);
        visited.Add(start);

        int[] dx = { 0, 0, 1, -1 };
        int[] dy = { 1, -1, 0, 0 };

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();
            if (current == end)
                return ReconstructPath(parent, start, end);

            for (int i = 0; i < 4; i++)
            {
                var next = (x: current.x + dx[i], y: current.y + dy[i]);
                if (IsValid(grid, next) && !visited.Contains(next))
                {
                    visited.Add(next);
                    parent[next] = current;
                    queue.Enqueue(next);
                }
            }
        }
        return new List<(int, int)>(); // No path found
    }

    private bool IsValid(int[][] grid, (int x, int y) pos)
        => pos.y >= 0 && pos.y < grid.Length && pos.x >= 0 && pos.x < grid[0].Length
           && grid[pos.y][pos.x] != 1; // 1 = wall

    private List<(int, int)> ReconstructPath(
        Dictionary<(int, int), (int, int)> parent, (int, int) start, (int, int) end)
    {
        var path = new List<(int, int)>();
        var current = end;
        while (current != start)
        {
            path.Add(current);
            current = parent[current];
        }
        path.Add(start);
        path.Reverse();
        return path;
    }
}

public class DfsStrategy : IPathStrategy
{
    public List<(int x, int y)> FindPath(int[][] grid, (int x, int y) start, (int x, int y) end)
    {
        Console.WriteLine("Using DFS — explores deeply, doesn't guarantee shortest path");
        // DFS implementation...
        return new List<(int, int)>();
    }
}

public class GreedyStrategy : IPathStrategy
{
    public List<(int x, int y)> FindPath(int[][] grid, (int x, int y) start, (int x, int y) end)
    {
        Console.WriteLine("Using Greedy — fast but not always optimal");
        // Greedy best-first implementation using Manhattan distance...
        return new List<(int, int)>();
    }
}
```

### The Context (Uses the Strategy)

```csharp
public class MazeSolver
{
    private IPathStrategy _strategy;

    // Swap strategy at any time!
    public MazeSolver(IPathStrategy strategy) => _strategy = strategy;
    public void SetStrategy(IPathStrategy strategy) => _strategy = strategy;

    public List<(int x, int y)> Solve(int[][] grid, (int x, int y) start, (int x, int y) end)
    {
        return _strategy.FindPath(grid, start, end);
    }
}
```

### Using It

```csharp
int[][] maze = { /* ... */ };
var start = (0, 0);
var end = (9, 9);

var solver = new MazeSolver(new BfsStrategy());
var path = solver.Solve(maze, start, end);  // Uses BFS

// Switch to a different algorithm at runtime!
solver.SetStrategy(new GreedyStrategy());
path = solver.Solve(maze, start, end);      // Now uses Greedy
```

### Even Simpler: Using Delegates

In C#, you can use `Func<>` instead of creating interface + classes:

```csharp
public class Sorter<T>
{
    private readonly Func<List<T>, List<T>> _sortStrategy;

    public Sorter(Func<List<T>, List<T>> strategy) => _sortStrategy = strategy;

    public List<T> Sort(List<T> items) => _sortStrategy(items);
}

// Usage with lambdas — no extra classes needed!
var sorter = new Sorter<int>(items => items.OrderBy(x => x).ToList());
var sorted = sorter.Sort(new List<int> { 3, 1, 4, 1, 5 });
```

## How It Works Step by Step

1. Define a **strategy interface** with the algorithm's signature
2. Create **concrete strategy classes** — each one is a different algorithm
3. The **context class** holds a reference to a strategy and delegates work to it
4. Clients **inject** the strategy they want (via constructor or setter)

## Watch Out For

- **Overkill for simple cases** — if you only have 2 strategies that never change, a simple `if` is fine
- **Clients must know the strategies** — someone has to pick which strategy to use
- In C#, consider using **delegates or lambdas** for simple strategies instead of full classes

## Further Reading

- [Refactoring Guru — Strategy](https://refactoring.guru/design-patterns/strategy)
- [DoFactory — Strategy](https://www.dofactory.com/net/strategy-design-pattern)
- [Source Making — Strategy](https://sourcemaking.com/design_patterns/strategy)
