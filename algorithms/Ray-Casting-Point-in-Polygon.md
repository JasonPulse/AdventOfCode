# Ray Casting / Point-in-Polygon

## What It Is
Ray casting determines whether a point is inside a polygon by casting a ray from the point to infinity and counting how many times it crosses the polygon boundary. This uses the **even-odd rule**: odd crossings = inside, even crossings = outside.

## When to Use It
- **Determining if a point is inside a complex shape**
- **Area calculations** within irregular boundaries
- **Collision detection** in games
- **Geographic information systems** (GIS)
- **AOC Examples**: Day 10 Part 2 (pipes forming a loop), enclosed regions, maze areas

## How It Works
1. Cast a ray from the test point in any direction (usually horizontal to the right)
2. Count how many times the ray crosses the polygon boundary
3. If odd number of crossings → point is INSIDE
4. If even number of crossings → point is OUTSIDE

## Key Properties
- **Works with any polygon** (convex, concave, with holes)
- **Time**: O(n) where n = number of polygon edges
- **Space**: O(1) constant space
- **Robust** and mathematically sound

## Visual Example
```
Outside: 0 crossings (even)
    •-------------------
    
Boundary: •---|---|------|
Inside:   •----|---|------|  (3 crossings - odd)

Outside:  •----|---|----|--|  (4 crossings - even)
```

## C# Implementation

### Basic Ray Casting
```csharp
public bool IsPointInPolygon(Point point, List<Point> polygon)
{
    int crossings = 0;
    int n = polygon.Count;
    
    for (int i = 0; i < n; i++)
    {
        int j = (i + 1) % n; // Next vertex (wrapping to 0)
        
        Point p1 = polygon[i];
        Point p2 = polygon[j];
        
        // Check if ray crosses this edge
        if (RayCrossesEdge(point, p1, p2))
        {
            crossings++;
        }
    }
    
    return crossings % 2 == 1; // Odd = inside
}

private bool RayCrossesEdge(Point point, Point p1, Point p2)
{
    // Ray is horizontal to the right from point
    // Check if edge crosses the ray
    
    // Edge must straddle the ray's Y coordinate
    if ((p1.Y > point.Y) == (p2.Y > point.Y))
        return false;
    
    // Calculate X intersection point
    double intersectionX = p1.X + (point.Y - p1.Y) * (p2.X - p1.X) / (p2.Y - p1.Y);
    
    // Intersection must be to the right of the point
    return intersectionX > point.X;
}
```

### Grid-Based Ray Casting (AOC Style)
```csharp
public bool IsInsideLoop(char[,] grid, int testX, int testY)
{
    int crossings = 0;
    int width = grid.GetLength(1);
    
    // Cast ray to the right from (testX, testY)
    for (int x = testX + 1; x < width; x++)
    {
        char cell = grid[testY, x];
        
        // Count boundary crossings
        crossings += CountCrossing(cell);
    }
    
    return crossings % 2 == 1;
}

private int CountCrossing(char pipeType)
{
    switch (pipeType)
    {
        case '|': return 1;  // Vertical pipe always crosses horizontal ray
        case '-': return 0;  // Horizontal pipe never crosses horizontal ray
        case 'L':
        case 'F':
        case 'J':
        case '7':
            // Corner pieces need special handling
            return CountCornerCrossing(pipeType);
        default: return 0;   // Empty space
    }
}
```

### Advanced Corner Handling (Like Day 10)
```csharp
public bool IsInsideLoopAdvanced(List<PipeData> loopPipes, int testX, int testY)
{
    int crossings = 0;
    
    // Get all loop pipes on the same row to the right of test point
    var pipesOnRow = loopPipes
        .Where(p => p.Y == testY && p.X > testX)
        .OrderBy(p => p.X)
        .ToList();
    
    for (int i = 0; i < pipesOnRow.Count; i++)
    {
        var pipe = pipesOnRow[i];
        
        switch (pipe.Pipe)
        {
            case '|':
                crossings++;
                break;
                
            case '-':
                // Skip horizontal segments
                break;
                
            case 'L':
            case 'F':
                // Start of corner sequence
                crossings += CountCornerSequence(pipesOnRow, i);
                break;
        }
    }
    
    return crossings % 2 == 1;
}

private int CountCornerSequence(List<PipeData> pipes, int startIndex)
{
    var startPipe = pipes[startIndex];
    
    // Look for the matching corner
    for (int i = startIndex + 1; i < pipes.Count; i++)
    {
        var pipe = pipes[i];
        
        if (pipe.Pipe == '-')
            continue; // Skip connecting horizontal pipes
        
        // Found end corner
        if ((startPipe.Pipe == 'L' && pipe.Pipe == 'J') ||
            (startPipe.Pipe == 'F' && pipe.Pipe == '7'))
        {
            return 0; // L-J or F-7: touches but doesn't cross
        }
        else if ((startPipe.Pipe == 'L' && pipe.Pipe == '7') ||
                 (startPipe.Pipe == 'F' && pipe.Pipe == 'J'))
        {
            return 1; // L-7 or F-J: actually crosses
        }
        
        break;
    }
    
    return 0;
}
```

