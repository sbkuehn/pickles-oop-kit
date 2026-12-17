# Lab 08: Constructors (No Object Gets Born Without Papers)

**Objective:** Add a constructor so every new dog arrives with a name, an age and a sensible default.
**Time:** about 15 minutes
**You'll touch:** `Dog.cs`, `Program.cs`
**Blog post section:** Step 8

## Before you start

Finish [Lab 07](lab-07-properties.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Replace `Dog.cs` with the version below. The `NEW` constructor sits right under `IsHungry`:

```csharp
// Lab 08: no dog gets born without papers.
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

2. **Before touching `Program.cs`**, run the program:

```bash
dotnet run
```

   The build fails, and that failure is the lesson:

   ```text
   error CS7036: There is no argument given that corresponds to the required parameter 'name' of 'Dog.Dog(string, int)'
   ```

   Your Lab 07 code still says `new Dog()` with no papers. The moment a constructor exists, C# insists on the name and age every time. The rule protects every future dog in your codebase, including the ones you haven't written yet.

3. Now replace `Program.cs` with the code below:

```csharp
// Lab 08: Constructors.
var pickles = new Dog("Pickles", 3);     // papers in hand
var waffles = new Dog("Waffles", 5);

Console.WriteLine($"{waffles.Name} is {waffles.Age}. Hungry by default? {waffles.IsHungry}");
Console.WriteLine();
Console.WriteLine(DogArt.Render(pickles, "Born with papers."));
```

4. Run the program again:

```bash
dotnet run
```

## What you should see

```text
Waffles is 5. Hungry by default? True

  ___________________
 < Born with papers. >
  -------------------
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

A [constructor](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/constructors) has the same name as the class and no return type, and the constructor runs the instant `new` builds an object. Yours takes a name and an age, sends the name through the property bouncer from Lab 07, and sets `IsHungry` to `true` without being asked. Remember Waffles showing `Hungry? False` back in Lab 05? Fixed. Every dog now starts hungry, which is scientifically accurate.

## Cloud translation

Required parameters in Bicep or input variables in Terraform. You don't get to deploy the module and figure out the naming convention later. The module already has opinions, and so does Pickles.

## Break Pickles on Purpose

1. In `Program.cs`, forget Waffles' age:

   ```csharp
   var waffles = new Dog("Waffles");
   ```

2. Run `dotnet run`:

   ```text
   error CS7036: There is no argument given that corresponds to the required parameter 'age' of 'Dog.Dog(string, int)'
   ```

   Same error code as step 2, but now the compiler names the specific missing piece: `age`.

3. Put the age back and run again.

## Check yourself

<details>
<summary>Why put <code>IsHungry = true;</code> in the constructor instead of setting the value in <code>Program.cs</code>?</summary>

One place, set once, true for every dog. Defaults in the constructor mean nobody can forget them.
</details>

**Stuck?** Compare with [`solutions/lab-08`](solutions/lab-08/).
**Next:** [Lab 09: Encapsulation](lab-09-encapsulation.md)
