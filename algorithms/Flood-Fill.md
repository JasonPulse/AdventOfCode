# Flood Fill

## What It Is
Flood fill is an algorithm that determines and fills connected areas of similar elements, starting from a seed point. Think of the paint bucket tool in image editing software - it colors all connected pixels of the same color.

## When to Use It
- **Connected component analysis** (finding regions/islands)
- **Image processing** (paint bucket, region detection)
- **Game mechanics** (revealing areas, clearing pieces)
- **Graph connectivity** (finding all reachable nodes)
- **AOC Examples**: Counting regions, marking territories, spreading effects, island counting

## How It Works
1. Start from a seed point
2. Check if current point matches the target criteria
3. Mark current point as processed/filled
4. Recursively or iteratively spread to all connected neighbors
5. Continue until all connected points are processed

## Key Properties
- **Time**: O(n) where n = number of cells in connected region
- **Space**: O(n) for recursion stack or queue
- **Can use DFS** (recursive) or **BFS** (iterative) approach
- **Naturally handles irregular shapes**

## C# Implementation

### Basic Recursive Flood Fill
```csharp
public void FloodFill(char[,] grid, int x, int y, char targetColor, char newColor)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    // Bounds check
    if (x < 0 || x >= rows || y < 0 || y >= cols)
        return;
    
    // Check if current cell matches target and isn't already the new color
    if (grid[x, y] != targetColor || grid[x, y] == newColor)
        return;
    
    // Fill current cell
    grid[x, y] = newColor;
    
    // Recursively fill neighbors (4-directional)
    FloodFill(grid, x - 1, y, targetColor, newColor); // Up
    FloodFill(grid, x + 1, y, targetColor, newColor); // Down
    FloodFill(grid, x, y - 1, targetColor, newColor); // Left
    FloodFill(grid, x, y + 1, targetColor, newColor); // Right
}
```

### Iterative Flood Fill (Stack-based)
```csharp
public void FloodFillIterative(char[,] grid, int startX, int startY, char targetColor, char newColor)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (startX < 0 || startX >= rows || startY < 0 || startY >= cols)
        return;
        
    if (grid[startX, startY] != targetColor || grid[startX, startY] == newColor)
        return;
    
    var stack = new Stack<(int x, int y)>();
    stack.Push((startX, startY));
    
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    while (stack.Count > 0)
    {
        var (x, y) = stack.Pop();
        
        // Check bounds and color
        if (x < 0 || x >= rows || y < 0 || y >= cols || 
            grid[x, y] != targetColor || grid[x, y] == newColor)
            continue;
        
        // Fill current cell
        grid[x, y] = newColor;
        
        // Add neighbors to stack
        foreach (var (dx, dy) in directions)
        {
            stack.Push((x + dx, y + dy));
        }
    }
}
```

### Queue-based Flood Fill (BFS style)
```csharp
public void FloodFillBFS(char[,] grid, int startX, int startY, char targetColor, char newColor)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (startX < 0 || startX >= rows || startY < 0 || startY >= cols)
        return;
        
    if (grid[startX, startY] != targetColor || grid[startX, startY] == newColor)
        return;
    
    var queue = new Queue<(int x, int y)>();
    var visited = new bool[rows, cols];
    
    queue.Enqueue((startX, startY));
    visited[startX, startY] = true;
    
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    while (queue.Count > 0)
    {
        var (x, y) = queue.Dequeue();
        
        // Fill current cell
        grid[x, y] = newColor;
        
        // Check neighbors
        foreach (var (dx, dy) in directions)
        {
            int newX = x + dx;
            int newY = y + dy;
            
            if (newX >= 0 && newX < rows && 
                newY >= 0 && newY < cols && 
                !visited[newX, newY] && 
                grid[newX, newY] == targetColor)
            {
                visited[newX, newY] = true;
                queue.Enqueue((newX, newY));
            }
        }
    }
}
```

### Counting Connected Components
```csharp
public int CountConnectedRegions(char[,] grid, char targetChar)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    bool[,] visited = new bool[rows, cols];
    int regionCount = 0;
    
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (grid[i, j] == targetChar && !visited[i, j])
            {
                regionCount++;
                FloodFillMarkVisited(grid, i, j, targetChar, visited);
            }
        }
    }
    
    return regionCount;
}

private void FloodFillMarkVisited(char[,] grid, int x, int y, char targetChar, bool[,] visited)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols || 
        visited[x, y] || grid[x, y] != targetChar)
        return;
    
    visited[x, y] = true;
    
    // Recursively mark connected cells
    FloodFillMarkVisited(grid, x - 1, y, targetChar, visited);
    FloodFillMarkVisited(grid, x + 1, y, targetChar, visited);
    FloodFillMarkVisited(grid, x, y - 1, targetChar, visited);
    FloodFillMarkVisited(grid, x, y + 1, targetChar, visited);
}
```

