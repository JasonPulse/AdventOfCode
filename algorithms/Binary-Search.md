# Binary Search

## What It Is
Binary search is a divide-and-conquer algorithm that finds a target value in a sorted array by repeatedly dividing the search interval in half. It's also used to find boundaries and solve optimization problems on monotonic functions.

## When to Use It
- **Searching in sorted arrays**
- **Finding boundaries** (first/last occurrence)
- **Optimization problems** with monotonic search space
- **"Can we do X with Y resources?"** type problems
- **AOC Examples**: Finding capacity limits, resource optimization, range queries, threshold finding

## How It Works
1. Start with left and right boundaries
2. Calculate middle point
3. Compare middle element with target
4. Eliminate half of the search space based on comparison
5. Repeat until found or search space is exhausted

## Key Properties
- **Time**: O(log n) for searching
- **Space**: O(1) iterative, O(log n) recursive
- **Requires sorted data** (or monotonic property)
- **Much faster than linear search** for large datasets

## C# Implementation

### Basic Binary Search
```csharp
// Find exact value in sorted array
public int BinarySearch(int[] arr, int target)
{
    int left = 0;
    int right = arr.Length - 1;
    
    while (left <= right)
    {
        int mid = left + (right - left) / 2; // Avoid overflow
        
        if (arr[mid] == target)
        {
            return mid; // Found
        }
        else if (arr[mid] < target)
        {
            left = mid + 1; // Search right half
        }
        else
        {
            right = mid - 1; // Search left half
        }
    }
    
    return -1; // Not found
}

// Recursive version
public int BinarySearchRecursive(int[] arr, int target, int left = 0, int right = -1)
{
    if (right == -1) right = arr.Length - 1;
    
    if (left > right) return -1;
    
    int mid = left + (right - left) / 2;
    
    if (arr[mid] == target) return mid;
    
    if (arr[mid] < target)
        return BinarySearchRecursive(arr, target, mid + 1, right);
    else
        return BinarySearchRecursive(arr, target, left, mid - 1);
}
```

### Finding Boundaries
```csharp
// Find first occurrence of target
public int FindFirst(int[] arr, int target)
{
    int left = 0;
    int right = arr.Length - 1;
    int result = -1;
    
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        
        if (arr[mid] == target)
        {
            result = mid;
            right = mid - 1; // Continue searching left for first occurrence
        }
        else if (arr[mid] < target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }
    
    return result;
}

// Find last occurrence of target
public int FindLast(int[] arr, int target)
{
    int left = 0;
    int right = arr.Length - 1;
    int result = -1;
    
    while (left <= right)
    {
        int mid = left + (right - left) / 2;
        
        if (arr[mid] == target)
        {
            result = mid;
            left = mid + 1; // Continue searching right for last occurrence
        }
        else if (arr[mid] < target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid - 1;
        }
    }
    
    return result;
}

// Find range of target (first and last occurrence)
public (int first, int last) FindRange(int[] arr, int target)
{
    return (FindFirst(arr, target), FindLast(arr, target));
}
```

### Lower and Upper Bounds
```csharp
// Find first position where arr[i] >= target
public int LowerBound(int[] arr, int target)
{
    int left = 0;
    int right = arr.Length;
    
    while (left < right)
    {
        int mid = left + (right - left) / 2;
        
        if (arr[mid] < target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid;
        }
    }
    
    return left;
}

// Find first position where arr[i] > target
public int UpperBound(int[] arr, int target)
{
    int left = 0;
    int right = arr.Length;
    
    while (left < right)
    {
        int mid = left + (right - left) / 2;
        
        if (arr[mid] <= target)
        {
            left = mid + 1;
        }
        else
        {
            right = mid;
        }
    }
    
    return left;
}
```

