using AdventOfCode.Framework;

namespace AdventOfCode.Solutions.Y2023;

public class Day10 : BaseSolver
{
    protected override string[] GetSampleLines()
    {
        return new[]
        {
            "7-F7-",
            ".FJ|7",
            "SJLL7",
            "|F--J",
            "LJ.LJ"
        };
    }
    
    public void RunSampleTests()
    {
        Console.WriteLine("=== Testing Part 1 Sample===");
        TestPart1Sample();
        
        Console.WriteLine("=== Testing Part 2 Sample===");
        TestPart2Sample();
    }

    private void TestPart1Sample()
    {
        var lines = GetSampleLines();
        var data = LoadData(lines.ToList()); 
        var start = GetStart(data);
        CalculateMoves(data, start);
        
        // Debug: Print the distance map
        // Console.WriteLine("Distance map:");
        // for (int y = 0; y < 5; y++)
        // {
        //     for (int x = 0; x < 5; x++)
        //     {
        //         var pipe = data.FirstOrDefault(p => p.X == x && p.Y == y);
        //         if (pipe?.MovesFromStart >= 0)
        //             Console.Write(pipe.MovesFromStart);
        //         else
        //             Console.Write(".");
        //     }
        //     Console.WriteLine();
        // }
        
        var total = data.Where(z => z.MovesFromStart >= 0).Max(z => z.MovesFromStart);

        Console.WriteLine($"Part 1 Sample Result: {total} (Expected: 8) {(total == 8 ? "✅" : "❌")}");
    }

    private void TestPart2Sample()
    {
        var lines = GetSampleLines();
        var data = LoadData(lines.ToList()); 
        var start = GetStart(data);
        CalculateMoves(data, start);

        var total = CountEnclosedTiles(data);

        Console.WriteLine($"Part 2 Sample Result: {total} (Expected: 1) {(total == 1 ? "✅" : "❌")}");
    }
    public override string SolvePart1()
    {
        RunSampleTests();
        var lines = GetInputLines();
        var data = LoadData(lines.ToList()); 
        var start = GetStart(data);
        CalculateMoves(data, start);
        
        var total = data.Where(z => z.MovesFromStart >= 0).Max(z => z.MovesFromStart);
        return total.ToString();
    }

    public override string SolvePart2()
    {
        var lines = GetInputLines();
        var data = LoadData(lines.ToList()); 
        var start = GetStart(data);
        CalculateMoves(data, start);

        var total = CountEnclosedTiles(data);
        return total.ToString();
    }

    private int CountEnclosedTiles(List<PipeData> data)
    {
        // Create lookup dictionary for O(1) access
        var lookup = data.ToDictionary(p => (p.X, p.Y), p => p);
        
        // Get grid dimensions
        int maxX = data.Max(p => p.X);
        int maxY = data.Max(p => p.Y);
        
        int enclosedCount = 0;
        
        // Check each tile that's not part of the loop
        for (int y = 0; y <= maxY; y++)
        {
            for (int x = 0; x <= maxX; x++)
            {
                lookup.TryGetValue((x, y), out var tile);
                
                // Skip if this tile is part of the loop
                if (tile?.MovesFromStart >= 0) continue;
                
                // Cast ray to the right and count crossings
                if (IsInsideLoop(lookup, x, y, maxX))
                {
                    enclosedCount++;
                }
            }
        }
        
        return enclosedCount;
    }
    
    private bool IsInsideLoop(Dictionary<(int, int), PipeData> lookup, int startX, int startY, int maxX)
    {
        int crossings = 0;
        
        // Cast ray from (startX, startY) to the right edge
        for (int x = startX + 1; x <= maxX; x++)
        {
            lookup.TryGetValue((x, startY), out var pipe);
            
            // Skip if not part of the loop  
            if (pipe == null || pipe.MovesFromStart < 0) continue;
            
            // Count crossings based on pipe type
            crossings += CountPipeCrossing(lookup, pipe, startY);
        }
        
        return crossings % 2 == 1; // Odd = inside, even = outside
    }
    
    private int CountPipeCrossing(Dictionary<(int, int), PipeData> lookup, PipeData pipe, int rayY)
    {
        switch (pipe.Pipe)
        {
            case '|':
                return 1; // Always crosses
                
            case '-':
                return 0; // Horizontal ray never crosses horizontal pipe
                
            case 'L':
            case 'F':
                // Start of corner sequence - look ahead to see how it ends
                return CountCornerSequence(lookup, pipe, rayY);
                
            case 'J':
            case '7':
                // These should be handled by the corner sequence logic
                return 0;
                
            case 'S':
                // Treat S as | for now (this might need adjustment)
                return 1;
                
            default:
                return 0;
        }
    }
    