### Region Size Calculation
```csharp
public Dictionary<int, int> GetRegionSizes(char[,] grid, char targetChar)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    bool[,] visited = new bool[rows, cols];
    var regionSizes = new Dictionary<int, int>();
    int regionId = 0;
    
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (grid[i, j] == targetChar && !visited[i, j])
            {
                int size = FloodFillCountSize(grid, i, j, targetChar, visited);
                regionSizes[regionId] = size;
                regionId++;
            }
        }
    }
    
    return regionSizes;
}

private int FloodFillCountSize(char[,] grid, int x, int y, char targetChar, bool[,] visited)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols || 
        visited[x, y] || grid[x, y] != targetChar)
        return 0;
    
    visited[x, y] = true;
    int size = 1; // Count current cell
    
    // Add sizes from connected neighbors
    size += FloodFillCountSize(grid, x - 1, y, targetChar, visited);
    size += FloodFillCountSize(grid, x + 1, y, targetChar, visited);
    size += FloodFillCountSize(grid, x, y - 1, targetChar, visited);
    size += FloodFillCountSize(grid, x, y + 1, targetChar, visited);
    
    return size;
}
```

### 8-Directional Flood Fill
```csharp
public void FloodFill8Direction(char[,] grid, int x, int y, char targetColor, char newColor)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols)
        return;
    
    if (grid[x, y] != targetColor || grid[x, y] == newColor)
        return;
    
    grid[x, y] = newColor;
    
    // 8 directions: up, down, left, right, and 4 diagonals
    var directions = new[] 
    { 
        (-1, -1), (-1, 0), (-1, 1),
        (0, -1),           (0, 1),
        (1, -1),  (1, 0),  (1, 1)
    };
    
    foreach (var (dx, dy) in directions)
    {
        FloodFill8Direction(grid, x + dx, y + dy, targetColor, newColor);
    }
}
```

## Advanced Patterns

### Pattern 1: Conditional Flood Fill
```csharp
public void ConditionalFloodFill(char[,] grid, int x, int y, Func<char, bool> shouldFill, char newColor)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols)
        return;
    
    if (!shouldFill(grid[x, y]) || grid[x, y] == newColor)
        return;
    
    grid[x, y] = newColor;
    
    ConditionalFloodFill(grid, x - 1, y, shouldFill, newColor);
    ConditionalFloodFill(grid, x + 1, y, shouldFill, newColor);
    ConditionalFloodFill(grid, x, y - 1, shouldFill, newColor);
    ConditionalFloodFill(grid, x, y + 1, shouldFill, newColor);
}

// Usage
FloodFillConditional(grid, startX, startY, c => c == '.' || c == 'o', '#');
```

### Pattern 2: Multi-Source Flood Fill
```csharp
public void MultiSourceFloodFill(char[,] grid, List<(int x, int y)> sources, char targetColor, char newColor)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    bool[,] visited = new bool[rows, cols];
    var queue = new Queue<(int x, int y)>();
    
    // Add all sources to queue
    foreach (var (x, y) in sources)
    {
        if (x >= 0 && x < rows && y >= 0 && y < cols && 
            grid[x, y] == targetColor && !visited[x, y])
        {
            queue.Enqueue((x, y));
            visited[x, y] = true;
        }
    }
    
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    while (queue.Count > 0)
    {
        var (x, y) = queue.Dequeue();
        grid[x, y] = newColor;
        
        foreach (var (dx, dy) in directions)
        {
            int newX = x + dx;
            int newY = y + dy;
            
            if (newX >= 0 && newX < rows && 
                newY >= 0 && newY < cols && 
                !visited[newX, newY] && 
                grid[newX, newY] == targetColor)
            {
                visited[newX, newY] = true;
                queue.Enqueue((newX, newY));
            }
        }
    }
}
```

