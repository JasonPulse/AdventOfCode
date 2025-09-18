# Dijkstra's Algorithm

## What It Is
Dijkstra's algorithm finds the shortest path from a source node to all other nodes in a weighted graph with non-negative edge weights. It's like BFS but considers edge weights, always exploring the closest unvisited node first.

## When to Use It
- **Shortest path in weighted graphs** (edges have costs/distances)
- **Finding minimum cost** to reach destinations
- **Network routing protocols**
- **GPS navigation systems**
- **AOC Examples**: Grid movement with costs, resource optimization, pathfinding with varying terrain costs

## How It Works
1. Set distance to source as 0, all others as infinity
2. Add all nodes to a priority queue (min-heap)
3. While queue is not empty:
   - Extract node with minimum distance
   - For each neighbor, try to relax the distance
   - If shorter path found, update distance and queue
4. Result: shortest distances from source to all nodes

## Key Properties
- **Guarantees optimal solution** for non-negative weights
- **Time**: O((V + E) log V) with binary heap, O(V²) with array
- **Space**: O(V) for distances and priority queue
- **Greedy algorithm** - makes locally optimal choices
- **Similar to BFS** but uses priority queue instead of regular queue

## C# Implementation

### Basic Dijkstra Template
```csharp
public class Node
{
    public int Id { get; set; }
    public List<Edge> Neighbors { get; set; } = new();
}

public class Edge
{
    public Node Target { get; set; }
    public int Weight { get; set; }
}

public Dictionary<Node, int> Dijkstra(Node source, List<Node> allNodes)
{
    var distances = new Dictionary<Node, int>();
    var visited = new HashSet<Node>();
    var priorityQueue = new PriorityQueue<Node, int>();
    
    // Initialize distances
    foreach (var node in allNodes)
    {
        distances[node] = node == source ? 0 : int.MaxValue;
    }
    
    priorityQueue.Enqueue(source, 0);
    
    while (priorityQueue.Count > 0)
    {
        var current = priorityQueue.Dequeue();
        
        if (visited.Contains(current))
            continue;
            
        visited.Add(current);
        
        // Relax all neighbors
        foreach (var edge in current.Neighbors)
        {
            var neighbor = edge.Target;
            int newDistance = distances[current] + edge.Weight;
            
            if (newDistance < distances[neighbor])
            {
                distances[neighbor] = newDistance;
                priorityQueue.Enqueue(neighbor, newDistance);
            }
        }
    }
    
    return distances;
}
```

### Dijkstra with Path Reconstruction
```csharp
public class DijkstraResult
{
    public Dictionary<Node, int> Distances { get; set; }
    public Dictionary<Node, Node> Previous { get; set; }
}

public DijkstraResult DijkstraWithPath(Node source, List<Node> allNodes)
{
    var distances = new Dictionary<Node, int>();
    var previous = new Dictionary<Node, Node>();
    var visited = new HashSet<Node>();
    var priorityQueue = new PriorityQueue<Node, int>();
    
    // Initialize
    foreach (var node in allNodes)
    {
        distances[node] = node == source ? 0 : int.MaxValue;
        previous[node] = null;
    }
    
    priorityQueue.Enqueue(source, 0);
    
    while (priorityQueue.Count > 0)
    {
        var current = priorityQueue.Dequeue();
        
        if (visited.Contains(current))
            continue;
            
        visited.Add(current);
        
        foreach (var edge in current.Neighbors)
        {
            var neighbor = edge.Target;
            int newDistance = distances[current] + edge.Weight;
            
            if (newDistance < distances[neighbor])
            {
                distances[neighbor] = newDistance;
                previous[neighbor] = current;
                priorityQueue.Enqueue(neighbor, newDistance);
            }
        }
    }
    
    return new DijkstraResult 
    { 
        Distances = distances, 
        Previous = previous 
    };
}

public List<Node> ReconstructPath(Node target, Dictionary<Node, Node> previous)
{
    var path = new List<Node>();
    var current = target;
    
    while (current != null)
    {
        path.Add(current);
        current = previous[current];
    }
    
    path.Reverse();
    return path;
}
```