### Binary Search on Answer
```csharp
// Template for "minimum value such that condition is true"
public int BinarySearchOnAnswer(int minVal, int maxVal, Func<int, bool> condition)
{
    int left = minVal;
    int right = maxVal + 1; // +1 because we want first valid answer
    
    while (left < right)
    {
        int mid = left + (right - left) / 2;
        
        if (condition(mid))
        {
            right = mid; // mid might be the answer, don't exclude it
        }
        else
        {
            left = mid + 1; // mid is definitely not the answer
        }
    }
    
    return left <= maxVal ? left : -1; // Check if answer exists
}

// Template for "maximum value such that condition is true"
public int BinarySearchMaxAnswer(int minVal, int maxVal, Func<int, bool> condition)
{
    int left = minVal - 1; // -1 because we want last valid answer
    int right = maxVal;
    
    while (left < right)
    {
        int mid = left + (right - left + 1) / 2; // +1 for upper mid
        
        if (condition(mid))
        {
            left = mid; // mid might be the answer
        }
        else
        {
            right = mid - 1; // mid is definitely not the answer
        }
    }
    
    return left >= minVal ? left : -1; // Check if answer exists
}
```

## Advanced Applications

### Application 1: Capacity/Resource Problems
```csharp
// Ship packages within D days - find minimum capacity
public int ShipWithinDays(int[] weights, int days)
{
    int minCapacity = weights.Max(); // Must carry heaviest package
    int maxCapacity = weights.Sum(); // Carry all in one day
    
    return BinarySearchOnAnswer(minCapacity, maxCapacity, capacity => CanShip(weights, days, capacity));
}

private bool CanShip(int[] weights, int days, int capacity)
{
    int daysNeeded = 1;
    int currentWeight = 0;
    
    foreach (int weight in weights)
    {
        if (currentWeight + weight > capacity)
        {
            daysNeeded++;
            currentWeight = weight;
        }
        else
        {
            currentWeight += weight;
        }
    }
    
    return daysNeeded <= days;
}
```

### Application 2: Kth Element Problems
```csharp
// Find Kth smallest element in sorted matrix
public int KthSmallest(int[,] matrix, int k)
{
    int n = matrix.GetLength(0);
    int low = matrix[0, 0];
    int high = matrix[n - 1, n - 1];
    
    while (low < high)
    {
        int mid = low + (high - low) / 2;
        int count = CountLessEqual(matrix, mid);
        
        if (count < k)
        {
            low = mid + 1;
        }
        else
        {
            high = mid;
        }
    }
    
    return low;
}

private int CountLessEqual(int[,] matrix, int target)
{
    int n = matrix.GetLength(0);
    int count = 0;
    int row = n - 1;
    int col = 0;
    
    while (row >= 0 && col < n)
    {
        if (matrix[row, col] <= target)
        {
            count += row + 1; // All elements in this column up to row
            col++;
        }
        else
        {
            row--;
        }
    }
    
    return count;
}
```

### Application 3: Floating Point Binary Search
```csharp
// Find square root with precision
public double Sqrt(double x, double precision = 1e-9)
{
    if (x < 0) throw new ArgumentException("Cannot compute square root of negative number");
    if (x == 0) return 0;
    
    double left = 0;
    double right = x > 1 ? x : 1;
    
    while (right - left > precision)
    {
        double mid = (left + right) / 2;
        double square = mid * mid;
        
        if (square < x)
        {
            left = mid;
        }
        else
        {
            right = mid;
        }
    }
    
    return (left + right) / 2;
}
```

### Application 4: Peak Finding
```csharp
// Find peak element (element greater than its neighbors)
public int FindPeakElement(int[] nums)
{
    int left = 0;
    int right = nums.Length - 1;
    
    while (left < right)
    {
        int mid = left + (right - left) / 2;
        
        if (nums[mid] > nums[mid + 1])
        {
            right = mid; // Peak is in left half (including mid)
        }
        else
        {
            left = mid + 1; // Peak is in right half
        }
    }
    
    return left;
}
```

## Common AOC Patterns

### Pattern 1: Resource Allocation
```csharp
// Minimum time to complete all tasks with given workers
public int MinTimeToComplete(int[] tasks, int workers)
{
    int minTime = tasks.Max(); // At least time of longest task
    int maxTime = tasks.Sum(); // One worker does everything
    
    return BinarySearchOnAnswer(minTime, maxTime, 
        time => CanCompleteInTime(tasks, workers, time));
}

private bool CanCompleteInTime(int[] tasks, int workers, int timeLimit)
{
    int workersUsed = 1;
    int currentTime = 0;
    
    foreach (int task in tasks)
    {
        if (currentTime + task <= timeLimit)
        {
            currentTime += task;
        }
        else
        {
            workersUsed++;
            currentTime = task;
            
            if (workersUsed > workers)
                return false;
        }
    }
    
    return true;
}
```