### Pattern 3: Boundary-Aware Flood Fill
```csharp
public List<(int x, int y)> FloodFillWithBoundary(char[,] grid, int startX, int startY, char targetColor)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    var filled = new List<(int x, int y)>();
    var boundary = new List<(int x, int y)>();
    bool[,] visited = new bool[rows, cols];
    
    FloodFillTrackBoundary(grid, startX, startY, targetColor, visited, filled, boundary);
    
    return boundary;
}

private void FloodFillTrackBoundary(char[,] grid, int x, int y, char targetColor, 
                                   bool[,] visited, List<(int, int)> filled, List<(int, int)> boundary)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols || visited[x, y])
        return;
    
    if (grid[x, y] != targetColor)
    {
        boundary.Add((x, y));
        return;
    }
    
    visited[x, y] = true;
    filled.Add((x, y));
    
    FloodFillTrackBoundary(grid, x - 1, y, targetColor, visited, filled, boundary);
    FloodFillTrackBoundary(grid, x + 1, y, targetColor, visited, filled, boundary);
    FloodFillTrackBoundary(grid, x, y - 1, targetColor, visited, filled, boundary);
    FloodFillTrackBoundary(grid, x, y + 1, targetColor, visited, filled, boundary);
}
```

## Common AOC Patterns

### Pattern 1: Island Counting
```csharp
public int CountIslands(char[,] grid)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    bool[,] visited = new bool[rows, cols];
    int islandCount = 0;
    
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (grid[i, j] == '1' && !visited[i, j]) // '1' represents land
            {
                islandCount++;
                FloodFillMarkVisited(grid, i, j, '1', visited);
            }
        }
    }
    
    return islandCount;
}
```

### Pattern 2: Largest Region
```csharp
public int FindLargestRegion(char[,] grid, char targetChar)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    bool[,] visited = new bool[rows, cols];
    int maxSize = 0;
    
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (grid[i, j] == targetChar && !visited[i, j])
            {
                int size = FloodFillCountSize(grid, i, j, targetChar, visited);
                maxSize = Math.Max(maxSize, size);
            }
        }
    }
    
    return maxSize;
}
```

### Pattern 3: Perimeter Calculation
```csharp
public int CalculatePerimeter(char[,] grid, int startX, int startY, char targetChar)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    bool[,] visited = new bool[rows, cols];
    
    return FloodFillPerimeter(grid, startX, startY, targetChar, visited);
}

private int FloodFillPerimeter(char[,] grid, int x, int y, char targetChar, bool[,] visited)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols || grid[x, y] != targetChar)
        return 1; // This is a boundary edge
    
    if (visited[x, y])
        return 0; // Already processed
    
    visited[x, y] = true;
    int perimeter = 0;
    
    // Check all 4 directions
    perimeter += FloodFillPerimeter(grid, x - 1, y, targetChar, visited);
    perimeter += FloodFillPerimeter(grid, x + 1, y, targetChar, visited);
    perimeter += FloodFillPerimeter(grid, x, y - 1, targetChar, visited);
    perimeter += FloodFillPerimeter(grid, x, y + 1, targetChar, visited);
    
    return perimeter;
}
```

### Pattern 4: Region Labeling
```csharp
public int[,] LabelRegions(char[,] grid, char targetChar)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    int[,] labels = new int[rows, cols];
    int currentLabel = 1;
    
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            if (grid[i, j] == targetChar && labels[i, j] == 0)
            {
                FloodFillLabel(grid, i, j, targetChar, labels, currentLabel);
                currentLabel++;
            }
        }
    }
    
    return labels;
}

private void FloodFillLabel(char[,] grid, int x, int y, char targetChar, int[,] labels, int label)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols || 
        grid[x, y] != targetChar || labels[x, y] != 0)
        return;
    
    labels[x, y] = label;
    
    FloodFillLabel(grid, x - 1, y, targetChar, labels, label);
    FloodFillLabel(grid, x + 1, y, targetChar, labels, label);
    FloodFillLabel(grid, x, y - 1, targetChar, labels, label);
    FloodFillLabel(grid, x, y + 1, targetChar, labels, label);
}
```

## Performance Considerations

### Stack Overflow Prevention
```csharp
// For very large regions, use iterative approach
public void SafeFloodFill(char[,] grid, int startX, int startY, char targetColor, char newColor)
{
    if (EstimateRegionSize(grid, startX, startY, targetColor) > 10000)
    {
        FloodFillIterative(grid, startX, startY, targetColor, newColor);
    }
    else
    {
        FloodFill(grid, startX, startY, targetColor, newColor);
    }
}
```

## Tips for AOC
1. **Choose recursive vs iterative** based on expected region size
2. **Use visited array** to avoid infinite loops and improve performance
3. **Consider 4-directional vs 8-directional** connectivity
4. **Flood fill is perfect** for "spreading" or "infection" type problems
5. **Combine with other algorithms** like BFS for multi-step processes
6. **Remember edge cases** like empty grids or single-cell regions
7. **Track additional info** during flood fill (size, perimeter, boundary) for efficiency