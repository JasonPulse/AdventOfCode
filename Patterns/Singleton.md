# Singleton Pattern

**Category:** Creational

## What Is It?

The Singleton pattern ensures a class has **only one instance** and provides a global point of access to it.

Think of it like a president of a country — there's only one at a time, and everyone knows how to refer to them.

## When Would You Use It?

- Database connections (you don't want 1,000 separate connections)
- Configuration/settings managers
- Logging services
- Caches
- Thread pools

Basically, anytime creating multiple instances would cause problems or waste resources.

## The Problem It Solves

Without Singleton, any code can do `new DatabaseConnection()` and create as many instances as it wants. This can exhaust resources, cause conflicts, or lead to inconsistent state.

## C# Example

### Basic Thread-Safe Singleton

```csharp
public class GameSettings
{
    // The single instance — created lazily and thread-safe
    private static readonly Lazy<GameSettings> _instance =
        new Lazy<GameSettings>(() => new GameSettings());

    // Private constructor — nobody outside can call "new GameSettings()"
    private GameSettings()
    {
        Difficulty = "Normal";
        Volume = 50;
    }

    // The global access point
    public static GameSettings Instance => _instance.Value;

    // Actual properties
    public string Difficulty { get; set; }
    public int Volume { get; set; }
}
```

### Using It

```csharp
// Anywhere in your code — always the same instance
GameSettings.Instance.Difficulty = "Hard";
GameSettings.Instance.Volume = 80;

// Later, in a completely different class...
Console.WriteLine(GameSettings.Instance.Difficulty); // "Hard"
Console.WriteLine(GameSettings.Instance.Volume);     // 80
```

### Advent of Code Example

Imagine you're parsing puzzle input and want to cache it so you don't re-read the file:

```csharp
public class PuzzleInputCache
{
    private static readonly Lazy<PuzzleInputCache> _instance =
        new Lazy<PuzzleInputCache>(() => new PuzzleInputCache());

    private readonly Dictionary<int, string[]> _cache = new();

    private PuzzleInputCache() { }

    public static PuzzleInputCache Instance => _instance.Value;

    public string[] GetInput(int day)
    {
        if (!_cache.ContainsKey(day))
        {
            _cache[day] = File.ReadAllLines($"Inputs/day{day}.txt");
        }
        return _cache[day];
    }
}
```

## How It Works Step by Step

1. The constructor is **private** — so no one can call `new`
2. A **static field** holds the one and only instance
3. A **static property** (`Instance`) gives everyone access to it
4. `Lazy<T>` ensures it's only created when first accessed and is thread-safe

## Watch Out For

- **Overuse** — Singletons are basically global variables. Too many and your code becomes hard to test and tightly coupled
- **Testing** — Hard to mock in unit tests (consider using interfaces + dependency injection instead for production code)
- **Hidden dependencies** — Code that uses `Singleton.Instance` has a hidden dependency that isn't visible from the constructor

## Further Reading

- [Refactoring Guru — Singleton](https://refactoring.guru/design-patterns/singleton)
- [Microsoft — Singleton in C#](https://learn.microsoft.com/en-us/dotnet/fundamentals/runtime-libraries/system-lazy-1)
- [DoFactory — Singleton](https://www.dofactory.com/net/singleton-design-pattern)
