# Observer Pattern

**Category:** Behavioral

## What Is It?

The Observer pattern lets an object (the **subject**) notify a list of dependents (the **observers**) automatically when its state changes.

Think of it like subscribing to a YouTube channel — when a new video is posted, all subscribers get notified. You don't have to keep checking manually.

## When Would You Use It?

- When a change to one object requires updating others, and you don't know how many
- Event systems (button clicks, game events, notifications)
- When you want loose coupling — the subject doesn't need to know *what* the observers are, just that they exist

## The Problem It Solves

Without Observer, objects have to constantly check ("poll") for changes:

```csharp
// Bad: checking every frame if health changed
while (true)
{
    if (player.Health != lastKnownHealth)
    {
        UpdateHealthBar();
        UpdateMinimap();
        CheckAchievements();
    }
    Thread.Sleep(16);
}
```

## C# Example

### Using C# Events (The Built-In Observer Pattern!)

C# has Observer built right into the language via `events`:

```csharp
public class Player
{
    private int _health;

    // The "subject" part — an event that observers subscribe to
    public event Action<int> HealthChanged;
    public event Action PlayerDied;

    public int Health
    {
        get => _health;
        set
        {
            _health = value;
            HealthChanged?.Invoke(_health); // Notify all observers!
            if (_health <= 0)
                PlayerDied?.Invoke();
        }
    }
}

// Observers — they don't know about each other
public class HealthBar
{
    public void OnHealthChanged(int newHealth)
    {
        Console.WriteLine($"[HealthBar] Displaying: {newHealth} HP");
    }
}

public class SoundManager
{
    public void OnPlayerDied()
    {
        Console.WriteLine("[Sound] Playing death sound effect");
    }

    public void OnDamageTaken(int health)
    {
        Console.WriteLine("[Sound] Playing damage grunt");
    }
}

public class AchievementSystem
{
    private int _damageCount = 0;

    public void OnHealthChanged(int health)
    {
        _damageCount++;
        if (_damageCount >= 100)
            Console.WriteLine("[Achievement] Unlocked: 'Punching Bag'");
    }
}
```

### Wiring It Up

```csharp
var player = new Player { Health = 100 };
var healthBar = new HealthBar();
var sound = new SoundManager();
var achievements = new AchievementSystem();

// Subscribe — each observer registers itself
player.HealthChanged += healthBar.OnHealthChanged;
player.HealthChanged += sound.OnDamageTaken;
player.HealthChanged += achievements.OnHealthChanged;
player.PlayerDied += sound.OnPlayerDied;

// Now when health changes, ALL observers are notified automatically
player.Health = 75;
// Output:
// [HealthBar] Displaying: 75 HP
// [Sound] Playing damage grunt

player.Health = 0;
// Output:
// [HealthBar] Displaying: 0 HP
// [Sound] Playing damage grunt
// [Sound] Playing death sound effect

// Unsubscribe when done
player.HealthChanged -= healthBar.OnHealthChanged;
```

### Manual Implementation (To Understand the Mechanics)

```csharp
public interface IObserver<T>
{
    void Update(T value);
}

public class Subject<T>
{
    private readonly List<IObserver<T>> _observers = new();

    public void Subscribe(IObserver<T> observer) => _observers.Add(observer);
    public void Unsubscribe(IObserver<T> observer) => _observers.Remove(observer);

    protected void Notify(T value)
    {
        foreach (var observer in _observers)
            observer.Update(value);
    }
}
```

### Advent of Code Example

Tracking grid changes during a simulation:

```csharp
public class Simulation
{
    public event Action<int> StepCompleted;
    public event Action<(int x, int y), char> CellChanged;

    private char[][] _grid;

    public void RunStep(int stepNumber)
    {
        // ... simulation logic ...
        // Whenever a cell changes:
        CellChanged?.Invoke((x, y), newValue);

        StepCompleted?.Invoke(stepNumber);
    }
}

// Debug visualizer that watches the simulation
var sim = new Simulation();
sim.StepCompleted += step => Console.WriteLine($"Step {step} complete");
sim.CellChanged += (pos, val) => Console.WriteLine($"  [{pos.x},{pos.y}] = {val}");
```

## How It Works Step by Step

1. The **Subject** maintains a list of observers and has methods to add/remove them
2. **Observers** register themselves with the subject
3. When the subject's state changes, it **notifies all observers**
4. Each observer **reacts independently** to the notification

## Watch Out For

- **Memory leaks** — if you subscribe but never unsubscribe, the subject holds a reference to the observer forever. Use `event -= handler` or weak references
- **Order of notification** — observers are notified in subscription order, but don't rely on this
- **Cascading updates** — Observer A reacts by changing something that triggers Observer B, which triggers Observer C... this can cause infinite loops

## Further Reading

- [Refactoring Guru — Observer](https://refactoring.guru/design-patterns/observer)
- [Microsoft — Events in C#](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/events/)
- [DoFactory — Observer](https://www.dofactory.com/net/observer-design-pattern)
