# A* (A-Star) Pathfinding

## What It Is
A* is an extension of Dijkstra's algorithm that uses a heuristic function to guide the search toward the goal more efficiently. It combines the guaranteed optimality of Dijkstra with the efficiency of greedy best-first search.

## When to Use It
- **Shortest path with known target location**
- **Game AI pathfinding** (NPCs, player movement)
- **GPS navigation** with estimated distances
- **Puzzle solving** with goal states
- **AOC Examples**: Grid pathfinding when you know the destination, maze solving, robot navigation

## How It Works
1. Maintain three values for each node:
   - g(n): Actual cost from start to node n
   - h(n): Heuristic estimate from node n to goal
   - f(n): g(n) + h(n) (estimated total cost)
2. Use priority queue ordered by f(n) values
3. Always explore the node with lowest f(n) first
4. Continue until goal is reached

## Key Properties
- **Optimal** if heuristic is admissible (never overestimates)
- **Time**: O(b^d) in worst case, often much better in practice
- **Space**: O(b^d) for storing open and closed sets
- **Faster than Dijkstra** when you have a good heuristic
- **Reduces to Dijkstra** when h(n) = 0

## C# Implementation

### Basic A* Template
```csharp
public class AStarNode
{
    public int X { get; set; }
    public int Y { get; set; }
    public int G { get; set; } // Actual cost from start
    public int H { get; set; } // Heuristic cost to goal
    public int F => G + H;     // Total estimated cost
    public AStarNode Parent { get; set; }
    
    public override bool Equals(object obj) =>
        obj is AStarNode node && node.X == X && node.Y == Y;
        
    public override int GetHashCode() => 
        HashCode.Combine(X, Y);
}

public List<AStarNode> AStar(AStarNode start, AStarNode goal, Func<AStarNode, AStarNode, int> heuristic)
{
    var openSet = new PriorityQueue<AStarNode, int>();
    var closedSet = new HashSet<AStarNode>();
    var gScores = new Dictionary<AStarNode, int>();
    
    start.G = 0;
    start.H = heuristic(start, goal);
    gScores[start] = 0;
    
    openSet.Enqueue(start, start.F);
    
    while (openSet.Count > 0)
    {
        var current = openSet.Dequeue();
        
        if (current.Equals(goal))
            return ReconstructPath(current);
            
        closedSet.Add(current);
        
        foreach (var neighbor in GetNeighbors(current))
        {
            if (closedSet.Contains(neighbor))
                continue;
                
            int tentativeG = current.G + GetMoveCost(current, neighbor);
            
            if (!gScores.ContainsKey(neighbor) || tentativeG < gScores[neighbor])
            {
                neighbor.Parent = current;
                neighbor.G = tentativeG;
                neighbor.H = heuristic(neighbor, goal);
                gScores[neighbor] = tentativeG;
                
                openSet.Enqueue(neighbor, neighbor.F);
            }
        }
    }
    
    return null; // No path found
}

private List<AStarNode> ReconstructPath(AStarNode node)
{
    var path = new List<AStarNode>();
    
    while (node != null)
    {
        path.Add(node);
        node = node.Parent;
    }
    
    path.Reverse();
    return path;
}
```

### Grid-Based A* (Most Common)
```csharp
public List<(int x, int y)> AStarGrid(char[,] grid, (int x, int y) start, (int x, int y) goal)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    var openSet = new PriorityQueue<AStarNode, int>();
    var closedSet = new HashSet<(int, int)>();
    var gScores = new Dictionary<(int, int), int>();
    var parents = new Dictionary<(int, int), (int, int)>();
    
    var startNode = new AStarNode 
    { 
        X = start.x, 
        Y = start.y, 
        G = 0, 
        H = ManhattanDistance(start, goal) 
    };
    
    gScores[start] = 0;
    openSet.Enqueue(startNode, startNode.F);
    
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    while (openSet.Count > 0)
    {
        var current = openSet.Dequeue();
        var currentPos = (current.X, current.Y);
        
        if (currentPos == goal)
            return ReconstructGridPath(parents, start, goal);
            
        closedSet.Add(currentPos);
        
        foreach (var (dx, dy) in directions)
        {
            int newX = current.X + dx;
            int newY = current.Y + dy;
            var neighbor = (newX, newY);
            
            // Check bounds and obstacles
            if (newX < 0 || newX >= rows || 
                newY < 0 || newY >= cols || 
                grid[newX, newY] == '#' || 
                closedSet.Contains(neighbor))
                continue;
            
            int tentativeG = current.G + 1; // Assume unit cost
            
            if (!gScores.ContainsKey(neighbor) || tentativeG < gScores[neighbor])
            {
                parents[neighbor] = currentPos;
                gScores[neighbor] = tentativeG;
                
                var neighborNode = new AStarNode 
                { 
                    X = newX, 
                    Y = newY, 
                    G = tentativeG, 
                    H = ManhattanDistance(neighbor, goal) 
                };
                
                openSet.Enqueue(neighborNode, neighborNode.F);
            }
        }
    }
    
    return null; // No path found
}

private int ManhattanDistance((int x, int y) a, (int x, int y) b)
{
    return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
}

private List<(int x, int y)> ReconstructGridPath(
    Dictionary<(int, int), (int, int)> parents, 
    (int x, int y) start, 
    (int x, int y) goal)
{
    var path = new List<(int x, int y)>();
    var current = goal;
    
    while (current != start)
    {
        path.Add(current);
        current = parents[current];
    }
    
    path.Add(start);
    path.Reverse();
    return path;
}
```

