# Builder Pattern

**Category:** Creational

## What Is It?

The Builder pattern lets you construct complex objects **step by step**. Instead of a constructor with 15 parameters, you chain together method calls that each set one piece.

Think of it like ordering a custom sandwich — you start with bread, then add meat, cheese, lettuce, sauce, etc. Each step is optional and you build it up piece by piece.

## When Would You Use It?

- When a constructor would need many parameters (especially optional ones)
- When you want to create different representations of the same object
- When object creation involves multiple steps
- When you want the code to read like English

## The Problem It Solves

Constructors with many parameters are confusing:

```csharp
// What do these booleans and numbers mean?!
var character = new Character("Warrior", 100, 50, 30, true, false, "Steel Armor", "Broadsword");
```

## C# Example

### The Builder

```csharp
public class Character
{
    public string Class { get; set; }
    public int Health { get; set; }
    public int Strength { get; set; }
    public int Intelligence { get; set; }
    public string Weapon { get; set; }
    public string Armor { get; set; }
    public List<string> Abilities { get; set; } = new();

    public override string ToString() =>
        $"{Class} | HP:{Health} STR:{Strength} INT:{Intelligence} | {Weapon} + {Armor}";
}

public class CharacterBuilder
{
    private readonly Character _character = new();

    public CharacterBuilder WithClass(string className)
    {
        _character.Class = className;
        return this; // Return "this" to enable chaining
    }

    public CharacterBuilder WithHealth(int health)
    {
        _character.Health = health;
        return this;
    }

    public CharacterBuilder WithStrength(int str)
    {
        _character.Strength = str;
        return this;
    }

    public CharacterBuilder WithIntelligence(int intel)
    {
        _character.Intelligence = intel;
        return this;
    }

    public CharacterBuilder WithWeapon(string weapon)
    {
        _character.Weapon = weapon;
        return this;
    }

    public CharacterBuilder WithArmor(string armor)
    {
        _character.Armor = armor;
        return this;
    }

    public CharacterBuilder WithAbility(string ability)
    {
        _character.Abilities.Add(ability);
        return this;
    }

    // The final step — give back the built object
    public Character Build() => _character;
}
```

### Using It

```csharp
// Reads like English — crystal clear what each value means
var warrior = new CharacterBuilder()
    .WithClass("Warrior")
    .WithHealth(100)
    .WithStrength(50)
    .WithIntelligence(10)
    .WithWeapon("Broadsword")
    .WithArmor("Steel Plate")
    .WithAbility("Shield Bash")
    .WithAbility("Whirlwind")
    .Build();

var mage = new CharacterBuilder()
    .WithClass("Mage")
    .WithHealth(60)
    .WithStrength(10)
    .WithIntelligence(80)
    .WithWeapon("Staff")
    .WithArmor("Silk Robes")
    .WithAbility("Fireball")
    .WithAbility("Teleport")
    .Build();
```

### You Already Use This Pattern!

C# has builders built into the standard library:

```csharp
// StringBuilder — the classic builder
var sb = new StringBuilder()
    .Append("Hello")
    .Append(" ")
    .Append("World")
    .ToString();

// LINQ — chain operations step by step
var result = numbers
    .Where(n => n > 5)
    .OrderBy(n => n)
    .Select(n => n * 2)
    .ToList();
```

### Advent of Code Example

Building a grid/map from puzzle input:

```csharp
public class GridBuilder
{
    private readonly Dictionary<(int x, int y), char> _cells = new();
    private char _defaultChar = '.';

    public GridBuilder FromInput(string[] lines)
    {
        for (int y = 0; y < lines.Length; y++)
            for (int x = 0; x < lines[y].Length; x++)
                _cells[(x, y)] = lines[y][x];
        return this;
    }

    public GridBuilder WithDefault(char c)
    {
        _defaultChar = c;
        return this;
    }

    public Grid Build() => new Grid(_cells, _defaultChar);
}

// Usage
var grid = new GridBuilder()
    .FromInput(puzzleInput)
    .WithDefault('#')
    .Build();
```

## How It Works Step by Step

1. Create a **Builder class** with methods for each configuration option
2. Each method **returns `this`** so you can chain calls (fluent interface)
3. A **`Build()` method** at the end returns the finished object
4. The caller chains together only the steps they need

## Watch Out For

- **Overkill for simple objects** — if your class has 2-3 properties, just use a constructor or object initializer
- C# already has **object initializers** (`new Thing { Prop = value }`) which cover many builder use cases

## Further Reading

- [Refactoring Guru — Builder](https://refactoring.guru/design-patterns/builder)
- [DoFactory — Builder](https://www.dofactory.com/net/builder-design-pattern)
- [Source Making — Builder](https://sourcemaking.com/design_patterns/builder)
