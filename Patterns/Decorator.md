# Decorator Pattern

**Category:** Structural

## What Is It?

The Decorator pattern lets you **add new behavior to objects dynamically** by wrapping them in other objects. Each wrapper (decorator) adds one piece of functionality, and you can stack them.

Think of it like getting dressed — you start with a t-shirt, then add a hoodie, then a jacket. Each layer adds warmth without replacing the ones underneath.

## When Would You Use It?

- When you want to add responsibilities to objects without modifying their class
- When extending behavior through inheritance would create too many subclasses
- When you want to combine behaviors flexibly at runtime
- When you need to add/remove behavior dynamically

## The Problem It Solves

Say you have a `Coffee` class and want to offer milk, sugar, whipped cream, etc. With inheritance you'd need: `CoffeeWithMilk`, `CoffeeWithSugar`, `CoffeeWithMilkAndSugar`, `CoffeeWithMilkAndWhip`... the combinations explode!

## C# Example

### The Setup

```csharp
// The base interface
public interface IAttack
{
    string Description { get; }
    int Damage { get; }
}

// The base implementation
public class BasicSword : IAttack
{
    public string Description => "Sword";
    public int Damage => 10;
}
```

### The Decorators

```csharp
// Base decorator — wraps an IAttack and delegates to it
public abstract class AttackDecorator : IAttack
{
    protected readonly IAttack _inner;
    protected AttackDecorator(IAttack inner) => _inner = inner;
    public virtual string Description => _inner.Description;
    public virtual int Damage => _inner.Damage;
}

// Fire enchantment — adds fire damage
public class FireEnchantment : AttackDecorator
{
    public FireEnchantment(IAttack inner) : base(inner) { }
    public override string Description => $"{_inner.Description} + Fire";
    public override int Damage => _inner.Damage + 5;
}

// Poison coating — adds poison damage
public class PoisonCoating : AttackDecorator
{
    public PoisonCoating(IAttack inner) : base(inner) { }
    public override string Description => $"{_inner.Description} + Poison";
    public override int Damage => _inner.Damage + 3;
}

// Critical hit — doubles damage
public class CriticalHit : AttackDecorator
{
    public CriticalHit(IAttack inner) : base(inner) { }
    public override string Description => $"CRIT! {_inner.Description}";
    public override int Damage => _inner.Damage * 2;
}
```

### Using It — Stack Decorators!

```csharp
IAttack attack = new BasicSword();
Console.WriteLine($"{attack.Description}: {attack.Damage} dmg");
// "Sword: 10 dmg"

attack = new FireEnchantment(attack);
Console.WriteLine($"{attack.Description}: {attack.Damage} dmg");
// "Sword + Fire: 15 dmg"

attack = new PoisonCoating(attack);
Console.WriteLine($"{attack.Description}: {attack.Damage} dmg");
// "Sword + Fire + Poison: 18 dmg"

attack = new CriticalHit(attack);
Console.WriteLine($"{attack.Description}: {attack.Damage} dmg");
// "CRIT! Sword + Fire + Poison: 36 dmg"
```

### You Already Use This Pattern!

C# Streams are decorators:

```csharp
// Each stream wraps and adds behavior to the one inside it
Stream file = File.OpenRead("data.bin");                  // Raw file bytes
Stream buffered = new BufferedStream(file);               // + Buffering
Stream gzip = new GZipStream(buffered, CompressionMode.Decompress); // + Decompression
StreamReader reader = new StreamReader(gzip);              // + Text decoding
```

### Advent of Code Example

Decorating a grid with behaviors:

```csharp
public interface IGrid
{
    char GetCell(int x, int y);
}

public class BasicGrid : IGrid
{
    private readonly char[][] _data;
    public BasicGrid(char[][] data) => _data = data;
    public char GetCell(int x, int y) => _data[y][x];
}

// Wrapping grid — coordinates wrap around edges
public class WrappingGrid : IGrid
{
    private readonly IGrid _inner;
    private readonly int _width, _height;

    public WrappingGrid(IGrid inner, int width, int height)
    {
        _inner = inner;
        _width = width;
        _height = height;
    }

    public char GetCell(int x, int y)
    {
        // Mod so coordinates wrap around (useful for AoC toboggan problems!)
        return _inner.GetCell(((x % _width) + _width) % _width,
                              ((y % _height) + _height) % _height);
    }
}
```

## How It Works Step by Step

1. Define an **interface** for the base behavior
2. Create a **concrete class** implementing it
3. Create **decorator classes** that also implement the interface but wrap another instance
4. Each decorator **delegates to the wrapped object** and adds its own behavior
5. **Stack decorators** by wrapping decorators in other decorators

## Watch Out For

- **Order matters** — `CriticalHit(PoisonCoating(sword))` is different from `PoisonCoating(CriticalHit(sword))`
- **Debugging** — deeply nested decorators can be hard to trace through
- **Keep it simple** — if you only need one or two variations, a simple `if` statement might be clearer

## Further Reading

- [Refactoring Guru — Decorator](https://refactoring.guru/design-patterns/decorator)
- [DoFactory — Decorator](https://www.dofactory.com/net/decorator-design-pattern)
- [Source Making — Decorator](https://sourcemaking.com/design_patterns/decorator)