### Different Heuristic Functions
```csharp
// Manhattan Distance (L1) - for 4-directional movement
public int ManhattanDistance((int x, int y) a, (int x, int y) b)
{
    return Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y);
}

// Euclidean Distance (L2) - for any direction movement
public double EuclideanDistance((int x, int y) a, (int x, int y) b)
{
    int dx = a.x - b.x;
    int dy = a.y - b.y;
    return Math.Sqrt(dx * dx + dy * dy);
}

// Chebyshev Distance (L∞) - for 8-directional movement
public int ChebyshevDistance((int x, int y) a, (int x, int y) b)
{
    return Math.Max(Math.Abs(a.x - b.x), Math.Abs(a.y - b.y));
}

// Diagonal Distance - for 8-directional with different costs
public double DiagonalDistance((int x, int y) a, (int x, int y) b)
{
    int dx = Math.Abs(a.x - b.x);
    int dy = Math.Abs(a.y - b.y);
    return Math.Max(dx, dy) + (Math.Sqrt(2) - 1) * Math.Min(dx, dy);
}
```

### A* with Variable Costs
```csharp
public List<(int x, int y)> AStarWithCosts(int[,] costGrid, (int x, int y) start, (int x, int y) goal)
{
    int rows = costGrid.GetLength(0);
    int cols = costGrid.GetLength(1);
    
    var openSet = new PriorityQueue<AStarNode, int>();
    var closedSet = new HashSet<(int, int)>();
    var gScores = new Dictionary<(int, int), int>();
    var parents = new Dictionary<(int, int), (int, int)>();
    
    gScores[start] = 0;
    var startNode = new AStarNode 
    { 
        X = start.x, 
        Y = start.y, 
        G = 0, 
        H = ManhattanDistance(start, goal) 
    };
    openSet.Enqueue(startNode, startNode.F);
    
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    while (openSet.Count > 0)
    {
        var current = openSet.Dequeue();
        var currentPos = (current.X, current.Y);
        
        if (currentPos == goal)
            return ReconstructGridPath(parents, start, goal);
            
        closedSet.Add(currentPos);
        
        foreach (var (dx, dy) in directions)
        {
            int newX = current.X + dx;
            int newY = current.Y + dy;
            var neighbor = (newX, newY);
            
            if (newX < 0 || newX >= rows || 
                newY < 0 || newY >= cols || 
                costGrid[newX, newY] == -1 || // Obstacle
                closedSet.Contains(neighbor))
                continue;
            
            int moveCost = costGrid[newX, newY];
            int tentativeG = current.G + moveCost;
            
            if (!gScores.ContainsKey(neighbor) || tentativeG < gScores[neighbor])
            {
                parents[neighbor] = currentPos;
                gScores[neighbor] = tentativeG;
                
                var neighborNode = new AStarNode 
                { 
                    X = newX, 
                    Y = newY, 
                    G = tentativeG, 
                    H = ManhattanDistance(neighbor, goal) 
                };
                
                openSet.Enqueue(neighborNode, neighborNode.F);
            }
        }
    }
    
    return null;
}
```

## Advanced Patterns

### Pattern 1: Bidirectional A*
```csharp
public List<AStarNode> BidirectionalAStar(AStarNode start, AStarNode goal)
{
    var forwardOpen = new PriorityQueue<AStarNode, int>();
    var backwardOpen = new PriorityQueue<AStarNode, int>();
    var forwardClosed = new HashSet<AStarNode>();
    var backwardClosed = new HashSet<AStarNode>();
    var meetingPoint = new Dictionary<AStarNode, (AStarNode forward, AStarNode backward)>();
    
    forwardOpen.Enqueue(start, start.F);
    backwardOpen.Enqueue(goal, goal.F);
    
    while (forwardOpen.Count > 0 && backwardOpen.Count > 0)
    {
        // Expand forward
        if (forwardOpen.Count > 0)
        {
            var current = forwardOpen.Dequeue();
            forwardClosed.Add(current);
            
            if (backwardClosed.Contains(current))
            {
                // Paths met!
                return ReconstructBidirectionalPath(meetingPoint[current]);
            }
            
            // Continue forward expansion...
        }
        
        // Expand backward
        if (backwardOpen.Count > 0)
        {
            var current = backwardOpen.Dequeue();
            backwardClosed.Add(current);
            
            if (forwardClosed.Contains(current))
            {
                // Paths met!
                return ReconstructBidirectionalPath(meetingPoint[current]);
            }
            
            // Continue backward expansion...
        }
    }
    
    return null;
}
```

