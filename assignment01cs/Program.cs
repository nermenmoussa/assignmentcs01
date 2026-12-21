using System;
using System.Collections.Generic;
using System.Threading;

// =====================================================================
// Advanced C# - Generics: solutions to Q1 - Q20
// Run: dotnet new console, then replace Program.cs with this file, then dotnet run
// =====================================================================

// ---------------------------------------------------------------------
// Q1: What is a generic class? Why use generics?
// A generic class is a class with one or more type parameters (e.g. List<T>).
// The actual type is supplied when the class is used, so one definition
// works for many types.
// Why use generics:
//   1. Type safety      - errors are caught at compile time, not runtime.
//   2. No boxing/casts  - no object casting, better performance for value types.
//   3. Code reuse       - write the logic once for any type.
// ---------------------------------------------------------------------

// Q2: Generic class Container<T> with Add and Get methods
class Container<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T Get(int index) => _items[index];
}

// ---------------------------------------------------------------------
// Q3: Multiple type parameters = a generic type with more than one
// placeholder, e.g. Dictionary<TKey, TValue>.
// ---------------------------------------------------------------------
class Pair<TKey, TValue>
{
    public TKey Key { get; }
    public TValue Value { get; }

    public Pair(TKey key, TValue value)
    {
        Key = key;
        Value = value;
    }

    public override string ToString() => $"{Key} => {Value}";
}

// ---------------------------------------------------------------------
// Q4: A generic method has its own type parameter, declared after the
// method name. It can live in a non-generic class.
// Q5: FindMax<T> needs a constraint so we can compare values.
// ---------------------------------------------------------------------
static class GenericMethods
{
    // Q4
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    // Q5
    public static T FindMax<T>(IEnumerable<T> items) where T : IComparable<T>
    {
        using var e = items.GetEnumerator();
        if (!e.MoveNext())
            throw new InvalidOperationException("Sequence is empty.");

        T max = e.Current;
        while (e.MoveNext())
        {
            if (e.Current.CompareTo(max) > 0)
                max = e.Current;
        }
        return max;
    }
}

// ---------------------------------------------------------------------
// Q6: A generic interface defines a contract that works for any type T.
// ---------------------------------------------------------------------
interface IRepository<T>
{
    void Add(T item);
    T GetById(int id);
    IEnumerable<T> GetAll();
    bool Remove(T item);
}

class InMemoryRepository<T> : IRepository<T>
{
    private readonly List<T> _items = new();

    public void Add(T item) => _items.Add(item);

    public T GetById(int id) =>
        id >= 0 && id < _items.Count ? _items[id] : default;

    public IEnumerable<T> GetAll() => _items;

    public bool Remove(T item) => _items.Remove(item);
}

// ---------------------------------------------------------------------
// Helper types used by the constraint examples (Q7 - Q12)
// ---------------------------------------------------------------------
interface IPrintable
{
    void Print();
}

class Animal
{
    public string Name { get; set; } = "Animal";
    public virtual string Speak() => "...";
}

class Dog : Animal, IPrintable
{
    public Dog() { Name = "Dog"; }
    public override string Speak() => "Woof";
    public void Print() => Console.WriteLine($"{Name} says {Speak()}");
}

class Cat : Animal
{
    public Cat() { Name = "Cat"; }
    public override string Speak() => "Meow";
}

// Q7: 'struct' constraint -> T must be a non-nullable value type (int, double, DateTime...)
class ValueHolder<T> where T : struct
{
    public T Value { get; set; }

    // Possible only because T is a struct: T? means Nullable<T>
    public T? AsNullable() => Value;
}

// Q8: 'class' constraint -> T must be a reference type
class Logger<T> where T : class
{
    public void Log(T obj) =>
        Console.WriteLine(obj == null ? "null object" : obj.ToString());
}

// Q9: 'new()' constraint -> T must have a public parameterless constructor
static class Factory
{
    public static T Create<T>() where T : new() => new T();
}

// Q10: interface constraint -> T must implement the interface
static class PrintHelper
{
    public static void PrintAll<T>(IEnumerable<T> items) where T : IPrintable
    {
        foreach (var item in items)
            item.Print();
    }
}

// Q11: base class constraint -> T must be (or derive from) the base class
class Shelter<T> where T : Animal
{
    private readonly List<T> _animals = new();

    public void Admit(T animal) => _animals.Add(animal);

    public void MakeNoise()
    {
        foreach (var a in _animals)
            Console.WriteLine($"{a.Name}: {a.Speak()}");   // allowed because T : Animal
    }
}