### Grid-Based Dijkstra (Common in AOC)
```csharp
public int DijkstraGrid(int[,] grid, (int x, int y) start, (int x, int y) end)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    var distances = new int[rows, cols];
    var visited = new bool[rows, cols];
    var priorityQueue = new PriorityQueue<(int x, int y), int>();
    
    // Initialize distances
    for (int i = 0; i < rows; i++)
    {
        for (int j = 0; j < cols; j++)
        {
            distances[i, j] = int.MaxValue;
        }
    }
    
    distances[start.x, start.y] = 0;
    priorityQueue.Enqueue(start, 0);
    
    var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) };
    
    while (priorityQueue.Count > 0)
    {
        var (x, y) = priorityQueue.Dequeue();
        
        if (visited[x, y])
            continue;
            
        visited[x, y] = true;
        
        // Early termination if we reached the end
        if ((x, y) == end)
            return distances[x, y];
        
        // Check all 4 directions
        foreach (var (dx, dy) in directions)
        {
            int newX = x + dx;
            int newY = y + dy;
            
            if (newX >= 0 && newX < rows && 
                newY >= 0 && newY < cols && 
                !visited[newX, newY])
            {
                int moveCost = grid[newX, newY]; // Cost to enter this cell
                int newDistance = distances[x, y] + moveCost;
                
                if (newDistance < distances[newX, newY])
                {
                    distances[newX, newY] = newDistance;
                    priorityQueue.Enqueue((newX, newY), newDistance);
                }
            }
        }
    }
    
    return distances[end.x, end.y];
}
```

### Single Target Optimization
```csharp
public int DijkstraToTarget(Node source, Node target)
{
    var distances = new Dictionary<Node, int>();
    var visited = new HashSet<Node>();
    var priorityQueue = new PriorityQueue<Node, int>();
    
    distances[source] = 0;
    priorityQueue.Enqueue(source, 0);
    
    while (priorityQueue.Count > 0)
    {
        var current = priorityQueue.Dequeue();
        
        if (visited.Contains(current))
            continue;
            
        if (current == target)
            return distances[current]; // Early termination
            
        visited.Add(current);
        
        foreach (var edge in current.Neighbors)
        {
            var neighbor = edge.Target;
            int newDistance = distances.GetValueOrDefault(current, int.MaxValue) + edge.Weight;
            
            if (newDistance < distances.GetValueOrDefault(neighbor, int.MaxValue))
            {
                distances[neighbor] = newDistance;
                priorityQueue.Enqueue(neighbor, newDistance);
            }
        }
    }
    
    return distances.GetValueOrDefault(target, -1); // Not found
}
```

## Advanced Patterns

### Pattern 1: Multiple Start Points
```csharp
public Dictionary<Node, int> MultiSourceDijkstra(List<Node> sources, List<Node> allNodes)
{
    var distances = new Dictionary<Node, int>();
    var visited = new HashSet<Node>();
    var priorityQueue = new PriorityQueue<Node, int>();
    
    // Initialize all sources with distance 0
    foreach (var node in allNodes)
    {
        distances[node] = sources.Contains(node) ? 0 : int.MaxValue;
    }
    
    foreach (var source in sources)
    {
        priorityQueue.Enqueue(source, 0);
    }
    
    // Standard Dijkstra from here...
    while (priorityQueue.Count > 0)
    {
        var current = priorityQueue.Dequeue();
        
        if (visited.Contains(current))
            continue;
            
        visited.Add(current);
        
        foreach (var edge in current.Neighbors)
        {
            var neighbor = edge.Target;
            int newDistance = distances[current] + edge.Weight;
            
            if (newDistance < distances[neighbor])
            {
                distances[neighbor] = newDistance;
                priorityQueue.Enqueue(neighbor, newDistance);
            }
        }
    }
    
    return distances;
}
```

### Pattern 2: State-Based Dijkstra
```csharp
public class State
{
    public int X { get; set; }
    public int Y { get; set; }
    public int Keys { get; set; } // Bitmask for collected keys
    
    public override bool Equals(object obj) => 
        obj is State s && s.X == X && s.Y == Y && s.Keys == Keys;
        
    public override int GetHashCode() => 
        HashCode.Combine(X, Y, Keys);
}

public int DijkstraWithState(State start, Func<State, bool> isTarget)
{
    var distances = new Dictionary<State, int>();
    var visited = new HashSet<State>();
    var priorityQueue = new PriorityQueue<State, int>();
    
    distances[start] = 0;
    priorityQueue.Enqueue(start, 0);
    
    while (priorityQueue.Count > 0)
    {
        var current = priorityQueue.Dequeue();
        
        if (visited.Contains(current))
            continue;
            
        if (isTarget(current))
            return distances[current];
            
        visited.Add(current);
        
        foreach (var nextState in GetNextStates(current))
        {
            int moveCost = GetMoveCost(current, nextState);
            int newDistance = distances[current] + moveCost;
            
            if (newDistance < distances.GetValueOrDefault(nextState, int.MaxValue))
            {
                distances[nextState] = newDistance;
                priorityQueue.Enqueue(nextState, newDistance);
            }
        }
    }
    
    return -1; // Not found
}
```