### Pattern 2: A* with Dynamic Obstacles
```csharp
public class TimeSpaceNode
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Time { get; set; }
    public int G { get; set; }
    public int H { get; set; }
    public int F => G + H;
    public TimeSpaceNode Parent { get; set; }
}

public List<TimeSpaceNode> AStarTimeSpace(
    (int x, int y) start, 
    (int x, int y) goal, 
    Func<int, int, int, bool> isObstacle)
{
    var openSet = new PriorityQueue<TimeSpaceNode, int>();
    var closedSet = new HashSet<(int x, int y, int time)>();
    
    var startNode = new TimeSpaceNode 
    { 
        X = start.x, 
        Y = start.y, 
        Time = 0, 
        G = 0, 
        H = ManhattanDistance(start, goal) 
    };
    
    openSet.Enqueue(startNode, startNode.F);
    
    while (openSet.Count > 0)
    {
        var current = openSet.Dequeue();
        var currentState = (current.X, current.Y, current.Time);
        
        if ((current.X, current.Y) == goal)
            return ReconstructTimeSpacePath(current);
            
        if (closedSet.Contains(currentState))
            continue;
            
        closedSet.Add(currentState);
        
        // Try all moves (including waiting)
        var moves = new[] { (-1, 0), (1, 0), (0, -1), (0, 1), (0, 0) };
        
        foreach (var (dx, dy) in moves)
        {
            int newX = current.X + dx;
            int newY = current.Y + dy;
            int newTime = current.Time + 1;
            
            if (!isObstacle(newX, newY, newTime))
            {
                var neighbor = new TimeSpaceNode 
                { 
                    X = newX, 
                    Y = newY, 
                    Time = newTime, 
                    G = current.G + 1, 
                    H = ManhattanDistance((newX, newY), goal),
                    Parent = current
                };
                
                openSet.Enqueue(neighbor, neighbor.F);
            }
        }
    }
    
    return null;
}
```

## Common AOC Patterns

### Pattern 1: Multi-Goal A*
```csharp
public int ShortestPathVisitingAll(char[,] grid, (int x, int y) start, List<(int x, int y)> goals)
{
    // Use state that includes which goals have been visited
    var openSet = new PriorityQueue<MultiGoalState, int>();
    var closedSet = new HashSet<MultiGoalState>();
    
    var startState = new MultiGoalState 
    { 
        X = start.x, 
        Y = start.y, 
        VisitedGoals = 0, // Bitmask
        G = 0,
        H = MinDistanceToUnvisited(start, goals, 0)
    };
    
    openSet.Enqueue(startState, startState.F);
    
    int allGoalsVisited = (1 << goals.Count) - 1;
    
    while (openSet.Count > 0)
    {
        var current = openSet.Dequeue();
        
        if (current.VisitedGoals == allGoalsVisited)
            return current.G; // All goals visited
            
        if (closedSet.Contains(current))
            continue;
            
        closedSet.Add(current);
        
        // Expand neighbors...
    }
    
    return -1;
}
```

### Pattern 2: Weighted Heuristic
```csharp
// For faster but potentially suboptimal paths
public int WeightedHeuristic((int x, int y) current, (int x, int y) goal, double weight = 1.5)
{
    return (int)(weight * ManhattanDistance(current, goal));
}
```

## A* vs Other Algorithms

| Algorithm | Best For | Optimality |
|-----------|----------|------------|
| BFS | Unweighted, no specific goal | Optimal |
| Dijkstra | Weighted, multiple goals | Optimal |
| A* | Weighted, single known goal | Optimal (with admissible heuristic) |
| Greedy Best-First | Fast approximate solutions | Not optimal |

## Tips for AOC
1. **Choose the right heuristic** for your movement constraints
2. **A* is overkill** if all edges have equal weight (use BFS)
3. **Ensure heuristic is admissible** (never overestimates) for optimal results
4. **Consider state space carefully** - sometimes position isn't enough
5. **Use early termination** when you reach the goal
6. **Memory can be an issue** for large state spaces
7. **Manhattan distance** is perfect for grid-based problems with 4-directional movement