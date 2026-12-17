# Lab 06: Methods (Things the Dog Can Do)

**Objective:** Add a method with input, a method with a return value, and a `void` method that changes the dog.
**Time:** about 15 minutes
**You'll touch:** `Dog.cs`, `Program.cs`
**Blog post section:** Step 6

## Before you start

Finish [Lab 05](lab-05-objects.md). Your terminal should be in `workspace/PicklesLab`, with the `Art` folder copied in.

## Steps

1. Replace `Dog.cs` with the version below. The three `NEW` methods sit at the bottom:

```csharp
// Lab 06: three flavors of methods.
public class Dog
{
    public string Name = "";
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

    public void Walk(int minutes)     // NEW 6.1: input goes in the parentheses
    {
        Console.WriteLine($"{Name} walked for {minutes} minutes.");
        IsHungry = true;              // walks always end in hunger
    }

    public int GetDogYears()          // NEW 6.2: hands back a value
    {
        return Age * 7;
    }

    public void Feed()                // NEW 6.3: void, but it changes the dog
    {
        IsHungry = false;
    }
}
```

2. Replace `Program.cs` with the code below:

```csharp
// Lab 06: Methods.
var pickles = new Dog();
pickles.Name = "Pickles";
pickles.Age = 3;

pickles.Walk(20);                            // 6.1: a method with input

int years = pickles.GetDogYears();           // 6.2: a method with a return value
Console.WriteLine($"{pickles.Name} is {years} in dog years.");
Console.WriteLine();

Console.WriteLine(DogArt.Render(pickles, "Walks make me hungry."));
Console.WriteLine();

pickles.Feed();                              // 6.3: void, but the dog changes
Console.WriteLine(DogArt.Render(pickles, "Fed! Look at my face."));
```

3. Run the program:

```bash
dotnet run
```

## What you should see

```text
Pickles walked for 20 minutes.
Pickles is 21 in dog years.

  _______________________
 < Walks make me hungry. >
  -----------------------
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

  _______________________
 < Fed! Look at my face. >
  -----------------------
      \
       \
           __         __
          /  \_______/  \
          \__/       \__/
            |  ^    ^  |
            |   (__)   |
             \  \__/  /
              \______/
             __|[P] |__
            /          \
           |  |      |  |
           |__|______|__|
             (__)  (__)
        Pickles | age 3 | hungry: False
```

Watch her face change between the two pictures. Same dog, new state.

## What just happened

You used all three flavors of [methods](https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/classes-and-structs/methods):

- `Walk(int minutes)` takes input. The `20` you passed in landed in the `minutes` box.
- `GetDogYears()` hands back an `int`, which you caught in `years`.
- `Feed()` is `void`, so you got nothing back, but the method still changed `IsHungry` from `true` to `false`. Silent doesn't mean useless.

(Vets will tell you the "multiply by seven" dog years rule is a myth, but the math makes a great return value, so we're keeping the bit.)

## Cloud translation

`Walk(20)` is `az vm resize --size Standard_D4s_v5`: you tell the thing exactly what you want through a parameter. `GetDogYears()` is `Get-AzVM`, which hands you actual data instead of vibes. `Feed()` is `Start-AzVM`, which changes the state of something real and does not report back with feelings.

## Break Pickles on Purpose

1. In `Program.cs`, replace the `pickles.Walk(20);` line with the code below:

   ```csharp
   pickles.Walk("twenty");
   ```

2. Run `dotnet run`:

   ```text
   error CS1503: Argument 1: cannot convert from 'string' to 'int'
   ```

   The `minutes` parameter is an `int` box, and "twenty" is text. Types follow you everywhere, including into method calls.

3. Put `pickles.Walk(20);` back and run again.

## Check yourself

<details>
<summary>Write the first line of a method that takes a number of treats and returns nothing.</summary>

`public void GiveTreats(int count)`. Input goes in the parentheses, and `void` says nothing comes back.
</details>

**Stuck?** Compare with [`solutions/lab-06`](solutions/lab-06/).
**Next:** [Lab 07: Properties](lab-07-properties.md)
