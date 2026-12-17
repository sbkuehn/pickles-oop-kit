# Lab 11: Polymorphism (Same Command, Different Chaos)

**Objective:** Make a dog and a cat answer the exact same `Speak()` call in their own ways.
**Time:** about 15 minutes
**You'll touch:** `Animal.cs`, `Dog.cs`, `Cat.cs` (new), `Program.cs`
**Blog post section:** Step 11

## Before you start

Finish [Lab 10](lab-10-inheritance.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Replace `Animal.cs` with the version below. The `NEW` part is a `virtual Speak()` method at the bottom:

```csharp
// Lab 11: Animal gets a Speak() its kids can override.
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

    public void Breathe()
    {
        Console.WriteLine($"{Name} breathes in... and out.");
    }

    public virtual void Speak()       // NEW: virtual = "kids, feel free to change me"
    {
        Console.WriteLine("Generic sound");
    }
}
```

2. Replace `Dog.cs` with the version below. The `NEW` part is an `override` of `Speak()` at the bottom:

```csharp
// Lab 11: Dog answers Speak() her own way.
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

    public override void Speak()      // NEW: same call as every Animal, her own answer
    {
        Console.WriteLine(DogArt.Render(this, "Woof"));
    }
}
```

3. Create a new file named `Cat.cs` with the code below:

```csharp
// Lab 11: a sibling class. Same Speak() call, very different energy.
public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override void Speak()
    {
        Console.WriteLine(Bubble.Wrap("Meow. (This is judgment.)"));
        Console.WriteLine(@"     \");
        Console.WriteLine(@"      \   /\_/\");
        Console.WriteLine(@"          ( -.- )");
        Console.WriteLine(@"           > ^ <   " + Name);
    }
}
```

4. Replace `Program.cs` with the code below:

```csharp
// Lab 11: Polymorphism.
Animal[] crew = { new Dog("Pickles", 3), new Cat("Mochi") };

foreach (Animal animal in crew)
{
    animal.Speak();                  // one line of code...
    Console.WriteLine();
}
                                     // ...two very different answers
```

5. Run the program:

```bash
dotnet run
```

## What you should see

```text
  ______
 < Woof >
  ------
      \
       \
           __         __
          /  \_______/  \
          \__/       \__/
            |  o    o  |
            |   (__)   |
             \   ()   /
              \______/
             __|[P] |__
            /          \
           |  |      |  |
           |__|______|__|
             (__)  (__)
        Pickles | age 3 | hungry: True

  ___________________________
 < Meow. (This is judgment.) >
  ---------------------------
     \
      \   /\_/\
          ( -.- )
           > ^ <   Mochi
```

## What just happened

`virtual` on `Animal.Speak()` means "kids, feel free to change me," and `override` in `Dog` and `Cat` is each kid taking that offer. The loop treats both pets as plain `Animal`s and never asks whether a given animal is a dog or a cat. The loop just says "speak," and each object answers in its own voice. That's [polymorphism](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/object-oriented/polymorphism): one call, many answers, chosen by the object at run time.

## Cloud translation

Different resource types responding to the same API call in their own particular way. "Apply this tag" is one instruction, and yet every resource type handles the request with its own quirks and exceptions.

## Break Pickles on Purpose

1. In `Cat.cs`, rename the overridden method:

   ```csharp
   public override void Purr()
   ```

2. Run `dotnet run`:

   ```text
   error CS0115: 'Cat.Purr()': no suitable method found to override
   ```

   `override` only works on something the parent marked `virtual`. `Animal` has no `Purr()`, so there's nothing to override.

3. Rename the method back to `Speak` and run again.

## Check yourself

<details>
<summary>You add a <code>Parrot</code> class with its own <code>Speak()</code> override and put a parrot in the array. Does the loop need to change?</summary>

Not one character. The loop only knows about `Animal`, and the parrot answers `Speak()` its own way. That's why polymorphism scales so nicely.
</details>

**Stuck?** Compare with [`solutions/lab-11`](solutions/lab-11/).
**Next:** [Lab 12: Interfaces](lab-12-interfaces.md)
