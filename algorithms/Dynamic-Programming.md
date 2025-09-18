# Dynamic Programming

## What It Is
Dynamic Programming (DP) is an optimization technique that solves complex problems by breaking them down into simpler subproblems, storing the results to avoid redundant calculations. It's essentially "smart recursion with memory."

## When to Use It
- **Overlapping subproblems** - same subproblems solved multiple times
- **Optimal substructure** - optimal solution contains optimal solutions to subproblems
- **Optimization problems** (min/max values)
- **Counting problems** (number of ways)
- **AOC Examples**: Path counting, resource optimization, sequence problems, knapsack variants

## Core Concepts
1. **Memoization** (Top-down): Add caching to recursive solutions
2. **Tabulation** (Bottom-up): Build solution iteratively from smaller problems
3. **State** - the parameters that uniquely identify a subproblem
4. **Transition** - how to get from one state to another

## Key Properties
- **Time**: Often O(state_space × transition_cost)
- **Space**: O(state_space) for memoization table
- **Converts exponential** problems to polynomial
- **Trade space for time**

## C# Implementation

### 1. Classic DP: Fibonacci
```csharp
// Naive recursive (exponential time)
public long FibonacciNaive(int n)
{
    if (n <= 1) return n;
    return FibonacciNaive(n - 1) + FibonacciNaive(n - 2);
}

// Memoization (Top-down DP)
public long FibonacciMemo(int n, Dictionary<int, long> memo = null)
{
    memo ??= new Dictionary<int, long>();
    
    if (n <= 1) return n;
    
    if (memo.ContainsKey(n))
        return memo[n];
    
    memo[n] = FibonacciMemo(n - 1, memo) + FibonacciMemo(n - 2, memo);
    return memo[n];
}

// Tabulation (Bottom-up DP)
public long FibonacciTabulation(int n)
{
    if (n <= 1) return n;
    
    var dp = new long[n + 1];
    dp[0] = 0;
    dp[1] = 1;
    
    for (int i = 2; i <= n; i++)
    {
        dp[i] = dp[i - 1] + dp[i - 2];
    }
    
    return dp[n];
}

// Space-optimized
public long FibonacciOptimized(int n)
{
    if (n <= 1) return n;
    
    long prev2 = 0, prev1 = 1;
    
    for (int i = 2; i <= n; i++)
    {
        long current = prev1 + prev2;
        prev2 = prev1;
        prev1 = current;
    }
    
    return prev1;
}
```

### 2. Grid Path Problems
```csharp
// Count paths from top-left to bottom-right (only right and down moves)
public int CountPaths(int[,] grid)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    var dp = new int[rows, cols];
    
    // Base case: first cell
    dp[0, 0] = grid[0, 0] == 1 ? 0 : 1; // 1 means obstacle
    
    // Fill first row
    for (int j = 1; j < cols; j++)
    {
        dp[0, j] = (grid[0, j] == 1) ? 0 : dp[0, j - 1];
    }
    
    // Fill first column
    for (int i = 1; i < rows; i++)
    {
        dp[i, 0] = (grid[i, 0] == 1) ? 0 : dp[i - 1, 0];
    }
    
    // Fill rest of the table
    for (int i = 1; i < rows; i++)
    {
        for (int j = 1; j < cols; j++)
        {
            if (grid[i, j] == 1)
            {
                dp[i, j] = 0; // Obstacle
            }
            else
            {
                dp[i, j] = dp[i - 1, j] + dp[i, j - 1];
            }
        }
    }
    
    return dp[rows - 1, cols - 1];
}

// Minimum cost path
public int MinPathSum(int[,] grid)
{
    int rows = grid.GetLength(0);
    int cols = grid.GetLength(1);
    
    var dp = new int[rows, cols];
    dp[0, 0] = grid[0, 0];
    
    // Fill first row
    for (int j = 1; j < cols; j++)
    {
        dp[0, j] = dp[0, j - 1] + grid[0, j];
    }
    
    // Fill first column
    for (int i = 1; i < rows; i++)
    {
        dp[i, 0] = dp[i - 1, 0] + grid[i, 0];
    }
    
    // Fill rest
    for (int i = 1; i < rows; i++)
    {
        for (int j = 1; j < cols; j++)
        {
            dp[i, j] = Math.Min(dp[i - 1, j], dp[i, j - 1]) + grid[i, j];
        }
    }
    
    return dp[rows - 1, cols - 1];
}
```

