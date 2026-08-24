# DCIT 318 – Assignment 2

Three C# console applications built with .NET 8, each demonstrating a core object-oriented programming concept:

1. [InheritanceDemo](#1-inheritancedemo)
2. [AbstractClassesDemo](#2-abstractclassesdemo)
3. [InterfacesDemo](#3-interfacesdemo)

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download) installed

## How to Run

Each app lives in its own folder. Navigate into a folder and run it with `dotnet run`:

```bash
cd InheritanceDemo
dotnet run
```

```bash
cd AbstractClassesDemo
dotnet run
```

```bash
cd InterfacesDemo
dotnet run
```

---

## 1. InheritanceDemo

Demonstrates **inheritance** and **method overriding**.

**How it works:**
- A base class `Animal` has a `virtual` method `MakeSound()` that prints `"Some generic sound"`.
- `Dog` and `Cat` inherit from `Animal` and each `override` `MakeSound()` with their own behavior.
- The program creates one instance of each class and calls `MakeSound()` on all three, showing how the same method call produces different output depending on the object's actual type.

**Output:**
```
Some generic sound
Bark
Meow
```

---

## 2. AbstractClassesDemo

Demonstrates **abstract classes** and **abstract methods**.

**How it works:**
- An abstract class `Shape` declares an abstract method `GetArea()` with no implementation — it cannot be instantiated on its own.
- `Circle` and `Rectangle` inherit from `Shape` and are each required to implement `GetArea()` with their own area formula.
- The program creates a `Circle` (radius 5) and a `Rectangle` (4 x 6) and displays their calculated areas.

**Output:**
```
Circle area (radius 5): 78.54
Rectangle area (4 x 6): 24.00
```

---

## 3. InterfacesDemo

Demonstrates **interfaces**.

**How it works:**
- An interface `IMovable` defines a contract with a single method, `Move()`, but no implementation.
- `Car` and `Bicycle` are unrelated classes (no shared base class) that both implement `IMovable`, each with their own version of `Move()`.
- The program creates a `Car` and a `Bicycle`, referenced as `IMovable`, and calls `Move()` on each — showing how interfaces let different classes be used interchangeably through a shared contract.

**Output:**
```
Car is moving
Bicycle is moving
```
