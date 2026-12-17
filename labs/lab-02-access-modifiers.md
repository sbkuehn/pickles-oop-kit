# Lab 02: Access Modifiers (Badges, But for Code)

**Objective:** Create your first class and use `public` and `private` to decide who gets to touch what.
**Time:** about 10 minutes
**You'll touch:** `Dog.cs` (new), `Program.cs`
**Blog post section:** Step 2

## Before you start

Finish [Lab 01](lab-01-types.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Create a new file named `Dog.cs` in the same folder as `Program.cs`, and add the code below:

```csharp
// Lab 02: a tiny Dog class with two kinds of badges.
public class Dog
{
    public string Name = "Pickles";   // public: the name tag. Anyone can read it.
    private int treatStash = 12;      // private: the locked desk drawer.

    public int CountTreats()          // a public door into the private drawer
    {
        return treatStash;
    }
}
```

2. Replace everything in `Program.cs` with the code below:

```csharp
// Lab 02: Access modifiers.
var dog = new Dog();

Console.WriteLine($"Name tag says: {dog.Name}");
Console.WriteLine($"Treats in the stash: {dog.CountTreats()}");
```

3. Run the program:

```bash
dotnet run
```

Don't worry about how `CountTreats()` works yet. Lab 03 is all about methods like that one.

## What you should see

```text
Name tag says: Pickles
Treats in the stash: 12
```

## What just happened

`new Dog()` built a dog from the `Dog` class (Lab 04 and Lab 05 dig into what that really means). `Name` is `public`, so `Program.cs` can read the name tag directly. `treatStash` is `private`, so only code inside the `Dog` class can see the drawer. `Program.cs` still learns the count, but only by asking politely through the public `CountTreats()` method. If you skip the modifier entirely, C# assumes `private`. Secure by default, which I wish more of the cloud did. Microsoft's [access modifiers](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/access-modifiers) page covers the full badge lineup, including `protected` and `internal`.

## Cloud translation

This is RBAC for code. `public` is the all access pass, and `private` is a role assignment scoped so tightly that only the resource itself gets in. Handing everything `public` because public feels easier is the code version of giving everyone Contributor.

## Break Pickles on Purpose

1. Add this line to the bottom of `Program.cs`, so `Program.cs` tries to raid the drawer directly:

   ```csharp
   dog.treatStash = 0;
   ```

2. Run `dotnet run`:

   ```text
   error CS0122: 'Dog.treatStash' is inaccessible due to its protection level
   ```

3. Delete the line and run again.

## Check yourself

<details>
<summary>Why can <code>CountTreats()</code> read <code>treatStash</code> when <code>Program.cs</code> can't?</summary>

`CountTreats()` lives inside the `Dog` class, and `private` means "only code inside this class." The method is the public front door to a private room.
</details>

**Stuck?** Compare with [`solutions/lab-02`](solutions/lab-02/).
**Next:** [Lab 03: Return Types and void](lab-03-return-types.md)