### 3. Knapsack Problems
```csharp
// 0/1 Knapsack (each item can be taken at most once)
public int Knapsack01(int[] weights, int[] values, int capacity)
{
    int n = weights.Length;
    var dp = new int[n + 1, capacity + 1];
    
    for (int i = 1; i <= n; i++)
    {
        for (int w = 0; w <= capacity; w++)
        {
            // Don't take item i-1
            dp[i, w] = dp[i - 1, w];
            
            // Take item i-1 if possible
            if (weights[i - 1] <= w)
            {
                dp[i, w] = Math.Max(dp[i, w], 
                    dp[i - 1, w - weights[i - 1]] + values[i - 1]);
            }
        }
    }
    
    return dp[n, capacity];
}

// Space-optimized 0/1 Knapsack
public int Knapsack01Optimized(int[] weights, int[] values, int capacity)
{
    var dp = new int[capacity + 1];
    
    foreach (int i in Enumerable.Range(0, weights.Length))
    {
        // Iterate backwards to avoid using updated values
        for (int w = capacity; w >= weights[i]; w--)
        {
            dp[w] = Math.Max(dp[w], dp[w - weights[i]] + values[i]);
        }
    }
    
    return dp[capacity];
}

// Unbounded Knapsack (infinite copies of each item)
public int KnapsackUnbounded(int[] weights, int[] values, int capacity)
{
    var dp = new int[capacity + 1];
    
    for (int w = 1; w <= capacity; w++)
    {
        for (int i = 0; i < weights.Length; i++)
        {
            if (weights[i] <= w)
            {
                dp[w] = Math.Max(dp[w], dp[w - weights[i]] + values[i]);
            }
        }
    }
    
    return dp[capacity];
}
```

### 4. Sequence Problems
```csharp
// Longest Common Subsequence
public int LCS(string text1, string text2)
{
    int m = text1.Length;
    int n = text2.Length;
    var dp = new int[m + 1, n + 1];
    
    for (int i = 1; i <= m; i++)
    {
        for (int j = 1; j <= n; j++)
        {
            if (text1[i - 1] == text2[j - 1])
            {
                dp[i, j] = dp[i - 1, j - 1] + 1;
            }
            else
            {
                dp[i, j] = Math.Max(dp[i - 1, j], dp[i, j - 1]);
            }
        }
    }
    
    return dp[m, n];
}

// Longest Increasing Subsequence
public int LIS(int[] nums)
{
    if (nums.Length == 0) return 0;
    
    var dp = new int[nums.Length];
    Array.Fill(dp, 1);
    
    for (int i = 1; i < nums.Length; i++)
    {
        for (int j = 0; j < i; j++)
        {
            if (nums[j] < nums[i])
            {
                dp[i] = Math.Max(dp[i], dp[j] + 1);
            }
        }
    }
    
    return dp.Max();
}

// Edit Distance (Levenshtein Distance)
public int EditDistance(string word1, string word2)
{
    int m = word1.Length;
    int n = word2.Length;
    var dp = new int[m + 1, n + 1];
    
    // Base cases
    for (int i = 0; i <= m; i++) dp[i, 0] = i;
    for (int j = 0; j <= n; j++) dp[0, j] = j;
    
    for (int i = 1; i <= m; i++)
    {
        for (int j = 1; j <= n; j++)
        {
            if (word1[i - 1] == word2[j - 1])
            {
                dp[i, j] = dp[i - 1, j - 1]; // No operation needed
            }
            else
            {
                dp[i, j] = 1 + Math.Min(
                    Math.Min(dp[i - 1, j],    // Delete
                             dp[i, j - 1]),   // Insert
                    dp[i - 1, j - 1]         // Replace
                );
            }
        }
    }
    
    return dp[m, n];
}
```

## Advanced Patterns

### Pattern 1: State Compression
```csharp
// Traveling Salesman with bitmask DP
public int TSP(int[,] dist)
{
    int n = dist.GetLength(0);
    int VISITED_ALL = (1 << n) - 1;
    
    // dp[mask][i] = minimum cost to visit all cities in mask, ending at city i
    var dp = new int[1 << n, n];
    
    // Initialize with maximum values
    for (int i = 0; i < (1 << n); i++)
        for (int j = 0; j < n; j++)
            dp[i, j] = int.MaxValue;
    
    // Starting at city 0
    dp[1, 0] = 0;
    
    for (int mask = 0; mask < (1 << n); mask++)
    {
        for (int u = 0; u < n; u++)
        {
            if (dp[mask, u] == int.MaxValue || (mask & (1 << u)) == 0)
                continue;
            
            for (int v = 0; v < n; v++)
            {
                if (mask & (1 << v)) continue; // Already visited
                
                int newMask = mask | (1 << v);
                dp[newMask, v] = Math.Min(dp[newMask, v], dp[mask, u] + dist[u, v]);
            }
        }
    }
    
    int result = int.MaxValue;
    for (int i = 1; i < n; i++)
    {
        if (dp[VISITED_ALL, i] != int.MaxValue)
        {
            result = Math.Min(result, dp[VISITED_ALL, i] + dist[i, 0]);
        }
    }
    
    return result;
}
```

### Pattern 2: Interval DP
```csharp
// Matrix Chain Multiplication
public int MatrixChainMultiplication(int[] dimensions)
{
    int n = dimensions.Length - 1; // Number of matrices
    var dp = new int[n, n];
    
    // l is chain length
    for (int l = 2; l <= n; l++)
    {
        for (int i = 0; i <= n - l; i++)
        {
            int j = i + l - 1;
            dp[i, j] = int.MaxValue;
            
            for (int k = i; k < j; k++)
            {
                int cost = dp[i, k] + dp[k + 1, j] + 
                          dimensions[i] * dimensions[k + 1] * dimensions[j + 1];
                dp[i, j] = Math.Min(dp[i, j], cost);
            }
        }
    }
    
    return dp[0, n - 1];
}
```

