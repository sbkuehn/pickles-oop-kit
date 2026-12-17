# Lab 03: Return Types, Including the Loud Silence of void

**Objective:** Write one method that hands back a value and one method that hands back nothing at all.
**Time:** about 10 minutes
**You'll touch:** `Dog.cs`, `Program.cs`
**Blog post section:** Step 3

## Before you start

Finish [Lab 02](lab-02-access-modifiers.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Replace `Dog.cs` with the version below. The lines marked `NEW` are the only changes:

```csharp
// Lab 03: methods that return something, and methods that don't.
public class Dog
{
    public string Name = "Pickles";
    private int treatStash = 12;

    public int CountTreats()
    {
        return treatStash;
    }

    public int GetAge()               // NEW: promises to hand back an int
    {
        return 3;
    }

    public void Bark()                // NEW: void. Does the thing, hands nothing back.
    {
        Console.WriteLine("Woof!");
    }
}
```

2. Replace `Program.cs` with the code below:

```csharp
// Lab 03: Return types and void.
var dog = new Dog();

int age = dog.GetAge();              // catch the int GetAge() hands back
Console.WriteLine($"{dog.Name} is {age} years old.");

dog.Bark();                          // nothing to catch. Bark() just barks.
```

3. Run the program:

```bash
dotnet run
```

## What you should see

```text
Pickles is 3 years old.
Woof!
```

## What just happened

Every method makes a promise in front of its name. `int GetAge()` promises to hand back an `int`, so `Program.cs` catches the answer in a variable and uses the value in a sentence. [`void`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/void) `Bark()` promises nothing. The method prints "Woof!" and ends, and there's no answer to catch.

## Cloud translation

`Get-AzVM` is a return value: you get data back and can do something with the result. `az vm restart` is `void`: the command does the thing, quietly, and leaves you to go check whether the restart worked.

## Break Pickles on Purpose

1. In `Program.cs`, replace the `dog.Bark();` line with an attempt to catch an answer from a method that never gives one:

   ```csharp
   int oops = dog.Bark();
   ```

2. Run `dotnet run`:

   ```text
   error CS0029: Cannot implicitly convert type 'void' to 'int'
   ```

3. Put `dog.Bark();` back and run again.

## Check yourself

<details>
<summary>You want a method that tells you how many treats Pickles ate today. Should the method be <code>void</code>?</summary>

No. You want a number back, so the method should return an `int`, like `int TreatsEatenToday()`.
</details>

**Stuck?** Compare with [`solutions/lab-03`](solutions/lab-03/).
**Next:** [Lab 04: Classes](lab-04-classes.md)