    private int CountCornerSequence(Dictionary<(int, int), PipeData> lookup, PipeData startPipe, int rayY)
    {
        // Follow the sequence of horizontal pipes until we hit another corner
        int x = startPipe.X + 1;
        
        while (true)
        {
            lookup.TryGetValue((x, rayY), out var pipe);
            if (pipe == null || pipe.MovesFromStart < 0) break;
            
            if (pipe.Pipe == '-')
            {
                x++; // Continue following horizontal pipes
                continue;
            }
            
            // Found the end corner
            if ((startPipe.Pipe == 'L' && pipe.Pipe == 'J') ||
                (startPipe.Pipe == 'F' && pipe.Pipe == '7'))
            {
                return 0; // No net crossing (touches but doesn't cross)
            }
            else if ((startPipe.Pipe == 'L' && pipe.Pipe == '7') ||
                     (startPipe.Pipe == 'F' && pipe.Pipe == 'J'))
            {
                return 1; // Net crossing (actually crosses)
            }
            
            break;
        }
        
        return 0; // Default to no crossing
    }

    private void CalculateMoves(List<PipeData> data, PipeData start)
    {
        // Reset all distances
        foreach (var pipe in data)
        {
            pipe.MovesFromStart = -1; // -1 means not part of the loop
        }
        
        start.MovesFromStart = 0; // Start position is distance 0

        // Use BFS to find distances from start in both directions simultaneously
        var queue = new Queue<(PipeData pipe, int distance)>();
        var visited = new HashSet<PipeData>();
        
        // Find the two pipes connected to start
        var startConnections = GetConnectedPipes(data, start).ToList();
        if (startConnections.Count != 2) return;
        
        // Start BFS from both directions
        queue.Enqueue((startConnections[0], 1));
        queue.Enqueue((startConnections[1], 1));
        visited.Add(start);
        
        while (queue.Count > 0)
        {
            var (current, distance) = queue.Dequeue();
            
            // If we've already visited this pipe with a shorter distance, skip it
            if (current.MovesFromStart >= 0 && current.MovesFromStart <= distance)
                continue;
                
            current.MovesFromStart = distance;
            visited.Add(current);
            
            // Get the next connected pipes (excluding the one we came from)
            var nextPipes = GetConnectedPipes(data, current)
                .Where(p => p.MovesFromStart < 0 || p.MovesFromStart > distance + 1);
            
            foreach (var next in nextPipes)
            {
                if (!visited.Contains(next))
                {
                    queue.Enqueue((next, distance + 1));
                }
            }
        }
    }

    private IEnumerable<PipeData> GetConnectedPipes(List<PipeData> data, PipeData current)
    {
        var directions = new[]
        {
            (0, -1, nameof(current.ConnectsNorth), nameof(current.ConnectsSouth)),  // North
            (0, 1, nameof(current.ConnectsSouth), nameof(current.ConnectsNorth)),   // South  
            (-1, 0, nameof(current.ConnectsWest), nameof(current.ConnectsEast)),    // West
            (1, 0, nameof(current.ConnectsEast), nameof(current.ConnectsWest))      // East
        };

        foreach (var (dx, dy, currentDirection, neighborDirection) in directions)
        {
            // Check if current pipe connects in this direction
            var currentConnects = GetConnectionValue(current, currentDirection);
            if (!currentConnects) continue;
            
            // Find the neighbor in that direction
            var neighbor = data.FirstOrDefault(p => p.X == current.X + dx && p.Y == current.Y + dy);
            if (neighbor == null) continue;
            
            // Check if neighbor connects back to current
            var neighborConnects = GetConnectionValue(neighbor, neighborDirection);
            if (neighborConnects)
            {
                yield return neighbor;
            }
        }
    }
    
    private bool GetConnectionValue(PipeData pipe, string direction)
    {
        return direction switch
        {
            nameof(pipe.ConnectsNorth) => pipe.ConnectsNorth,
            nameof(pipe.ConnectsSouth) => pipe.ConnectsSouth,
            nameof(pipe.ConnectsEast) => pipe.ConnectsEast,
            nameof(pipe.ConnectsWest) => pipe.ConnectsWest,
            _ => false
        };
    }