// Q12: multiple constraints. Order: class/struct first, then base class,
// then interfaces, and new() must be last.
static class MultiConstraint
{
    public static T CreateAndPrint<T>() where T : Animal, IPrintable, new()
    {
        var obj = new T();
        obj.Print();
        return obj;
    }
}

// ---------------------------------------------------------------------
// Q13: 'default' gives the default value of T:
//   0 for numbers, false for bool, null for reference types and Nullable<T>,
//   and a struct with all fields zeroed for custom structs.
// ---------------------------------------------------------------------
static class DefaultDemo
{
    public static T GetDefault<T>() => default;   // same as default(T)
}

// Q14: SafeList<T> returns default instead of throwing on an invalid index
class SafeList<T>
{
    private readonly List<T> _list = new();

    public int Count => _list.Count;

    public void Add(T item) => _list.Add(item);

    public T this[int index] =>
        index >= 0 && index < _list.Count ? _list[index] : default;
}

// ---------------------------------------------------------------------
// Q15: Covariance ('out') lets you use a MORE derived type than specified.
// T can appear only as an OUTPUT (return type). So IProducer<Dog> can be
// assigned to IProducer<Animal>. Example in the BCL: IEnumerable<out T>.
// ---------------------------------------------------------------------
interface IProducer<out T>
{
    T Produce();
}

class DogFactory : IProducer<Dog>
{
    public Dog Produce() => new Dog();
}

// ---------------------------------------------------------------------
// Q16: Contravariance ('in') lets you use a LESS derived type than specified.
// T can appear only as an INPUT (parameter). So IConsumer<Animal> can be
// assigned to IConsumer<Dog>. Example in the BCL: IComparer<in T>, Action<in T>.
// ---------------------------------------------------------------------
interface IConsumer<in T>
{
    void Consume(T item);
}

class AnimalFeeder : IConsumer<Animal>
{
    public void Consume(Animal a) => Console.WriteLine($"Feeding {a.Name}");
}

// ---------------------------------------------------------------------
// Q17: Covariance vs Contravariance
//   Covariance     (out): the type is only RETURNED  -> assign Derived to Base direction.
//                         IProducer<Dog> -> IProducer<Animal>
//   Contravariance (in) : the type is only ACCEPTED  -> assign Base to Derived direction.
//                         IConsumer<Animal> -> IConsumer<Dog>
// Both work only on interfaces and delegates, and only with reference types.
// ---------------------------------------------------------------------

// ---------------------------------------------------------------------
// Q18: Static members in generic types: every CLOSED type (Counter<int>,
// Counter<string> ...) gets its own separate copy of the static members.
// ---------------------------------------------------------------------
class Counter<T>
{
    public static int Count;

    public Counter() { Count++; }
}

// ---------------------------------------------------------------------
// Q19: Inheriting from a generic class - three ways:
//   1. Closed type:   class IntBox : Box<int>
//   2. Open type:     class LabeledBox<T> : Box<T>
//   3. Extra params:  class Special<T, U> : Box<T>
// ---------------------------------------------------------------------
class Box<T>
{
    public T Content { get; set; }

    public virtual void Show() => Console.WriteLine($"Box contains: {Content}");
}

class IntBox : Box<int>
{
    public void Increment() => Content++;
}

class LabeledBox<T> : Box<T>
{
    public string Label { get; set; } = "";

    public override void Show() => Console.WriteLine($"[{Label}] {Content}");
}

// ---------------------------------------------------------------------
// Q20: Generic Cache<TKey, TValue> with Add, Get, Remove, Contains
// and expiration support.
// ---------------------------------------------------------------------
class Cache<TKey, TValue> where TKey : notnull
{
    private class CacheEntry
    {
        public TValue Value { get; set; }
        public DateTime ExpiresAt { get; set; }
        public bool IsExpired => DateTime.UtcNow >= ExpiresAt;
    }

    private readonly Dictionary<TKey, CacheEntry> _store = new();
    private readonly TimeSpan _defaultTtl;

    public Cache(TimeSpan defaultTtl)
    {
        _defaultTtl = defaultTtl;
    }


    public void Add(TKey key, TValue value, TimeSpan? ttl = null)
    {
        _store[key] = new CacheEntry
        {
            Value = value,
            ExpiresAt = DateTime.UtcNow + (ttl ?? _defaultTtl)
        };
    }

    // Returns true and the value if the key exists and has not expired.
    // Expired entries are removed lazily here.
    public bool TryGet(TKey key, out TValue value)
    {
        if (_store.TryGetValue(key, out var entry))
        {
            if (!entry.IsExpired)
            {
                value = entry.Value;
                return true;
            }
            _store.Remove(key);
        }

        value = default;
        return false;
    }

