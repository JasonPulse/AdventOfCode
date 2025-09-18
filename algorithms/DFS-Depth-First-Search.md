# DFS (Depth-First Search)

## What It Is
DFS explores a graph or tree by going as deep as possible along each branch before backtracking. Think of it like exploring a maze by always taking the first path you see until you hit a dead end, then backtracking.

## When to Use It
- **Finding all paths** between two nodes
- **Cycle detection** in graphs
- **Topological sorting**
- **Connected components**
- **Tree traversal** (preorder, inorder, postorder)
- **Backtracking problems** (puzzles, combinations)
- **AOC Examples**: Maze exploration, recursive puzzles, pathfinding with constraints

## How It Works
1. Start at a node and mark it as visited
2. For each unvisited neighbor:
   - Recursively explore that neighbor
3. Backtrack when no more unvisited neighbors

## Key Properties
- **Does NOT guarantee shortest path** (unlike BFS)
- **Time**: O(V + E) where V = vertices, E = edges
- **Space**: O(V) for recursion stack or explicit stack
- **Uses a Stack** (LIFO - Last In, First Out) or recursion
- **Memory efficient** for deep searches

## C# Implementation

### Recursive DFS Template
```csharp
public void DFS(Node start)
{
    var visited = new HashSet<Node>();
    DFSHelper(start, visited);
}

private void DFSHelper(Node current, HashSet<Node> visited)
{
    visited.Add(current);
    
    // Process current node
    Console.WriteLine(current.Value);
    
    // Recursively visit all unvisited neighbors
    foreach (var neighbor in current.Neighbors)
    {
        if (!visited.Contains(neighbor))
        {
            DFSHelper(neighbor, visited);
        }
    }
}
```

### Iterative DFS (Using Stack)
```csharp
public void DFSIterative(Node start)
{
    var stack = new Stack<Node>();
    var visited = new HashSet<Node>();
    
    stack.Push(start);
    
    while (stack.Count > 0)
    {
        var current = stack.Pop();
        
        if (visited.Contains(current))
            continue;
            
        visited.Add(current);
        
        // Process current node
        Console.WriteLine(current.Value);
        
        // Add neighbors to stack (in reverse order for consistent behavior)
        foreach (var neighbor in current.Neighbors.Reverse())
        {
            if (!visited.Contains(neighbor))
            {
                stack.Push(neighbor);
            }
        }
    }
}
```

### DFS on 2D Grid
```csharp
public void DFSGrid(char[,] grid, int x, int y, bool[,] visited)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    // Check bounds and if already visited
    if (x < 0 || x >= rows || y < 0 || y >= cols || 
        visited[x, y] || grid[x, y] == '#')
        return;
    
    visited[x, y] = true;
    
    // Process current cell
    Console.WriteLine($"Visiting ({x}, {y}): {grid[x, y]}");
    
    // Explore all 4 directions
    DFSGrid(grid, x - 1, y, visited); // Up
    DFSGrid(grid, x + 1, y, visited); // Down
    DFSGrid(grid, x, y - 1, visited); // Left
    DFSGrid(grid, x, y + 1, visited); // Right
}
```

### DFS with Path Tracking
```csharp
public List<List<Node>> FindAllPaths(Node start, Node target)
{
    var allPaths = new List<List<Node>>();
    var currentPath = new List<Node>();
    var visited = new HashSet<Node>();
    
    DFSFindPaths(start, target, currentPath, visited, allPaths);
    return allPaths;
}

private void DFSFindPaths(Node current, Node target, 
                         List<Node> currentPath, 
                         HashSet<Node> visited, 
                         List<List<Node>> allPaths)
{
    currentPath.Add(current);
    visited.Add(current);
    
    if (current == target)
    {
        // Found a path - make a copy
        allPaths.Add(new List<Node>(currentPath));
    }
    else
    {
        foreach (var neighbor in current.Neighbors)
        {
            if (!visited.Contains(neighbor))
            {
                DFSFindPaths(neighbor, target, currentPath, visited, allPaths);
            }
        }
    }
    
    // Backtrack
    currentPath.RemoveAt(currentPath.Count - 1);
    visited.Remove(current);
}
```

### Connected Components
```csharp
public int CountConnectedComponents(List<Node> nodes)
{
    var visited = new HashSet<Node>();
    int componentCount = 0;
    
    foreach (var node in nodes)
    {
        if (!visited.Contains(node))
        {
            // Found a new component
            componentCount++;
            DFSComponent(node, visited);
        }
    }
    
    return componentCount;
}

private void DFSComponent(Node node, HashSet<Node> visited)
{
    visited.Add(node);
    
    foreach (var neighbor in node.Neighbors)
    {
        if (!visited.Contains(neighbor))
        {
            DFSComponent(neighbor, visited);
        }
    }
}
```

