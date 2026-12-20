# Advanced C# Generics Project

A practical console project answering the 20 questions in the supplied Advanced C# / ASP.NET worksheet.

## Requirements
- .NET 8 SDK
- Visual Studio, Visual Studio Code, or any editor that supports C#

## Run
Open a terminal in this folder and execute:

```bash
dotnet run
```

## Project contents
- `Container<T>` with `Add` and `Get`
- `Pair<TKey, TValue>` with two type parameters
- Generic `Swap<T>` and `FindMax<T>` methods
- `IRepository<T>` and an in-memory implementation
- Examples of `struct`, `class`, `new()`, interface, base-class, and multiple constraints
- `default` keyword and `SafeList<T>`
- Covariance (`out`) and contravariance (`in`)
- Static members in generic types
- Inheritance from a generic class
- `Cache<TKey, TValue>` with Add, Get, Remove, Contains, and expiration support

## Notes
The project is intentionally kept as a single console application so it is easy to open, run, and submit. Each section is labeled with the corresponding worksheet question number.
