# Iterator Pattern

**Category:** Behavioral

## What Is It?

The Iterator pattern provides a way to **access elements of a collection sequentially** without exposing its underlying structure. The collection could be a list, tree, graph, or anything — the iterator hides those details.

Think of it like a playlist — you press "next" to get the next song. You don't need to know if the songs are stored in an array, a linked list, or streamed from a server.

## When Would You Use It?

- When you want to traverse a collection without knowing how it's stored internally
- When you want multiple ways to traverse the same collection (forward, backward, filtered)
- When you want a uniform way to iterate over different data structures

## The Problem It Solves

Without iterators, every collection would need its own traversal logic:

```csharp
// Array — use index
for (int i = 0; i < array.Length; i++) { ... }

// Linked list — follow pointers
var node = head;
while (node != null) { node = node.Next; }

// Tree — use recursion
void Traverse(TreeNode node) { Traverse(node.Left); Traverse(node.Right); }

// Wouldn't ONE syntax for all of these be nice?
```

## C# Example

### The Good News: You Already Use This Pattern Constantly!

In C#, `foreach` IS the Iterator pattern. Any class that implements `IEnumerable<T>` can be used with `foreach`.

```csharp
// All of these use the Iterator pattern under the hood
foreach (var item in myList) { }
foreach (var item in myArray) { }
foreach (var item in myDictionary) { }
foreach (var item in myHashSet) { }
```

### Building Your Own Iterator

Here's a custom collection with a custom iterator:

```csharp
// A grid that you can iterate over in different ways
public class Grid<T> : IEnumerable<T>
{
    private readonly T[,] _data;
    public int Width { get; }
    public int Height { get; }

    public Grid(T[,] data)
    {
        _data = data;
        Width = data.GetLength(1);
        Height = data.GetLength(0);
    }

    public T this[int x, int y] => _data[y, x];

    // Default iteration: row by row, left to right
    public IEnumerator<T> GetEnumerator()
    {
        for (int y = 0; y < Height; y++)
            for (int x = 0; x < Width; x++)
                yield return _data[y, x];
    }

    // Iterate column by column
    public IEnumerable<T> ByColumns()
    {
        for (int x = 0; x < Width; x++)
            for (int y = 0; y < Height; y++)
                yield return _data[y, x];
    }

    // Iterate only the border cells
    public IEnumerable<(int x, int y, T value)> Border()
    {
        for (int x = 0; x < Width; x++)
            yield return (x, 0, _data[0, x]);              // Top row
        for (int y = 1; y < Height - 1; y++)
            yield return (Width - 1, y, _data[y, Width - 1]); // Right column
        for (int x = Width - 1; x >= 0; x--)
            yield return (x, Height - 1, _data[Height - 1, x]); // Bottom row
        for (int y = Height - 2; y >= 1; y--)
            yield return (0, y, _data[y, 0]);               // Left column
    }

    // Iterate neighbors of a cell
    public IEnumerable<(int x, int y, T value)> Neighbors(int cx, int cy)
    {
        int[] dx = { -1, 0, 1, -1, 1, -1, 0, 1 };
        int[] dy = { -1, -1, -1, 0, 0, 1, 1, 1 };

        for (int i = 0; i < 8; i++)
        {
            int nx = cx + dx[i], ny = cy + dy[i];
            if (nx >= 0 && nx < Width && ny >= 0 && ny < Height)
                yield return (nx, ny, _data[ny, nx]);
        }
    }

    System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        => GetEnumerator();
}
```

### Using It

```csharp
var data = new int[,] {
    { 1, 2, 3 },
    { 4, 5, 6 },
    { 7, 8, 9 }
};
var grid = new Grid<int>(data);

// Default iteration (row by row)
foreach (var cell in grid)
    Console.Write($"{cell} "); // 1 2 3 4 5 6 7 8 9

// Column iteration
foreach (var cell in grid.ByColumns())
    Console.Write($"{cell} "); // 1 4 7 2 5 8 3 6 9

// Border cells
foreach (var (x, y, val) in grid.Border())
    Console.Write($"{val} "); // 1 2 3 6 9 8 7 4

// Neighbors of center cell
foreach (var (x, y, val) in grid.Neighbors(1, 1))
    Console.Write($"{val} "); // 1 2 3 4 6 7 8 9
```

### The Magic Keyword: `yield return`

`yield return` is C#'s way of making iterators easy. It **pauses** the method and returns one value at a time:

```csharp
// This generates numbers lazily — one at a time, on demand
public static IEnumerable<int> Fibonacci()
{
    int a = 0, b = 1;
    while (true) // Infinite sequence!
    {
        yield return a;
        (a, b) = (b, a + b);
    }
}

// Only computes as many as you need
var first10 = Fibonacci().Take(10).ToList();
// [0, 1, 1, 2, 3, 5, 8, 13, 21, 34]
```

### Advent of Code Example

Generating directions or spiral coordinates:

```csharp
// Generate coordinates in a spiral pattern (useful for AoC 2017 Day 3!)
public static IEnumerable<(int x, int y)> Spiral()
{
    int x = 0, y = 0;
    yield return (0, 0);

    for (int layer = 1; ; layer++)
    {
        x++; // Step right to start new layer
        for (int i = 0; i < 2 * layer - 1; i++) yield return (x, --y); // Up
        for (int i = 0; i < 2 * layer; i++)     yield return (--x, y); // Left
        for (int i = 0; i < 2 * layer; i++)     yield return (x, ++y); // Down
        for (int i = 0; i < 2 * layer; i++)     yield return (++x, y); // Right
    }
}

// Find the 12345th spiral coordinate
var pos = Spiral().ElementAt(12345);
```

## How It Works Step by Step

1. The collection implements `IEnumerable<T>` (it's "iterable")
2. `GetEnumerator()` returns an `IEnumerator<T>` (the actual iterator)
3. The enumerator has `Current` (the current element) and `MoveNext()` (advance to next)
4. `foreach` calls `MoveNext()` repeatedly until it returns `false`
5. `yield return` lets you write this without manually implementing `IEnumerator<T>`

## Watch Out For

- **Multiple enumeration** — iterating an `IEnumerable` twice may execute the logic twice. Use `.ToList()` if you need to iterate multiple times
- **Infinite sequences** — `yield return` can create infinite sequences. Always use `.Take()` or a break condition
- **Deferred execution** — the code inside an iterator doesn't run until you start iterating

## Further Reading

- [Refactoring Guru — Iterator](https://refactoring.guru/design-patterns/iterator)
- [Microsoft — Iterators in C#](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/iterators)
- [Microsoft — yield return](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/statements/yield)
