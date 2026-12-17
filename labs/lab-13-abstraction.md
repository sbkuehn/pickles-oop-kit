# Lab 13: Abstraction (You Don't Need to See the Sausage Get Made)

**Objective:** Build an abstract blueprint that refuses to exist until a kid class finishes the unfinished part.
**Time:** about 10 minutes
**You'll touch:** `Pet.cs` (new), `Program.cs`
**Blog post section:** Step 13

## Before you start

Finish [Lab 12](lab-12-interfaces.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Create a new file named `Pet.cs` with the code below:

```csharp
// Lab 13: an abstract class. A blueprint with one room left unfinished on purpose.
public abstract class Pet
{
    public abstract void Speak();     // every pet speaks. details: TBD by the kid class.

    public void Nap()                 // shared, finished behavior
    {
        Console.WriteLine("zzz...");
    }
}

public class Puppy : Pet
{
    public override void Speak()      // finishes the room
    {
        Console.WriteLine(Bubble.Wrap("Yip!"));
        Console.WriteLine(@"     \");
        Console.WriteLine(@"   U o o U");
        Console.WriteLine(@"    \ w /");
    }
}
```

2. Replace `Program.cs` with the code below:

```csharp
// Lab 13: Abstraction.
var pickles = new Dog("Pickles", 3);
pickles.Bark();                      // you don't know how the woof gets made. you don't need to.
Console.WriteLine();

Pet p = new Puppy();                 // a finished kid class
p.Speak();
p.Nap();
```

3. Run the program:

```bash
dotnet run
```

## What you should see

```text
Woof!

  ______
 < Yip! >
  ------
     \
   U o o U
    \ w /
zzz...
```

## What just happened

Two flavors of abstraction showed up. The first is the everyday kind: `pickles.Bark()` is all you ever need to write, and you never have to think about what happens inside. The second is the formal kind, the [`abstract`](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/abstract) keyword. `Pet` is a blueprint with one room left unfinished on purpose: every pet must `Speak()`, but `Pet` doesn't say how. `Puppy` finishes that room, so `Puppy` can be built. `Nap()` came along for free, already finished.

If encapsulation (Lab 09) is the lock on the door, abstraction is the clean button on the wall. Encapsulation keeps your hands off the internals. Abstraction means you never have to think about them in the first place.

## Cloud translation

Azure App Service. App Service hides the servers, the patching, the scaling and the 3am infrastructure drama, and hands you a clean surface where you deploy code and pretend the rest doesn't exist.

## Break Pickles on Purpose

1. In `Program.cs`, replace the `Pet p = new Puppy();` line with the code below:

   ```csharp
   Pet p = new Pet();
   ```

2. Run `dotnet run`:

   ```text
   error CS0144: Cannot create an instance of the abstract type or interface 'Pet'
   ```

   You can't deploy a blueprint that's still a sketch, and the compiler won't let you try.

3. Put `new Puppy()` back and run again.

## Check yourself

<details>
<summary>What's the difference between an abstract class and an interface?</summary>

An interface is a pure contract: a list of what you must do, no finished behavior. An abstract class can mix unfinished pieces (like `Speak()`) with finished, shared behavior (like `Nap()`). And a class can sign many interfaces but inherit from only one class.
</details>

**Stuck?** Compare with [`solutions/lab-13`](solutions/lab-13/).
**Next:** [Lab 14: Wrap-Up](lab-14-wrap-up.md)