### Pattern 3: Tree DP
```csharp
public class TreeNode
{
    public int Val;
    public TreeNode Left;
    public TreeNode Right;
}

// House Robber III - Rob houses in binary tree (no adjacent houses)
public int RobTree(TreeNode root)
{
    var result = RobHelper(root);
    return Math.Max(result.robbed, result.notRobbed);
}

private (int robbed, int notRobbed) RobHelper(TreeNode node)
{
    if (node == null) return (0, 0);
    
    var left = RobHelper(node.Left);
    var right = RobHelper(node.Right);
    
    // If we rob this node, we can't rob its children
    int robbed = node.Val + left.notRobbed + right.notRobbed;
    
    // If we don't rob this node, we take the max from children
    int notRobbed = Math.Max(left.robbed, left.notRobbed) + 
                   Math.Max(right.robbed, right.notRobbed);
    
    return (robbed, notRobbed);
}
```

## Common AOC Patterns

### Pattern 1: Counting Ways
```csharp
// Count ways to reach target sum
public int CountWays(int[] coins, int target)
{
    var dp = new int[target + 1];
    dp[0] = 1; // One way to make 0: use no coins
    
    foreach (int coin in coins)
    {
        for (int amount = coin; amount <= target; amount++)
        {
            dp[amount] += dp[amount - coin];
        }
    }
    
    return dp[target];
}

// Count paths with constraints
public int CountPathsWithSteps(int n, int[] allowedSteps)
{
    var dp = new int[n + 1];
    dp[0] = 1;
    
    for (int i = 1; i <= n; i++)
    {
        foreach (int step in allowedSteps)
        {
            if (i >= step)
            {
                dp[i] += dp[i - step];
            }
        }
    }
    
    return dp[n];
}
```

### Pattern 2: Optimization with Constraints
```csharp
// Maximum profit with cooldown
public int MaxProfitWithCooldown(int[] prices)
{
    if (prices.Length <= 1) return 0;
    
    int held = -prices[0];    // Currently holding stock
    int sold = 0;             // Just sold stock (cooldown)
    int rest = 0;             // Not holding, can buy
    
    for (int i = 1; i < prices.Length; i++)
    {
        int prevHeld = held;
        int prevSold = sold;
        int prevRest = rest;
        
        held = Math.Max(prevHeld, prevRest - prices[i]); // Hold or buy
        sold = prevHeld + prices[i];                     // Sell
        rest = Math.Max(prevRest, prevSold);             // Rest
    }
    
    return Math.Max(sold, rest);
}
```

### Pattern 3: Game Theory DP
```csharp
// Stone game - optimal play
public bool StoneGame(int[] piles)
{
    int n = piles.Length;
    var dp = new int[n, n];
    
    // Base case: single pile
    for (int i = 0; i < n; i++)
    {
        dp[i, i] = piles[i];
    }
    
    // Fill for all lengths
    for (int len = 2; len <= n; len++)
    {
        for (int i = 0; i <= n - len; i++)
        {
            int j = i + len - 1;
            dp[i, j] = Math.Max(piles[i] - dp[i + 1, j], 
                               piles[j] - dp[i, j - 1]);
        }
    }
    
    return dp[0, n - 1] > 0;
}
```

## DP Problem Recognition

### Signs You Need DP:
1. **"Find optimal"** (min/max)
2. **"Count number of ways"**
3. **"Is it possible"** (boolean)
4. **Recursive solution with overlapping subproblems**
5. **Problem can be broken into smaller similar problems**

### Common DP Patterns:
- **Linear DP**: 1D array, depends on previous elements
- **Grid DP**: 2D array, path problems
- **Interval DP**: Problems on ranges/intervals
- **Tree DP**: DP on tree structures
- **Bitmask DP**: State represented by bitmask
- **Digit DP**: Problems involving digit constraints

## Optimization Techniques

### Space Optimization
```csharp
// Often 2D DP can be reduced to 1D
// Instead of dp[i][j], use dp[j] and update in place

// Rolling array technique
public int OptimizedDP(int[] arr)
{
    int prev = 0, curr = 0;
    
    foreach (int num in arr)
    {
        int temp = curr;
        curr = Math.Max(curr, prev + num);
        prev = temp;
    }
    
    return curr;
}
```

## Tips for AOC
1. **Start with brute force** recursion to understand the problem
2. **Identify overlapping subproblems** - if you're solving the same thing multiple times
3. **Define state clearly** - what parameters uniquely identify a subproblem?
4. **Write recurrence relation** - how does dp[i] relate to previous states?
5. **Handle base cases** carefully
6. **Consider space optimization** after getting the basic solution working
7. **Use memoization** for easier debugging, tabulation for better performance
8. **Draw examples** to understand the state transitions