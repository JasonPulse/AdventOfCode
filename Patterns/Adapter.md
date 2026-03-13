# Adapter Pattern

**Category:** Structural

## What Is It?

The Adapter pattern lets two **incompatible interfaces work together**. It wraps an existing class with a new interface so it can be used where it otherwise couldn't.

Think of it like a power plug adapter when you travel — your US plug doesn't fit a European socket, so you use an adapter in between. The plug and socket don't change, but now they work together.

## When Would You Use It?

- When you need to use an existing class but its interface doesn't match what you need
- When integrating third-party libraries into your code
- When wrapping legacy code with a modern interface
- When you want to create a reusable class that works with classes that don't have compatible interfaces

## The Problem It Solves

You have code that expects one interface, but the object you want to use has a different one:

```csharp
// Your code expects this
interface IRenderer { void Render(string data); }

// But the library you want to use has this
class FancyLibrary { void DrawScreen(byte[] pixels) { ... } }

// These don't match! Adapter to the rescue.
```

## C# Example

### The Problem

```csharp
// Your application works with this interface
public interface IWeatherService
{
    double GetTemperatureCelsius(string city);
}

// But the third-party API returns Fahrenheit with a different method name
public class OldWeatherApi
{
    public double FetchTempF(string location)
    {
        // Imagine this calls an actual API
        return 72.0; // Returns Fahrenheit
    }
}
```

### The Adapter

```csharp
// The adapter makes OldWeatherApi look like IWeatherService
public class WeatherApiAdapter : IWeatherService
{
    private readonly OldWeatherApi _oldApi;

    public WeatherApiAdapter(OldWeatherApi oldApi)
    {
        _oldApi = oldApi;
    }

    public double GetTemperatureCelsius(string city)
    {
        double fahrenheit = _oldApi.FetchTempF(city);
        return (fahrenheit - 32) * 5.0 / 9.0; // Convert to Celsius
    }
}
```

### Using It

```csharp
// Your code only knows about IWeatherService — clean!
IWeatherService weather = new WeatherApiAdapter(new OldWeatherApi());
double temp = weather.GetTemperatureCelsius("London");
Console.WriteLine($"Temperature: {temp:F1}C"); // "Temperature: 22.2C"
```

### Advent of Code Example

Adapting different input formats to a common interface:

```csharp
public interface IPuzzleInput
{
    int[][] GetGrid();
}

// Some days give comma-separated values
public class CsvInput
{
    public string RawData { get; set; }
    public string[] GetRows() => RawData.Split('\n');
}

// Adapter makes CSV input look like a grid
public class CsvToGridAdapter : IPuzzleInput
{
    private readonly CsvInput _csv;

    public CsvToGridAdapter(CsvInput csv) => _csv = csv;

    public int[][] GetGrid()
    {
        return _csv.GetRows()
            .Select(row => row.Split(',').Select(int.Parse).ToArray())
            .ToArray();
    }
}

// Usage
var csv = new CsvInput { RawData = "1,2,3\n4,5,6\n7,8,9" };
IPuzzleInput input = new CsvToGridAdapter(csv);
int[][] grid = input.GetGrid();
```

## How It Works Step by Step

1. You have a **target interface** that your code expects
2. You have an **existing class** with an incompatible interface
3. You create an **adapter class** that implements the target interface
4. Inside the adapter, you **translate calls** from the target interface to the existing class

## Real-World C# Examples You've Probably Seen

```csharp
// StreamReader adapts a Stream (bytes) to a TextReader (strings)
using var reader = new StreamReader(fileStream);

// Array.AsReadOnly adapts an array to IReadOnlyList
IReadOnlyList<int> readOnly = Array.AsReadOnly(myArray);
```

## Watch Out For

- **Don't adapt everything** — if you control both interfaces, just make them compatible directly
- **Keep it thin** — the adapter should only translate, not add significant new logic

## Further Reading

- [Refactoring Guru — Adapter](https://refactoring.guru/design-patterns/adapter)
- [DoFactory — Adapter](https://www.dofactory.com/net/adapter-design-pattern)
- [Source Making — Adapter](https://sourcemaking.com/design_patterns/adapter)