    public TValue Get(TKey key) => TryGet(key, out var v) ? v : default;

    public bool Remove(TKey key) => _store.Remove(key);

    public bool Contains(TKey key) => TryGet(key, out _);


    public int RemoveExpired()
    {
        var expired = new List<TKey>();
        foreach (var pair in _store)
            if (pair.Value.IsExpired)
                expired.Add(pair.Key);

        foreach (var key in expired)
            _store.Remove(key);

        return expired.Count;
    }
}
class Program
{
    static void Main()
    {
        Console.WriteLine("--- Q2: Container<T> ---");
        var container = new Container<string>();
        container.Add("Hello");
        container.Add("Generics");
        Console.WriteLine(container.Get(1));

        Console.WriteLine("\n--- Q3: Pair<TKey,TValue> ---");
        var pair = new Pair<string, int>("Age", 25);
        Console.WriteLine(pair);

        Console.WriteLine("\n--- Q4: Swap<T> ---");
        int x = 1, y = 2;
        GenericMethods.Swap(ref x, ref y);
        Console.WriteLine($"x={x}, y={y}");

        Console.WriteLine("\n--- Q5: FindMax<T> ---");
        Console.WriteLine(GenericMethods.FindMax(new[] { 3, 9, 4 }));
        Console.WriteLine(GenericMethods.FindMax(new[] { "apple", "pear", "banana" }));

        Console.WriteLine("\n--- Q6: IRepository<T> ---");
        IRepository<string> repo = new InMemoryRepository<string>();
        repo.Add("A");
        repo.Add("B");
        Console.WriteLine(repo.GetById(1));

        Console.WriteLine("\n--- Q7-Q12: Constraints ---");
        var holder = new ValueHolder<int> { Value = 5 };
        Console.WriteLine(holder.AsNullable());
        new Logger<string>().Log("class constraint");
        var newList = Factory.Create<List<int>>();
        Console.WriteLine($"Created list with {newList.Count} items");
        PrintHelper.PrintAll(new List<Dog> { new Dog() });
        var shelter = new Shelter<Animal>();
        shelter.Admit(new Dog());
        shelter.Admit(new Cat());
        shelter.MakeNoise();
        MultiConstraint.CreateAndPrint<Dog>();

        Console.WriteLine("\n--- Q13: default ---");
        Console.WriteLine($"int: {DefaultDemo.GetDefault<int>()}");
        Console.WriteLine($"bool: {DefaultDemo.GetDefault<bool>()}");
        Console.WriteLine($"string is null: {DefaultDemo.GetDefault<string>() == null}");

        Console.WriteLine("\n--- Q14: SafeList<T> ---");
        var safe = new SafeList<int>();
        safe.Add(10);
        Console.WriteLine(safe[0]);
        Console.WriteLine(safe[99]);

        Console.WriteLine("\n--- Q15: Covariance ---");
        IProducer<Animal> producer = new DogFactory();
        Console.WriteLine(producer.Produce().Speak());

        Console.WriteLine("\n--- Q16: Contravariance ---");
        IConsumer<Dog> consumer = new AnimalFeeder();
        consumer.Consume(new Dog());

        Console.WriteLine("\n--- Q18: Static members ---");
        new Counter<int>();
        new Counter<int>();
        new Counter<string>();
        Console.WriteLine($"Counter<int>.Count = {Counter<int>.Count}");        // 2
        Console.WriteLine($"Counter<string>.Count = {Counter<string>.Count}");  // 1

        Console.WriteLine("\n--- Q19: Inheritance ---");
        var intBox = new IntBox { Content = 41 };
        intBox.Increment();
        intBox.Show();
        new LabeledBox<string> { Label = "Name", Content = "Nermen" }.Show();

        Console.WriteLine("\n--- Q20: Cache<TKey,TValue> ---");
        var cache = new Cache<string, string>(TimeSpan.FromSeconds(1));
        cache.Add("user:1", "Nermen");
        cache.Add("user:2", "Ali", TimeSpan.FromSeconds(5));
        Console.WriteLine($"Contains user:1 -> {cache.Contains("user:1")}");
        Console.WriteLine($"Get user:1      -> {cache.Get("user:1")}");

        Thread.Sleep(1200);
        Console.WriteLine($"After 1.2s, Contains user:1 -> {cache.Contains("user:1")}");
        Console.WriteLine($"After 1.2s, Contains user:2 -> {cache.Contains("user:2")}");

        cache.Remove("user:2");
        Console.WriteLine($"After Remove, Contains user:2 -> {cache.Contains("user:2")}");
    }
}
