# Command Pattern

**Category:** Behavioral

## What Is It?

The Command pattern turns a request into a **stand-alone object** that contains all the information about the request. This lets you queue, log, and undo operations.

Think of it like a restaurant order ticket — instead of the waiter shouting at the cook, they write the order on a slip. The slip can be queued, modified, or even cancelled. The cook doesn't need to know who ordered it.

## When Would You Use It?

- **Undo/Redo** — the killer use case. Each command knows how to undo itself
- **Queuing operations** — process commands later or in a specific order
- **Logging/auditing** — record every operation that was performed
- **Macro recording** — record a sequence of commands and replay them
- **Transaction systems** — execute a batch of commands, roll back if any fail

## The Problem It Solves

Without Command, undo is incredibly hard. You'd have to somehow remember the previous state of everything that changed. With Command, each operation is an object that knows how to do *and undo* itself.

## C# Example

### The Command Interface

```csharp
public interface ICommand
{
    void Execute();
    void Undo();
}
```

### Concrete Commands

```csharp
public class MoveCommand : ICommand
{
    private readonly Player _player;
    private readonly int _dx, _dy;
    private int _prevX, _prevY; // Saved for undo

    public MoveCommand(Player player, int dx, int dy)
    {
        _player = player;
        _dx = dx;
        _dy = dy;
    }

    public void Execute()
    {
        _prevX = _player.X;
        _prevY = _player.Y;
        _player.X += _dx;
        _player.Y += _dy;
        Console.WriteLine($"Moved to ({_player.X}, {_player.Y})");
    }

    public void Undo()
    {
        _player.X = _prevX;
        _player.Y = _prevY;
        Console.WriteLine($"Undo: back to ({_player.X}, {_player.Y})");
    }
}

public class AttackCommand : ICommand
{
    private readonly Enemy _enemy;
    private readonly int _damage;
    private int _prevHealth;

    public AttackCommand(Enemy enemy, int damage)
    {
        _enemy = enemy;
        _damage = damage;
    }

    public void Execute()
    {
        _prevHealth = _enemy.Health;
        _enemy.Health -= _damage;
        Console.WriteLine($"Dealt {_damage} damage! Enemy HP: {_enemy.Health}");
    }

    public void Undo()
    {
        _enemy.Health = _prevHealth;
        Console.WriteLine($"Undo: Enemy HP restored to {_enemy.Health}");
    }
}
```

### The Invoker (Manages Command History)

```csharp
public class CommandHistory
{
    private readonly Stack<ICommand> _undoStack = new();
    private readonly Stack<ICommand> _redoStack = new();

    public void Execute(ICommand command)
    {
        command.Execute();
        _undoStack.Push(command);
        _redoStack.Clear(); // New action invalidates redo history
    }

    public void Undo()
    {
        if (_undoStack.Count == 0) return;
        var command = _undoStack.Pop();
        command.Undo();
        _redoStack.Push(command);
    }

    public void Redo()
    {
        if (_redoStack.Count == 0) return;
        var command = _redoStack.Pop();
        command.Execute();
        _undoStack.Push(command);
    }
}
```

### Using It

```csharp
var player = new Player { X = 0, Y = 0 };
var enemy = new Enemy { Health = 100 };
var history = new CommandHistory();

// Execute commands
history.Execute(new MoveCommand(player, 1, 0));   // Moved to (1, 0)
history.Execute(new MoveCommand(player, 0, 1));   // Moved to (1, 1)
history.Execute(new AttackCommand(enemy, 25));     // Dealt 25 damage! HP: 75

// Undo!
history.Undo(); // Undo: Enemy HP restored to 100
history.Undo(); // Undo: back to (1, 0)

// Redo!
history.Redo(); // Moved to (1, 1)
```

### Advent of Code Example

Many AoC puzzles have you follow a sequence of instructions — that's the Command pattern!

```csharp
// Day puzzle: follow movement instructions
public interface IInstruction
{
    void Execute(State state);
}

public class Forward : IInstruction
{
    private readonly int _amount;
    public Forward(int amount) => _amount = amount;
    public void Execute(State state) => state.X += _amount * state.DirX;
}

public class TurnLeft : IInstruction
{
    public void Execute(State state) => (state.DirX, state.DirY) = (state.DirY, -state.DirX);
}

// Parse input into commands, then execute them all
List<IInstruction> instructions = ParseInput(lines);
var state = new State();
foreach (var instruction in instructions)
    instruction.Execute(state);
```

## How It Works Step by Step

1. Define a **Command interface** with `Execute()` and optionally `Undo()`
2. Create **concrete command classes** that encapsulate an action and its parameters
3. Commands **save state** before executing (for undo support)
4. An **invoker** stores and manages the command history

## Watch Out For

- **Memory usage** — storing every command can use a lot of memory. Consider limiting history size
- **Complex undo** — some operations are hard to reverse (deleting a file, sending an email)
- **Overkill** — if you don't need undo/redo or queuing, a simple method call is fine

## Further Reading

- [Refactoring Guru — Command](https://refactoring.guru/design-patterns/command)
- [DoFactory — Command](https://www.dofactory.com/net/command-design-pattern)
- [Source Making — Command](https://sourcemaking.com/design_patterns/command)