    private bool IsConnectedToStart(PipeData pipe, PipeData start)
    {
        // Check if the pipe connects back to the start position
        int dx = start.X - pipe.X;
        int dy = start.Y - pipe.Y;
        
        // Must be adjacent (distance of 1)
        if (Math.Abs(dx) + Math.Abs(dy) != 1) return false;
        
        // Check if the pipe has a connection in the direction of start
        if (dx == 1 && pipe.ConnectsEast) return true;   // Start is to the east
        if (dx == -1 && pipe.ConnectsWest) return true;  // Start is to the west  
        if (dy == 1 && pipe.ConnectsSouth) return true;  // Start is to the south
        if (dy == -1 && pipe.ConnectsNorth) return true; // Start is to the north
        
        return false;
    }

    private PipeData GetNextConnectedPipe(List<PipeData> data, PipeData current, PipeData previous)
    {
        var directions = new[]
        {
            (0, 1),   // North
            (0, -1),  // South  
            (1, 0),   // East
            (-1, 0)   // West
        };

        foreach (var (dx, dy) in directions)
        {
            var neighbor = data.FirstOrDefault(x => x.X == current.X + dx && x.Y == current.Y + dy);
            if (neighbor != null && neighbor != previous && AreConnected(current, neighbor, dy != 0))
            {
                return neighbor;
            }
        }
        
        return null;
    }

    private bool AreConnected(PipeData one, PipeData two, bool ns)
    {
        if (ns)
        {
            if ((one.ConnectsNorth && two.ConnectsSouth) || (one.ConnectsSouth && two.ConnectsNorth))
            {
                return true;
            }
        }

        if ((one.ConnectsEast && two.ConnectsWest) || one.ConnectsWest && two.ConnectsEast)
        {
            return true;
        }

        return false;
    }
    
    private List<PipeData> LoadData(List<string> data)
    {
        var loadedPipeData = new List<PipeData>();
        for (int i = 0; i < data.Count; i++)
        {
            // i = Y
            for (int j = 0; j < data[i].Length; j++)
            {
                // j = x
                var pd = new PipeData();
                pd.X = j;
                pd.Y = i;
                pd.Pipe = data[i][j];
                if (pd.Pipe == 'S')
                {
                    pd.ConnectedStart = true;
                }
                loadedPipeData.Add(pd);
            }
        }

        return loadedPipeData;
    }

    private PipeData GetStart(List<PipeData> data)
    {
        var start = data.FirstOrDefault(x => x.ConnectedStart);
        if (start != null)
        {
            return start;
        }

        throw new InvalidDataException("Start Position Not Found");
    }

    record PipeData
    {
        private char _pipe;
        public int X { get; set; }
        public int Y { get; set; }

        public char Pipe
        {
            get => _pipe;
            set 
            {
                _pipe = value;
                switch (value)
                {
                    case '|':
                    {
                        this.ConnectsNorth = true;
                        this.ConnectsSouth = true;
                        break;
                    }

                    case '-':
                    {
                        this.ConnectsEast = true;
                        this.ConnectsWest = true;
                        break;
                    }

                    case 'L':
                    {
                        this.ConnectsNorth = true;
                        this.ConnectsEast = true;
                        break;
                    }

                    case 'J':
                    {
                        this.ConnectsNorth = true;   
                        this.ConnectsWest = true;
                        break;
                    }

                    case '7':
                    {
                        this.ConnectsSouth = true;
                        this.ConnectsWest = true;
                        break;
                    }

                    case 'F':
                    {
                        this.ConnectsSouth = true;
                        this.ConnectsEast = true;
                        break;
                    }

                    case '.':
                    {
                        // Ground no connection
                        break;
                    }

                    case 'S':
                    {
                        // Starting Position Unknown connections technically all is true
                        this.ConnectsSouth = true;
                        this.ConnectsEast = true;
                        this.ConnectsNorth = true;   
                        this.ConnectsWest = true;
                        this.MovesFromStart = 0;
                        break;
                    }
                }
            }
        }

        public bool ConnectedStart { get; set; }
        public int MovesFromStart { get; set; }
        
        public bool ConnectsNorth { get; set; }
        public bool ConnectsSouth { get; set; }
        public bool ConnectsEast { get; set; }
        public bool ConnectsWest { get; set; }
    }

    public override int Year => 2023;
    public override int Day => 10;
}