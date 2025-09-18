# Advent of Code Algorithms Reference

A comprehensive guide to algorithms commonly encountered in Advent of Code challenges, implemented in C#.

## 📚 Algorithm Categories

### 🔍 Search & Traversal
- **[BFS (Breadth-First Search)](BFS-Breadth-First-Search.md)** - Level-by-level exploration, shortest paths in unweighted graphs
- **[DFS (Depth-First Search)](DFS-Depth-First-Search.md)** - Deep exploration, cycle detection, backtracking
- **[Binary Search](Binary-Search.md)** - Efficient searching in sorted data, optimization problems

### 🛤️ Pathfinding & Navigation  
- **[Dijkstra's Algorithm](Dijkstra-Algorithm.md)** - Shortest paths in weighted graphs
- **[A* Pathfinding](A-Star-Pathfinding.md)** - Optimal pathfinding with heuristics
- **[Flood Fill](Flood-Fill.md)** - Region detection, connected components

### 🧮 Advanced Techniques
- **[Dynamic Programming](Dynamic-Programming.md)** - Optimization through memoization, sequence problems
- **[Ray Casting / Point-in-Polygon](Ray-Casting-Point-in-Polygon.md)** - Geometric problems, area detection

## 🎯 Quick Reference: When to Use What

| Problem Type | Algorithm | Time Complexity | Use Case |
|--------------|-----------|-----------------|----------|
| **Find shortest path (unweighted)** | BFS | O(V + E) | Grid navigation, minimum steps |
| **Find shortest path (weighted)** | Dijkstra | O((V+E) log V) | Weighted grids, cost optimization |
| **Find shortest path (with goal)** | A* | O(b^d) | Known destination, heuristic available |
| **Explore all possibilities** | DFS | O(V + E) | Backtracking, puzzle solving |
| **Count regions/islands** | Flood Fill | O(n) | Connected components, area marking |
| **Point inside shape** | Ray Casting | O(n) | Geometric containment problems |
| **Optimization problems** | Dynamic Programming | O(state space) | Min/max values, counting ways |
| **Search in sorted data** | Binary Search | O(log n) | Finding thresholds, capacity problems |

## 🚀 AOC Problem Pattern Recognition

### Grid Problems
```
Pattern: 2D array navigation, pathfinding, region detection
├── Simple movement → BFS
├── Weighted movement → Dijkstra  
├── Known destination → A*
├── Region marking → Flood Fill
└── Inside/outside → Ray Casting
```

### Optimization Problems  
```
Pattern: Find minimum/maximum, count ways
├── Overlapping subproblems → Dynamic Programming
├── "Can we do X with Y?" → Binary Search on Answer
├── Resource allocation → Binary Search + Greedy
└── Sequence optimization → DP on sequences
```

### Graph Problems
```
Pattern: Nodes and connections
├── Unweighted shortest path → BFS
├── Weighted shortest path → Dijkstra
├── Cycle detection → DFS
├── Connected components → DFS/Flood Fill
└── Tree problems → DFS + recursion
```

## 📖 Learning Path for Backend Developers

### Beginner (Start Here)
1. **Binary Search** - Most practical, used in many systems
2. **BFS** - Intuitive, great for understanding graph traversal  
3. **DFS** - Natural recursion, good for tree-like problems

### Intermediate  
4. **Flood Fill** - Builds on DFS concepts
5. **Dijkstra** - Extends BFS with weights
6. **Dynamic Programming** - Start with simple examples (Fibonacci, grid paths)

### Advanced
7. **A*** - Builds on Dijkstra with heuristics
8. **Ray Casting** - Geometric algorithms, useful for GIS-type problems

## 🛠️ Implementation Tips

### General Principles
```csharp
// Always check bounds in grid problems
if (x >= 0 && x < rows && y >= 0 && y < cols)

// Use appropriate data structures
var queue = new Queue<T>();           // BFS
var stack = new Stack<T>();           // DFS  
var priorityQueue = new PriorityQueue<T, int>(); // Dijkstra, A*
var visited = new HashSet<T>();       // Track visited nodes
var memo = new Dictionary<State, Result>(); // DP memoization
```

### Common Patterns
```csharp
// Direction vectors for grid movement
var directions = new[] { (-1, 0), (1, 0), (0, -1), (0, 1) }; // 4-directional
var directions8 = new[] { (-1,-1), (-1,0), (-1,1), (0,-1), (0,1), (1,-1), (1,0), (1,1) }; // 8-directional

// State representation for complex problems
public record State(int X, int Y, int Keys, int Steps);

// Generic coordinate type
public record Point(int X, int Y);
```

## 🎯 AOC-Specific Tips

### Day Types and Algorithms
- **Days 1-5**: Usually warmup, basic algorithms
- **Days 6-10**: Often pathfinding (BFS, DFS, Dijkstra)  
- **Days 11-15**: Dynamic programming, optimization
- **Days 16-20**: Complex state space, A*, advanced DP
- **Days 21-25**: Often require multiple algorithms combined

### Performance Considerations
- **Small grids (< 100x100)**: Any algorithm works
- **Large grids (> 1000x1000)**: Prefer BFS/Dijkstra over DFS (stack overflow)
- **Large state spaces**: Consider memoization, state compression
- **Time limits**: Usually generous, but avoid exponential algorithms

### Debugging Strategies
1. **Start small** - Test with sample input first
2. **Visualize** - Print grids, paths, intermediate states
3. **Edge cases** - Empty input, single element, boundaries
4. **Step through** - Use debugger for complex state transitions

## 📚 Additional Resources

### Practice Problems
- **LeetCode**: Search problems by algorithm type
- **HackerRank**: Good for graph algorithms
- **Project Euler**: Mathematical optimization problems
- **Previous AOC years**: Great for pattern recognition

### Reference Implementations
Each algorithm guide includes:
- ✅ Basic template implementation
- ✅ Common variations and optimizations  
- ✅ AOC-specific patterns
- ✅ Performance tips and gotchas
- ✅ Real examples with explanations

## 🔗 Navigation
- [🏠 Back to Main AOC Project](../README.md)
- [📁 Browse All Algorithm Files](./)