### Pattern 2: Range Sum Queries
```csharp
// Find number of elements in range [lower, upper]
public int CountInRange(int[] arr, int lower, int upper)
{
    // arr must be sorted
    int lowerBound = LowerBound(arr, lower);
    int upperBound = UpperBound(arr, upper);
    
    return upperBound - lowerBound;
}

// Find closest element to target
public int FindClosest(int[] arr, int target)
{
    int pos = LowerBound(arr, target);
    
    if (pos == arr.Length) return arr[pos - 1];
    if (pos == 0) return arr[0];
    
    // Check both candidates
    int left = arr[pos - 1];
    int right = arr[pos];
    
    return Math.Abs(target - left) <= Math.Abs(target - right) ? left : right;
}
```

### Pattern 3: Monotonic Stack with Binary Search
```csharp
// Maintain sorted structure with binary search insertions
public class SortedContainer
{
    private List<int> _data = new();
    
    public void Insert(int value)
    {
        int pos = LowerBound(_data.ToArray(), value);
        _data.Insert(pos, value);
    }
    
    public bool Remove(int value)
    {
        int pos = LowerBound(_data.ToArray(), value);
        if (pos < _data.Count && _data[pos] == value)
        {
            _data.RemoveAt(pos);
            return true;
        }
        return false;
    }
    
    public int FindKthElement(int k)
    {
        return k < _data.Count ? _data[k] : -1;
    }
}
```

## Binary Search Variants

### Ternary Search (for Unimodal Functions)
```csharp
// Find maximum of unimodal function
public double TernarySearch(double left, double right, Func<double, double> func, double precision = 1e-9)
{
    while (right - left > precision)
    {
        double mid1 = left + (right - left) / 3;
        double mid2 = right - (right - left) / 3;
        
        if (func(mid1) < func(mid2))
        {
            left = mid1;
        }
        else
        {
            right = mid2;
        }
    }
    
    return (left + right) / 2;
}
```

### Exponential Search
```csharp
// Find range then binary search (useful for unbounded arrays)
public int ExponentialSearch(int[] arr, int target)
{
    if (arr[0] == target) return 0;
    
    // Find range for binary search
    int bound = 1;
    while (bound < arr.Length && arr[bound] < target)
    {
        bound *= 2;
    }
    
    // Binary search in the found range
    int left = bound / 2;
    int right = Math.Min(bound, arr.Length - 1);
    
    return BinarySearch(arr[left..(right + 1)], target) + left;
}
```

## Common Pitfalls and Tips

### Avoiding Infinite Loops
```csharp
// WRONG: Can cause infinite loop
while (left < right)
{
    int mid = (left + right) / 2;
    if (condition(mid))
        left = mid; // BUG: left might never change
    else
        right = mid - 1;
}

// CORRECT: Use upper mid when setting left = mid
while (left < right)
{
    int mid = left + (right - left + 1) / 2; // Upper mid
    if (condition(mid))
        left = mid;
    else
        right = mid - 1;
}
```

### Integer Overflow Prevention
```csharp
// WRONG: Can overflow
int mid = (left + right) / 2;

// CORRECT: Prevents overflow
int mid = left + (right - left) / 2;
```

## Template Summary

| Problem Type | Template | Key Points |
|--------------|----------|------------|
| Exact Search | `while (left <= right)` | Return when found |
| Lower Bound | `while (left < right)` | First position ≥ target |
| Upper Bound | `while (left < right)` | First position > target |
| Min Answer | `while (left < right)` | Find minimum valid value |
| Max Answer | `while (left < right)` | Find maximum valid value, use upper mid |

## Tips for AOC
1. **Identify monotonic property** - is there a threshold where the answer changes?
2. **"Can we do X with Y?"** often leads to binary search on Y
3. **Define search space carefully** - what are the minimum and maximum possible answers?
4. **Choose the right template** based on what you're finding
5. **Test with edge cases** - empty arrays, single elements, all same values
6. **Consider floating-point** binary search for continuous problems
7. **Binary search on sorted input** is often combined with other algorithms in AOC