### Winding Number Alternative
```csharp
public bool IsPointInPolygonWinding(Point point, List<Point> polygon)
{
    int windingNumber = 0;
    int n = polygon.Count;
    
    for (int i = 0; i < n; i++)
    {
        int j = (i + 1) % n;
        
        if (polygon[i].Y <= point.Y)
        {
            if (polygon[j].Y > point.Y) // Upward crossing
            {
                if (IsLeft(polygon[i], polygon[j], point) > 0)
                    windingNumber++;
            }
        }
        else
        {
            if (polygon[j].Y <= point.Y) // Downward crossing
            {
                if (IsLeft(polygon[i], polygon[j], point) < 0)
                    windingNumber--;
            }
        }
    }
    
    return windingNumber != 0;
}

private double IsLeft(Point p0, Point p1, Point p2)
{
    return (p1.X - p0.X) * (p2.Y - p0.Y) - (p2.X - p0.X) * (p1.Y - p0.Y);
}
```

## Common Patterns in AOC

### Pattern 1: Grid Region Detection
```csharp
public int CountEnclosedCells(char[,] grid, HashSet<(int, int)> boundary)
{
    int count = 0;
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    for (int y = 0; y < rows; y++)
    {
        bool inside = false;
        char lastCorner = '\0';
        
        for (int x = 0; x < cols; x++)
        {
            if (boundary.Contains((x, y)))
            {
                char cell = grid[y, x];
                
                if (cell == '|')
                {
                    inside = !inside;
                }
                else if (cell == 'L' || cell == 'F')
                {
                    lastCorner = cell;
                }
                else if (cell == '7' || cell == 'J')
                {
                    if ((lastCorner == 'L' && cell == '7') ||
                        (lastCorner == 'F' && cell == 'J'))
                    {
                        inside = !inside;
                    }
                    lastCorner = '\0';
                }
            }
            else if (inside)
            {
                count++;
            }
        }
    }
    
    return count;
}
```

### Pattern 2: Polygon Area Calculation
```csharp
public double PolygonArea(List<Point> polygon)
{
    double area = 0;
    int n = polygon.Count;
    
    for (int i = 0; i < n; i++)
    {
        int j = (i + 1) % n;
        area += polygon[i].X * polygon[j].Y;
        area -= polygon[j].X * polygon[i].Y;
    }
    
    return Math.Abs(area) / 2.0;
}
```

### Pattern 3: Pick's Theorem (Interior Points)
```csharp
public int InteriorPoints(List<Point> polygon)
{
    double area = PolygonArea(polygon);
    int boundaryPoints = CountBoundaryPoints(polygon);
    
    // Pick's theorem: Area = Interior + Boundary/2 - 1
    // Rearranged: Interior = Area - Boundary/2 + 1
    return (int)(area - boundaryPoints / 2.0 + 1);
}

private int CountBoundaryPoints(List<Point> polygon)
{
    int count = 0;
    int n = polygon.Count;
    
    for (int i = 0; i < n; i++)
    {
        int j = (i + 1) % n;
        Point p1 = polygon[i];
        Point p2 = polygon[j];
        
        // Count lattice points on edge using GCD
        int dx = Math.Abs(p2.X - p1.X);
        int dy = Math.Abs(p2.Y - p1.Y);
        count += GCD(dx, dy);
    }
    
    return count;
}

private int GCD(int a, int b)
{
    while (b != 0)
    {
        int temp = b;
        b = a % b;
        a = temp;
    }
    return a;
}
```

## Edge Cases and Gotchas

### 1. Points on Boundary
```csharp
public bool IsOnBoundary(Point point, List<Point> polygon)
{
    int n = polygon.Count;
    
    for (int i = 0; i < n; i++)
    {
        int j = (i + 1) % n;
        if (IsPointOnSegment(point, polygon[i], polygon[j]))
            return true;
    }
    
    return false;
}
```

### 2. Degenerate Cases
- Points exactly on vertices
- Horizontal edges at same Y as test point
- Very thin polygons

### 3. Numerical Precision
```csharp
private const double EPSILON = 1e-10;

private bool IsZero(double value)
{
    return Math.Abs(value) < EPSILON;
}
```

## Tips for AOC
1. **Ray casting is perfect** for irregular shapes formed by connected paths
2. **Handle corners carefully** - they can be tricky with pipes/edges
3. **Consider edge cases** like points exactly on boundaries
4. **Grid-based problems** often simplify ray casting to counting specific characters
5. **Combine with flood fill** for finding all enclosed regions
6. **Use integer arithmetic** when possible to avoid floating-point errors