### Pattern 3: Reverse Dijkstra
```csharp
// Sometimes it's easier to run Dijkstra backwards from the target
public Dictionary<Node, int> ReverseDijkstra(Node target, List<Node> allNodes)
{
    // Build reverse graph
    var reverseGraph = new Dictionary<Node, List<Edge>>();
    
    foreach (var node in allNodes)
    {
        reverseGraph[node] = new List<Edge>();
    }
    
    foreach (var node in allNodes)
    {
        foreach (var edge in node.Neighbors)
        {
            reverseGraph[edge.Target].Add(new Edge 
            { 
                Target = node, 
                Weight = edge.Weight 
            });
        }
    }
    
    // Run Dijkstra on reverse graph
    return DijkstraReverse(target, reverseGraph);
}
```

## Common AOC Patterns

### Pattern 1: Grid with Movement Costs
```csharp
public int MinimumRiskPath(int[,] riskLevels)
{
    int rows = riskLevels.GetLength(0);
    int cols = riskLevels.GetLength(1);
    
    return DijkstraGrid(riskLevels, (0, 0), (rows - 1, cols - 1));
}
```

### Pattern 2: Resource Management
```csharp
public class ResourceState
{
    public int Position { get; set; }
    public int Fuel { get; set; }
    public int Time { get; set; }
}

public int MinimumCost(ResourceState start, Func<ResourceState, bool> isGoal)
{
    var distances = new Dictionary<ResourceState, int>();
    var priorityQueue = new PriorityQueue<ResourceState, int>();
    
    distances[start] = 0;
    priorityQueue.Enqueue(start, 0);
    
    while (priorityQueue.Count > 0)
    {
        var current = priorityQueue.Dequeue();
        
        if (isGoal(current))
            return distances[current];
        
        foreach (var next in GetPossibleMoves(current))
        {
            int cost = CalculateCost(current, next);
            int newDistance = distances[current] + cost;
            
            if (newDistance < distances.GetValueOrDefault(next, int.MaxValue))
            {
                distances[next] = newDistance;
                priorityQueue.Enqueue(next, newDistance);
            }
        }
    }
    
    return -1;
}
```

## Performance Tips

### Custom Priority Queue (if needed)
```csharp
public class SimplePriorityQueue<T>
{
    private List<(T item, int priority)> _heap = new();
    
    public void Enqueue(T item, int priority)
    {
        _heap.Add((item, priority));
        HeapifyUp(_heap.Count - 1);
    }
    
    public T Dequeue()
    {
        if (_heap.Count == 0)
            throw new InvalidOperationException("Queue is empty");
            
        var result = _heap[0].item;
        _heap[0] = _heap[_heap.Count - 1];
        _heap.RemoveAt(_heap.Count - 1);
        
        if (_heap.Count > 0)
            HeapifyDown(0);
            
        return result;
    }
    
    // ... heap operations
}
```

## Dijkstra vs Other Algorithms

| Algorithm | Use Case | Time Complexity |
|-----------|----------|-----------------|
| BFS | Unweighted shortest path | O(V + E) |
| Dijkstra | Weighted shortest path (non-negative) | O((V + E) log V) |
| Bellman-Ford | Weighted shortest path (with negative edges) | O(VE) |
| A* | Weighted shortest path with heuristic | O((V + E) log V) |

## Tips for AOC
1. **Use when edge weights matter** - if all weights are 1, use BFS instead
2. **Early termination** when you only need distance to one target
3. **State compression** for complex state spaces
4. **Consider reverse Dijkstra** if you have one target and many sources
5. **Grid problems** often map directly to Dijkstra with movement costs
6. **Watch for integer overflow** with large distances
7. **PriorityQueue** in .NET 6+ is perfect for this algorithm