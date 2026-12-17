# Lab 04: Classes (Blueprints, Not Buildings)

**Objective:** Turn `Dog` into a real blueprint with its own data, and see that a blueprint alone does nothing.
**Time:** about 10 minutes
**You'll touch:** `Dog.cs`, `Program.cs`
**Blog post section:** Step 4

## Before you start

Finish [Lab 03](lab-03-return-types.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Replace `Dog.cs` with the version below. Notice the hard-coded "Pickles" is gone, and the class now describes `Name`, `Age` and `IsHungry` for any dog:

```csharp
// Lab 04: the full blueprint. Data up top, behavior underneath.
public class Dog
{
    public string Name = "";          // CHANGED: no more hard-coded "Pickles"
    public int Age;                   // NEW
    public bool IsHungry;             // NEW

    private int treatStash = 12;

    public int CountTreats()
    {
        return treatStash;
    }

    public int GetAge()
    {
        return Age;                   // CHANGED: uses the dog's own Age now
    }

    public void Bark()
    {
        Console.WriteLine("Woof!");
    }
}
```

2. Replace `Program.cs` with the code below:

```csharp
// Lab 04: Classes. A blueprint on its own does nothing.
Console.WriteLine("The Dog class exists.");
Console.WriteLine("No dogs exist yet, so nobody is barking.");
```

3. Run the program:

```bash
dotnet run
```

## What you should see

```text
The Dog class exists.
No dogs exist yet, so nobody is barking.
```

## What just happened

That output is the whole point of this lab. The `Dog` class describes what a dog looks like (data up top) and what a dog can do (methods underneath), but no actual dog exists yet. Nobody called `new Dog()`, so nothing barks. A class is potential energy, just waiting around for a deployment. Microsoft's [introduction to classes](https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes) is a short, friendly read if you want the official version.

## Cloud translation

A class is a Terraform module or a landing zone definition. The module describes the shape of the thing, but a module never deploys the thing on its own. Big difference, and one that has ruined more than one demo.

## Break Pickles on Purpose

1. In `Dog.cs`, change the `Age` line so the blueprint itself asks for the wrong type:

   ```csharp
   public int Age = "three";
   ```

2. Run `dotnet run`:

   ```text
   error CS0029: Cannot implicitly convert type 'string' to 'int'
   ```

   Same error as Lab 01. Types follow the same rules inside a class as anywhere else.

3. Change the line back to `public int Age;` and run again.

## Check yourself

<details>
<summary>If a class never runs on its own, why write one at all?</summary>

So you can build as many objects as you need from one definition, all with the same shape and the same behavior. Lab 05 builds three dogs from this one blueprint.
</details>

**Stuck?** Compare with [`solutions/lab-04`](solutions/lab-04/).
**Next:** [Lab 05: Objects](lab-05-objects.md)
