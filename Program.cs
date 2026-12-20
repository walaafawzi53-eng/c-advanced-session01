using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

// Advanced C# - Generics (Q1 to Q20)
// Run: dotnet run

Console.WriteLine("=== Advanced C# Generics Project ===\n");

// Q2: Generic Container<T>
var numbers = new Container<int>();
numbers.Add(10);
numbers.Add(20);
Console.WriteLine($"Q2 Container: {numbers.Get(0)}, {numbers.Get(1)}");

// Q3: Multiple type parameters
var student = new Pair<int, string>(101, "Mona");
Console.WriteLine($"Q3 Pair: ID={student.Key}, Name={student.Value}");

// Q4: Generic Swap<T>
int first = 5, second = 9;
GenericMethods.Swap(ref first, ref second);
Console.WriteLine($"Q4 Swap: first={first}, second={second}");

// Q5: FindMax<T>
Console.WriteLine($"Q5 FindMax: {GenericMethods.FindMax(7, 15, 3)}");

// Q6: Generic interface
IRepository<string> repository = new InMemoryRepository<string>();
repository.Add("C#");
Console.WriteLine($"Q6 Repository item: {repository.GetAll()[0]}");

// Q7-Q12: Constraints
Console.WriteLine($"Q7 Struct constraint: {ConstraintExamples.DescribeValueType(25)}");
Console.WriteLine($"Q8 Class constraint: {ConstraintExamples.DescribeReferenceType("Hello")}");
var created = ConstraintExamples.CreateInstance<StringBuilder>();
Console.WriteLine($"Q9 New() constraint: {created.GetType().Name}");
Console.WriteLine($"Q10 Interface constraint: {ConstraintExamples.Save(new Report())}");
Console.WriteLine($"Q11 Base class constraint: {ConstraintExamples.GetTitle(new Book())}");
Console.WriteLine($"Q12 Multiple constraints: {ConstraintExamples.BuildAndSave<Report>()}");

// Q13-Q14: default and SafeList<T>
var safeList = new SafeList<string>();
safeList.Add("Generics");
Console.WriteLine($"Q13 default(int) = {default(int)}, default(string) = {default(string) ?? "null"}");
Console.WriteLine($"Q14 valid index: {safeList.Get(0)}");
Console.WriteLine($"Q14 invalid index: {safeList.Get(10) ?? "default (null)"}");

// Q15: Covariance (out)
IProducer<Dog> dogs = new DogProducer();
IProducer<Animal> animals = dogs;
Console.WriteLine($"Q15 Covariance: {animals.Produce().Name}");

// Q16: Contravariance (in)
IConsumer<Animal> animalConsumer = new AnimalConsumer();
IConsumer<Dog> dogConsumer = animalConsumer;
dogConsumer.Consume(new Dog());
Console.WriteLine("Q16 Contravariance: Dog accepted by an Animal consumer.");

// Q17: Difference
Console.WriteLine("Q17 Covariance: output type can be more general (out). Contravariance: input type can be more specific (in).");

// Q18: Static members in generic types
var intCounter1 = new GenericCounter<int>();
var intCounter2 = new GenericCounter<int>();
var stringCounter = new GenericCounter<string>();
intCounter1.Increment();
intCounter2.Increment();
stringCounter.Increment();
Console.WriteLine($"Q18 Static counters: int={GenericCounter<int>.Count}, string={GenericCounter<string>.Count}");

// Q19: Inherit from generic class
var special = new SpecialContainer<string>();
special.Add("Inherited generic class");
Console.WriteLine($"Q19 Inheritance: {special.Get(0)}");

// Q20: Generic cache with expiration
var cache = new Cache<string, string>();
cache.Add("course", "Advanced C#", TimeSpan.FromMinutes(5));
Console.WriteLine($"Q20 Contains before expiry: {cache.Contains("course")}");
Console.WriteLine($"Q20 Get: {cache.Get("course")}");
cache.Remove("course");
Console.WriteLine($"Q20 Contains after remove: {cache.Contains("course")}");

Console.WriteLine("\nAll demonstrations completed.");

// Q2
public class Container<T>
{
    private readonly List<T> _items = new();
    public void Add(T item) => _items.Add(item);

    public T? Get(int index)
    {
        if (index < 0 || index >= _items.Count)
            return default;
        return _items[index];
    }
}

