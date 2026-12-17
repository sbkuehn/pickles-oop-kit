# Lab 07: Properties (Data With a Bouncer of Its Own)

**Objective:** Turn `Name` into a property that refuses garbage values.
**Time:** about 10 minutes
**You'll touch:** `Dog.cs`, `Program.cs`
**Blog post section:** Step 7

## Before you start

Finish [Lab 06](lab-06-methods.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Replace `Dog.cs` with the version below. The only change is at the top: the old `public string Name = "";` line became a private field plus a public property:

```csharp
// Lab 07: Name becomes a property with a bouncer.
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

    private int treatStash = 12;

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
    }

    public int GetDogYears()
    {
        return Age * 7;
    }

    public void Feed()
    {
        IsHungry = false;
    }
}
```

2. Replace `Program.cs` with the code below:

```csharp
// Lab 07: Properties.
var pickles = new Dog();
pickles.Name = "Pickles";
pickles.Age = 3;
Console.WriteLine($"Name set to: {pickles.Name}");

try
{
    pickles.Name = "   ";             // a blank name. The bouncer should refuse.
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Bouncer says: {ex.Message}");
}

Console.WriteLine($"Her name is still: {pickles.Name}");
```

3. Run the program:

```bash
dotnet run
```

## What you should see

```text
Name set to: Pickles
Bouncer says: Every good dog needs a real name (1 to 30 characters).
Her name is still: Pickles
```

## What just happened

From the outside, `pickles.Name` looks exactly like before. Inside, there's now a bouncer. Every time someone sets `Name`, the `set` block checks the value first, and a blank name gets thrown out with an `ArgumentException`. The `try`/`catch` in `Program.cs` caught that complaint and printed the message, and the real value stayed safe in the private `name` field. Microsoft's [properties](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/properties) page covers more patterns once you're ready.

One honest caveat, since I'd rather you hear the caveat from me: validation like this is good hygiene, not a SQL injection defense. Parameterized queries handle that job.

## Cloud translation

This is the Azure portal refusing to let you name a resource something that will break DNS later. Naming rules and Azure Policy are property bouncers for your whole tenant.

## Break Pickles on Purpose

1. Add this line right after the `Name set to` line in `Program.cs`, and try to sneak past the bouncer straight to the storage:

   ```csharp
   Console.WriteLine(pickles.name);
   ```

2. Run `dotnet run`:

   ```text
   error CS0122: 'Dog.name' is inaccessible due to its protection level
   ```

   Lowercase `name` is the private field. Uppercase `Name` is the public property. C# cares about capital letters, and so does the bouncer.

3. Delete the line and run again.

## Check yourself

<details>
<summary>Pickles' name is 31 characters long. What happens?</summary>

The bouncer refuses the name, because the rule allows 1 to 30 characters. Change `30` in `Dog.cs` if Pickles has a very long registered show name.
</details>

**Stuck?** Compare with [`solutions/lab-07`](solutions/lab-07/).
**Next:** [Lab 08: Constructors](lab-08-constructors.md)
