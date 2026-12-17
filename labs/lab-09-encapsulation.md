# Lab 09: Encapsulation (Keep Your Hands Off the Internals)

**Objective:** Give Pickles a private energy level that only her own methods can change.
**Time:** about 10 minutes
**You'll touch:** `Dog.cs`, `Program.cs`
**Blog post section:** Step 9

## Before you start

Finish [Lab 08](lab-08-constructors.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Replace `Dog.cs` with the version below. Look for the `NEW` energy lines in the fields, `Walk()`, `Feed()` and the brand new `Eat()`:

```csharp
// Lab 09: energy lives behind a locked door.
public class Dog
{
    private string name = "";         // NEW: the real storage, locked away

    public string Name                // NEW: the property everyone else uses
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

    public int Age;
    public bool IsHungry;

    public Dog(string name, int age)  // NEW: the constructor. No papers, no dog.
    {
        Name = name;                  // goes through the property bouncer
        Age = age;
        IsHungry = true;              // a sensible default. she is always hungry.
    }

    private int treatStash = 12;
    private int energy = 4;           // NEW: private. Only Dog's own methods touch this.

    public string EnergyBar => new string('#', energy).PadRight(10, '.');   // NEW: a read-only window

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
        energy = Math.Max(0, energy - 2);      // NEW: walks burn energy
    }

    public int GetDogYears()
    {
        return Age * 7;
    }

    public void Feed()
    {
        IsHungry = false;
        energy = Math.Min(10, energy + 3);     // NEW: dinner restores energy
    }

    public void Eat()                          // NEW: the front door for a snack
    {
        energy = Math.Min(10, energy + 1);
    }
}
```

2. Replace `Program.cs` with the code below:

```csharp
// Lab 09: Encapsulation.
var pickles = new Dog("Pickles", 3);

Console.WriteLine($"Energy at the start:  [{pickles.EnergyBar}]");
pickles.Walk(30);
Console.WriteLine($"After the walk:       [{pickles.EnergyBar}]");
pickles.Eat();
Console.WriteLine($"After a snack:        [{pickles.EnergyBar}]");
pickles.Feed();
Console.WriteLine($"After dinner:         [{pickles.EnergyBar}]");
```

3. Run the program:

```bash
dotnet run
```

## What you should see

```text
Energy at the start:  [####......]
Pickles walked for 30 minutes.
After the walk:       [##........]
After a snack:        [###.......]
After dinner:         [######....]
```

## What just happened

`energy` is private, so the only way the number changes is through the doors `Dog` chooses to open: `Walk()` drains energy, `Eat()` adds a little, and `Feed()` adds a lot. `EnergyBar` is a read-only window, so anyone can look but nobody can reach in. The payoff is bigger than tidiness: because every change goes through those methods, the class can add a rule later (a snack limit, say, which Pickles would oppose) without breaking any code that calls `Eat()`.

## Cloud translation

Azure hides the control plane. You can't SSH into the control plane of AKS and start "improving" things. You go through the API, which is the front door. This is a feature, and also the reason you still have a job.

## Break Pickles on Purpose

1. Add this line right after `pickles.Feed();` in `Program.cs`:

   ```csharp
   pickles.energy = -100;
   ```

2. Run `dotnet run`:

   ```text
   error CS0122: 'Dog.energy' is inaccessible due to its protection level
   ```

3. Delete the line and run again. Pickles' energy is safe.

## Check yourself

<details>
<summary>Why can't the energy ever go below zero or above ten?</summary>

Every door into `energy` uses `Math.Max(0, ...)` or `Math.Min(10, ...)` to keep the value in range, and there's no other way in. Encapsulation is what makes that promise enforceable.
</details>

**Stuck?** Compare with [`solutions/lab-09`](solutions/lab-09/).
**Next:** [Lab 10: Inheritance](lab-10-inheritance.md)
