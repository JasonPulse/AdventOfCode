# BFS (Breadth-First Search)

## What It Is
BFS explores a graph or tree level by level, visiting all neighbors at the current depth before moving to the next depth level. Think of it like ripples in a pond spreading outward.

## When to Use It
- **Finding shortest path** in unweighted graphs
- **Level-order traversal** of trees
- **Finding connected components**
- **Minimum number of steps** to reach a goal
- **AOC Examples**: Day 10 (pipe distances), maze solving, grid pathfinding

## How It Works
1. Start with a queue containing the starting node
2. While queue is not empty:
   - Dequeue the front node
   - Process it
   - Add all unvisited neighbors to the queue
3. Mark nodes as visited to avoid cycles

## Key Properties
- **Guarantees shortest path** in unweighted graphs
- **Time**: O(V + E) where V = vertices, E = edges
- **Space**: O(V) for the queue and visited set
- **Uses a Queue** (FIFO - First In, First Out)

## C# Implementation

### Basic BFS Template
```csharp
public void BFS(Node start)
{
    var queue = new Queue<Node>();
    var visited = new HashSet<Node>();
    
    queue.Enqueue(start);
    visited.Add(start);
    
    while (queue.Count > 0)
    {
        var current = queue.Dequeue();
        
        // Process current node
        Console.WriteLine(current.Value);
        
        // Add unvisited neighbors
        foreach (var neighbor in current.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                visited.Add(neighbor);
                queue.Enqueue(neighbor);
            }
        }
    }
}
```

### BFS for Shortest Distance
```csharp
public int BFSShortestDistance(Node start, Node target)
{
    var queue = new Queue<(Node node, int distance)>();
    var visited = new HashSet<Node>();
    
    queue.Enqueue((start, 0));
    visited.Add(start);
    
    while (queue.Count > 0)
    {
        var (current, distance) = queue.Dequeue();
        
        if (current == target)
            return distance;
        
        foreach (var neighbor in current.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                visited.Add(neighbor);
                queue.Enqueue((neighbor, distance + 1));
            }
        }
    }
    
    return -1; // Target not found
}
```

### BFS on 2D Grid (Common in AOC)
```csharp
public void BFSGrid(char[,] grid, int startX, int startY)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    var queue = new Queue<(int x, int y)>();
    var visited = new bool[rows, cols];
    
    // Directions: up, down, left, right
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    queue.Enqueue((startX, startY));
    visited[startX, startY] = true;
    
    while (queue.Count > 0)
    {
        var (x, y) = queue.Dequeue();
        
        // Process current cell
        Console.WriteLine($"Visiting ({x}, {y}): {grid[x, y]}");
        
        // Check all 4 directions
        foreach (var (dx, dy) in directions)
        {
            int newX = x + dx;
            int newY = y + dy;
            
            // Check bounds
            if (newX >= 0 && newX < rows && 
                newY >= 0 && newY < cols && 
                !visited[newX, newY] && 
                grid[newX, newY] != '#') // Not a wall
            {
                visited[newX, newY] = true;
                queue.Enqueue((newX, newY));
            }
        }
    }
}
```

### Multi-Source BFS (Like Day 10 Part 1)
```csharp
public void MultiBFS(List<Node> startNodes)
{
    var queue = new Queue<(Node node, int distance)>();
    var visited = new HashSet<Node>();
    
    // Start from multiple sources simultaneously
    foreach (var start in startNodes)
    {
        queue.Enqueue((start, 0));
        visited.Add(start);
    }
    
    while (queue.Count > 0)
    {
        var (current, distance) = queue.Dequeue();
        
        // Process node with its distance
        current.Distance = distance;
        
        foreach (var neighbor in current.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                visited.Add(neighbor);
                queue.Enqueue((neighbor, distance + 1));
            }
        }
    }
}
```

## Common Patterns in AOC

### Pattern 1: Find All Reachable Cells
```csharp
public HashSet<(int x, int y)> FindReachableCells(char[,] grid, int startX, int startY)
{
    var reachable = new HashSet<(int x, int y)>();
    var queue = new Queue<(int x, int y)>();
    var visited = new HashSet<(int x, int y)>();
    
    queue.Enqueue((startX, startY));
    visited.Add((startX, startY));
    
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    while (queue.Count > 0)
    {
        var (x, y) = queue.Dequeue();
        reachable.Add((x, y));
        
        foreach (var (dx, dy) in directions)
        {
            int newX = x + dx, newY = y + dy;
            
            if (IsValid(grid, newX, newY) && !visited.Contains((newX, newY)))
            {
                visited.Add((newX, newY));
                queue.Enqueue((newX, newY));
            }
        }
    }
    
    return reachable;
}
```

### Pattern 2: Level-by-Level Processing
```csharp
public void BFSByLevels(Node start)
{
    var queue = new Queue<Node>();
    var visited = new HashSet<Node>();
    
    queue.Enqueue(start);
    visited.Add(start);
    int level = 0;
    
    while (queue.Count > 0)
    {
        int levelSize = queue.Count;
        Console.WriteLine($"Level {level}:");
        
        // Process all nodes at current level
        for (int i = 0; i < levelSize; i++)
        {
            var current = queue.Dequeue();
            Console.WriteLine($"  {current.Value}");
            
            foreach (var neighbor in current.Neighbors)
            {
                if (!visited.Contains(neighbor))
                {
                    visited.Add(neighbor);
                    queue.Enqueue(neighbor);
                }
            }
        }
        
        level++;
    }
}
```

## Tips for AOC
1. **Always check bounds** when working with grids
2. **Use tuples** for coordinates: `(int x, int y)`
3. **Remember to mark as visited** when enqueuing (not when dequeuing)
4. **For shortest path**, BFS guarantees the first time you reach a node is the shortest
5. **Multi-source BFS** is great for "spreading" from multiple starting points