### Cycle Detection
```csharp
public bool HasCycle(List<Node> nodes)
{
    var visited = new HashSet<Node>();
    var recursionStack = new HashSet<Node>();
    
    foreach (var node in nodes)
    {
        if (!visited.Contains(node))
        {
            if (DFSHasCycle(node, visited, recursionStack))
                return true;
        }
    }
    
    return false;
}

private bool DFSHasCycle(Node node, HashSet<Node> visited, HashSet<Node> recursionStack)
{
    visited.Add(node);
    recursionStack.Add(node);
    
    foreach (var neighbor in node.Neighbors)
    {
        if (!visited.Contains(neighbor))
        {
            if (DFSHasCycle(neighbor, visited, recursionStack))
                return true;
        }
        else if (recursionStack.Contains(neighbor))
        {
            return true; // Back edge found - cycle detected
        }
    }
    
    recursionStack.Remove(node);
    return false;
}
```

## Common Patterns in AOC

### Pattern 1: Flood Fill / Region Marking
```csharp
public int FloodFillCount(char[,] grid, int startX, int startY, char targetChar)
{
    int count = 0;
    bool[,] visited = new bool[grid.GetLength(0), grid.GetLength(1)];
    
    FloodFillDFS(grid, startX, startY, targetChar, visited, ref count);
    return count;
}

private void FloodFillDFS(char[,] grid, int x, int y, char targetChar, 
                         bool[,] visited, ref int count)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    if (x < 0 || x >= rows || y < 0 || y >= cols || 
        visited[x, y] || grid[x, y] != targetChar)
        return;
    
    visited[x, y] = true;
    count++;
    
    // Explore 4 directions
    FloodFillDFS(grid, x - 1, y, targetChar, visited, ref count);
    FloodFillDFS(grid, x + 1, y, targetChar, visited, ref count);
    FloodFillDFS(grid, x, y - 1, targetChar, visited, ref count);
    FloodFillDFS(grid, x, y + 1, targetChar, visited, ref count);
}
```

### Pattern 2: Backtracking with Constraints
```csharp
public bool SolvePuzzle(int[,] puzzle, int row, int col)
{
    // Base case: reached end
    if (row == puzzle.GetLength(0))
        return true;
    
    // Move to next position
    int nextRow = (col == puzzle.GetLength(1) - 1) ? row + 1 : row;
    int nextCol = (col == puzzle.GetLength(1) - 1) ? 0 : col + 1;
    
    // If already filled, move to next
    if (puzzle[row, col] != 0)
        return SolvePuzzle(puzzle, nextRow, nextCol);
    
    // Try all possible values
    for (int value = 1; value <= 9; value++)
    {
        if (IsValidMove(puzzle, row, col, value))
        {
            puzzle[row, col] = value; // Make move
            
            if (SolvePuzzle(puzzle, nextRow, nextCol))
                return true;
            
            puzzle[row, col] = 0; // Backtrack
        }
    }
    
    return false;
}
```

### Pattern 3: Tree Traversals
```csharp
public class TreeNode
{
    public int Value;
    public TreeNode Left;
    public TreeNode Right;
}

// Preorder: Root -> Left -> Right
public void PreorderDFS(TreeNode root)
{
    if (root == null) return;
    
    Console.WriteLine(root.Value); // Process root
    PreorderDFS(root.Left);        // Visit left subtree
    PreorderDFS(root.Right);       // Visit right subtree
}

// Inorder: Left -> Root -> Right
public void InorderDFS(TreeNode root)
{
    if (root == null) return;
    
    InorderDFS(root.Left);         // Visit left subtree
    Console.WriteLine(root.Value); // Process root
    InorderDFS(root.Right);        // Visit right subtree
}

// Postorder: Left -> Right -> Root
public void PostorderDFS(TreeNode root)
{
    if (root == null) return;
    
    PostorderDFS(root.Left);       // Visit left subtree
    PostorderDFS(root.Right);      // Visit right subtree
    Console.WriteLine(root.Value); // Process root
}
```

## DFS vs BFS Comparison

| DFS | BFS |
|-----|-----|
| Uses Stack/Recursion | Uses Queue |
| Goes deep first | Goes wide first |
| Less memory for wide graphs | Less memory for deep graphs |
| Good for: paths, cycles, backtracking | Good for: shortest path, level processing |
| May get stuck in deep paths | Guarantees shortest path (unweighted) |

## Tips for AOC
1. **Use recursion** for clean tree/graph problems
2. **Use iterative + stack** to avoid stack overflow on deep graphs
3. **Always include bounds checking** for grids
4. **Remember to backtrack** in puzzle-solving problems
5. **DFS is perfect for "try all possibilities"** type problems
6. **Consider using visited sets** vs modifying the original data