// Q3
public class Pair<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }
}

// Q4-Q5
public static class GenericMethods
{
    public static void Swap<T>(ref T first, ref T second)
    {
        (first, second) = (second, first);
    }

    public static T FindMax<T>(T first, T second, T third) where T : IComparable<T>
    {
        T max = first;
        if (second.CompareTo(max) > 0) max = second;
        if (third.CompareTo(max) > 0) max = third;
        return max;
    }
}

// Q6
public interface IRepository<T>
{
    void Add(T item);
    IReadOnlyList<T> GetAll();
}

public class InMemoryRepository<T> : IRepository<T>
{
    private readonly List<T> _items = new();
    public void Add(T item) => _items.Add(item);
    public IReadOnlyList<T> GetAll() => _items.AsReadOnly();
}

// Q7-Q12
public interface ISavable
{
    void Save();
}

public abstract class Document
{
    public abstract string Title { get; }
}

public class Report : Document, ISavable
{
    public override string Title => "Monthly Report";
    public void Save() { }
}

public class Book : Document
{
    public override string Title => "C# Book";
}

public static class ConstraintExamples
{
    // struct: T must be a value type.
    public static string DescribeValueType<T>(T value) where T : struct
        => $"{value} is a value type";

    // class: T must be a reference type.
    public static string DescribeReferenceType<T>(T value) where T : class
        => $"{value} is a reference type";

    // new(): T must have a public parameterless constructor.
    public static T CreateInstance<T>() where T : new()
        => new T();

    // Interface constraint: T must implement ISavable.
    public static string Save<T>(T item) where T : ISavable
    {
        item.Save();
        return "Item saved";
    }

    // Base class constraint: T must inherit from Document.
    public static string GetTitle<T>(T item) where T : Document
        => item.Title;

    // Multiple constraints: base class + interface + public parameterless constructor.
    public static string BuildAndSave<T>() where T : Document, ISavable, new()
    {
        T item = new T();
        item.Save();
        return $"Created and saved: {item.Title}";
    }
}

// Q14
public class SafeList<T>
{
    private readonly List<T> _items = new();
    public void Add(T item) => _items.Add(item);

    public T? Get(int index)
    {
        if (index < 0 || index >= _items.Count)
            return default;
        return _items[index];
    }
}

// Q15-Q16
public class Animal
{
    public virtual string Name => "Animal";
}

public class Dog : Animal
{
    public override string Name => "Dog";
}

public interface IProducer<out T>
{
    T Produce();
}

public class DogProducer : IProducer<Dog>
{
    public Dog Produce() => new();
}

public interface IConsumer<in T>
{
    void Consume(T item);
}

public class AnimalConsumer : IConsumer<Animal>
{
    public void Consume(Animal item) => Console.WriteLine($"Consumed: {item.Name}");
}

// Q18
public class GenericCounter<T>
{
    // Each closed generic type has its own static field.
    public static int Count { get; private set; }
    public GenericCounter() => Count++;
    public void Increment() => Count++;
}

// Q19
public class SpecialContainer<T> : Container<T>
{
    // Inherits Add and Get from Container<T>.
}

// Q20
public class Cache<TKey, TValue> where TKey : notnull
{
    private readonly Dictionary<TKey, CacheEntry> _items = new();

    private sealed class CacheEntry
    {
        public TValue Value { get; }
        public DateTime ExpiresAt { get; }

        public CacheEntry(TValue value, DateTime expiresAt)
        {
            Value = value;
            ExpiresAt = expiresAt;
        }
    }

    public void Add(TKey key, TValue value, TimeSpan lifetime)
    {
        if (lifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(lifetime), "Lifetime must be positive.");

        _items[key] = new CacheEntry(value, DateTime.UtcNow.Add(lifetime));
    }

    public TValue? Get(TKey key)
    {
        if (!_items.TryGetValue(key, out var entry))
            return default;

        if (DateTime.UtcNow >= entry.ExpiresAt)
        {
            _items.Remove(key);
            return default;
        }

        return entry.Value;
    }

    public bool Remove(TKey key) => _items.Remove(key);

    public bool Contains(TKey key)
    {
        if (!_items.TryGetValue(key, out var entry))
            return false;

        if (DateTime.UtcNow >= entry.ExpiresAt)
        {
            _items.Remove(key);
            return false;
        }

        return true;
    }
}
