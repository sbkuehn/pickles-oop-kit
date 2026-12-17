# Lab 10: Inheritance (Standing on the Shoulders of a Bigger Class)

**Objective:** Move what every animal shares into an `Animal` parent class, and let `Dog` inherit the goods.
**Time:** about 15 minutes
**You'll touch:** `Animal.cs` (new), `Dog.cs`, `Program.cs`
**Blog post section:** Step 10

## Before you start

Finish [Lab 09](lab-09-encapsulation.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Create a new file named `Animal.cs` with the version below. The `Name` property moves here from `Dog.cs`, and `Breathe()` is brand new:

```csharp
// Lab 10: the parent class. Anything every animal needs lives here.
public class Animal
{
    private string name = "";

    protected Animal(string name)     // protected: only Animal and its kids can call this
    {
        Name = name;
    }

    public string Name                // MOVED here from Dog.cs
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 30)
            {
                throw new ArgumentException("Every good dog needs a real name (1 to 30 characters).");
            }
            name = value.Trim();
        }
    }

    public void Breathe()             // written once, inherited by every kid class
    {
        Console.WriteLine($"{Name} breathes in... and out.");
    }
}
```

2. Replace `Dog.cs` with the version below. Notice what's gone: no `name` field and no `Name` property, because `Dog` gets both from `Animal` now:

```csharp
// Lab 10: Dog inherits from Animal. Name and Breathe() now come from the parent.
public class Dog : Animal             // CHANGED: ": Animal" means "I'm an Animal, plus extras"
{
    public Dog(string name, int age) : base(name)   // CHANGED: hand the name up to Animal
    {
        Age = age;
        IsHungry = true;
    }

    public int Age;
    public bool IsHungry;

    private int treatStash = 12;
    private int energy = 4;

    public string EnergyBar => new string('#', energy).PadRight(10, '.');

    public int CountTreats()
    {
        return treatStash;
    }

    public int GetAge()
    {
        return Age;
    }

    public void Bark()
    {
        Console.WriteLine("Woof!");
    }

    public void Walk(int minutes)
    {
        Console.WriteLine($"{Name} walked for {minutes} minutes.");
        IsHungry = true;
        energy = Math.Max(0, energy - 2);
    }

    public int GetDogYears()
    {
        return Age * 7;
    }

    public void Feed()
    {
        IsHungry = false;
        energy = Math.Min(10, energy + 3);
    }

    public void Eat()
    {
        energy = Math.Min(10, energy + 1);
    }
}
```

3. Replace `Program.cs` with the code below:

```csharp
// Lab 10: Inheritance.
var pickles = new Dog("Pickles", 3);

pickles.Breathe();                   // Dog never wrote Breathe(). Animal did.
pickles.Bark();                      // Dog's own extra
Console.WriteLine($"Her name came from Animal too: {pickles.Name}");
```

4. Run the program:

```bash
dotnet run
```

## What you should see

```text
Pickles breathes in... and out.
Woof!
Her name came from Animal too: Pickles
```

## What just happened

`class Dog : Animal` means "a Dog is an Animal, plus extras." [Inheritance](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/inheritance) handed `Dog` the `Name` property and the `Breathe()` method for free, so `Dog` never wrote either one. The `: base(name)` part of the `Dog` constructor passes the name up to the `Animal` constructor, which runs the bouncer. One rule worth knowing early: in C#, a class can only inherit from one parent class. Lab 12 shows the workaround.

## Cloud translation

A custom VM image built on top of a base image. You didn't reinvent the OS. You just layered your stuff on top and went to lunch.

## Break Pickles on Purpose

1. Add this line after the `pickles` line in `Program.cs`, and try to build a generic Animal directly:

   ```csharp
   var generic = new Animal("Blob");
   ```

2. Run `dotnet run`:

   ```text
   error CS0122: 'Animal.Animal(string)' is inaccessible due to its protection level
   ```

   The `Animal` constructor is `protected`, a badge from Lab 02 we hadn't used yet. Only `Animal` and its kids (like `Dog`) can call that constructor, so nobody can build a mysterious generic Blob.

3. Delete the line and run again.

## Check yourself

<details>
<summary>You add a <code>Sleep()</code> method to <code>Animal</code>. Can Pickles sleep without any change to <code>Dog.cs</code>?</summary>

Yes. Anything public on `Animal` shows up on every `Dog` automatically. That's the whole point of inheritance.
</details>

**Stuck?** Compare with [`solutions/lab-10`](solutions/lab-10/).
**Next:** [Lab 11: Polymorphism](lab-11-polymorphism.md)
