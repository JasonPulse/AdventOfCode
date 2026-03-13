# Design Patterns in C#

Design patterns are **reusable solutions to common problems** in software design. They aren't code you copy-paste — they're templates for how to solve a problem that you adapt to your situation.

Think of them like cooking techniques: once you learn how to braise, you can braise anything. Once you learn the Observer pattern, you can apply it anywhere events need to notify listeners.

## Why Learn Them?

- **Common vocabulary** — saying "use a Singleton" is faster than explaining the whole concept
- **Proven solutions** — these patterns have been battle-tested for decades
- **Better code structure** — they guide you toward flexible, maintainable designs
- **Interview prep** — they come up constantly in technical interviews

## The Three Categories

### Creational Patterns (How objects are created)
| Pattern | What It Does | File |
|---------|-------------|------|
| Singleton | Ensures only one instance of a class exists | [Singleton.md](Singleton.md) |
| Factory Method | Lets subclasses decide which class to instantiate | [FactoryMethod.md](FactoryMethod.md) |
| Builder | Constructs complex objects step by step | [Builder.md](Builder.md) |

### Structural Patterns (How objects are composed)
| Pattern | What It Does | File |
|---------|-------------|------|
| Adapter | Makes incompatible interfaces work together | [Adapter.md](Adapter.md) |
| Decorator | Adds behavior to objects dynamically | [Decorator.md](Decorator.md) |
| Facade | Provides a simplified interface to a complex system | [Facade.md](Facade.md) |

### Behavioral Patterns (How objects communicate)
| Pattern | What It Does | File |
|---------|-------------|------|
| Observer | Notifies multiple objects when something changes | [Observer.md](Observer.md) |
| Strategy | Swaps algorithms at runtime | [Strategy.md](Strategy.md) |
| Command | Turns a request into a stand-alone object | [Command.md](Command.md) |
| Iterator | Traverses a collection without exposing its internals | [Iterator.md](Iterator.md) |

## Recommended Reading

- [Refactoring Guru — Design Patterns](https://refactoring.guru/design-patterns) — Best visual explanations, free
- [DoFactory — C# Design Patterns](https://www.dofactory.com/net/design-patterns) — C#-specific examples
- [Source Making — Design Patterns](https://sourcemaking.com/design_patterns) — Great explanations with real-world analogies
- **Book:** *Head First Design Patterns* by Eric Freeman — Beginner-friendly with illustrations
- **Book:** *Design Patterns: Elements of Reusable Object-Oriented Software* (Gang of Four) — The original classic
