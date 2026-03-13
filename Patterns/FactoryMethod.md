# Factory Method Pattern

**Category:** Creational

## What Is It?

The Factory Method pattern defines an interface for creating objects, but lets **subclasses decide which class to instantiate**. Instead of calling `new` directly, you ask a factory to create the object for you.

Think of it like ordering at a restaurant — you say "I want a burger" and the kitchen (factory) decides exactly how to make it. You don't go into the kitchen yourself.

## When Would You Use It?

- When you don't know ahead of time what type of object you need
- When you want to let subclasses control what gets created
- When creation logic is complex and you want to keep it in one place
- When you want to easily add new types without changing existing code

## The Problem It Solves

Without a factory, your code ends up full of `if/else` or `switch` statements deciding what to create:

```csharp
// This is messy and violates the Open/Closed Principle
if (type == "circle") return new Circle();
else if (type == "square") return new Square();
else if (type == "triangle") return new Triangle();
// Every new shape means editing this code...
```

## C# Example

### The Setup

```csharp
// The product interface — what all created objects share
public interface IEnemy
{
    string Name { get; }
    int Health { get; }
    void Attack();
}

// Concrete products
public class Goblin : IEnemy
{
    public string Name => "Goblin";
    public int Health => 30;
    public void Attack() => Console.WriteLine("Goblin slashes with a rusty sword!");
}

public class Dragon : IEnemy
{
    public string Name => "Dragon";
    public int Health => 500;
    public void Attack() => Console.WriteLine("Dragon breathes fire!");
}

public class Skeleton : IEnemy
{
    public string Name => "Skeleton";
    public int Health => 50;
    public void Attack() => Console.WriteLine("Skeleton throws a bone!");
}
```

### The Factory

```csharp
// The factory that creates enemies
public static class EnemyFactory
{
    public static IEnemy Create(string type)
    {
        return type.ToLower() switch
        {
            "goblin"   => new Goblin(),
            "dragon"   => new Dragon(),
            "skeleton" => new Skeleton(),
            _ => throw new ArgumentException($"Unknown enemy type: {type}")
        };
    }
}
```

### Using It

```csharp
// The calling code doesn't need to know about Goblin, Dragon, etc.
IEnemy enemy = EnemyFactory.Create("dragon");
Console.WriteLine($"{enemy.Name} has {enemy.Health} HP");
enemy.Attack(); // "Dragon breathes fire!"
```

### Advent of Code Example

Parsing different puzzle input formats:

```csharp
public interface IPuzzleSolver
{
    long SolvePart1(string[] input);
    long SolvePart2(string[] input);
}

public static class SolverFactory
{
    public static IPuzzleSolver Create(int day)
    {
        return day switch
        {
            1  => new Day01Solver(),
            2  => new Day02Solver(),
            3  => new Day03Solver(),
            // Easy to add new days!
            _ => throw new ArgumentException($"No solver for day {day}")
        };
    }
}

// Usage
var solver = SolverFactory.Create(5);
var answer = solver.SolvePart1(input);
```

## How It Works Step by Step

1. Define an **interface** (or abstract class) for the objects you want to create
2. Create **concrete classes** that implement that interface
3. Build a **factory** that returns the interface type but creates the specific concrete class
4. Callers only work with the **interface** — they never see the concrete types

## Watch Out For

- **Over-engineering** — if you only have 2-3 types and they rarely change, a simple `switch` is fine. Don't add a factory just because you can
- **Type explosion** — if you end up with 50 factory classes, you might need a different approach

## Further Reading

- [Refactoring Guru — Factory Method](https://refactoring.guru/design-patterns/factory-method)
- [DoFactory — Factory Method](https://www.dofactory.com/net/factory-method-design-pattern)
- [Source Making — Factory Method](https://sourcemaking.com/design_patterns/factory_method)
