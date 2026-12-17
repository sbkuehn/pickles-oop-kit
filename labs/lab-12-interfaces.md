# Lab 12: Interfaces (The Contract Nobody Reads Until There's a Problem)

**Objective:** Have Pickles sign two contracts and deliver on both.
**Time:** about 10 minutes
**You'll touch:** `Interfaces.cs` (new), `Dog.cs`, `Program.cs`
**Blog post section:** Step 12

## Before you start

Finish [Lab 11](lab-11-polymorphism.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Create a new file named `Interfaces.cs` with the code below:

```csharp
// Lab 12: contracts. They say WHAT, never HOW.
public interface IPet
{
    void Play();                      // claim IPet and you owe a Play() method
}

public interface IGuardDog
{
    void AlertOnMailCarrier();        // a second contract a class can sign too
}
```

2. Replace `Dog.cs` with the version below. The class line now lists two contracts, and the two `NEW` methods at the bottom deliver on them:

```csharp
// Lab 12: one parent class, two signed contracts.
public class Dog : Animal, IPet, IGuardDog   // CHANGED: one parent, two contracts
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

    public override void Speak()
    {
        Console.WriteLine(DogArt.Render(this, "Woof"));
    }

    public void Play()                // NEW: IPet contract, delivered
    {
        Console.WriteLine($"{Name} plays fetch. The ball comes back slightly damp.");
    }

    public void AlertOnMailCarrier()  // NEW: IGuardDog contract, delivered with her whole chest
    {
        Console.WriteLine(DogArt.Render(this, "BARK BARK BARK BARK"));
    }
}
```

3. Replace `Program.cs` with the code below:

```csharp
// Lab 12: Interfaces.
var pickles = new Dog("Pickles", 3);

IPet pet = pickles;                  // Pickles, seen through the IPet contract
pet.Play();

IGuardDog guard = pickles;           // the same Pickles, seen through IGuardDog
guard.AlertOnMailCarrier();
```

4. Run the program:

```bash
dotnet run
```

## What you should see

```text
Pickles plays fetch. The ball comes back slightly damp.
  _____________________
 < BARK BARK BARK BARK >
  ---------------------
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
```

## What just happened

An [interface](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/interfaces) lists what a class must do and leaves the how up to the class. `Dog : Animal, IPet, IGuardDog` reads as "one parent class, two signed contracts," which is how C# gets around the one-parent rule from Lab 10. `Program.cs` then looked at the same Pickles through each contract: as an `IPet`, she can only `Play()`, and as an `IGuardDog`, she can only alert on the mail carrier. (She honors `IGuardDog` with her whole chest. The mail carrier has never once been unannounced.)

## Cloud translation

A required schema. If you claim the schema, you deliver the required fields, or the whole thing falls over during validation. APIs live and die by the same idea.

## Break Pickles on Purpose

1. In `Dog.cs`, delete the whole `Play()` method (all four lines).

2. Run `dotnet run`:

   ```text
   error CS0535: 'Dog' does not implement interface member 'IPet.Play()'
   ```

   No exceptions, no "we'll get to that next sprint." Claim `IPet` and you owe a `Play()`.

3. Put `Play()` back and run again.

## Check yourself

<details>
<summary>Could <code>Cat</code> sign the <code>IPet</code> contract too?</summary>

Absolutely. Change the class line to `public class Cat : Animal, IPet` and add a `Play()` method. The compiler will hold the cat to the same contract.
</details>

**Stuck?** Compare with [`solutions/lab-12`](solutions/lab-12/).
**Next:** [Lab 13: Abstraction](lab-13-abstraction.md)
