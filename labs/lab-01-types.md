# Lab 01: Types (Boxes With Trust Issues)

**Objective:** Store Pickles' details in typed variables and watch the compiler reject a value in the wrong box.
**Time:** about 10 minutes
**You'll touch:** `Program.cs`
**Blog post section:** Step 1

## Before you start

Finish [Lab 00](lab-00-setup.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Open `Program.cs` and replace everything in the file with the code below:

```csharp
// Lab 01: Types. Every value goes in a box with a label.
string name = "Pickles";      // text box
int age = 3;                  // whole-number box
bool isHungry = true;         // true/false box (always true, in her case)
double weightKg = 11.4;       // decimal box

Console.WriteLine($"Name:    {name}");
Console.WriteLine($"Age:     {age}");
Console.WriteLine($"Hungry?  {isHungry}");
Console.WriteLine($"Weight:  {weightKg} kg");
```

2. Run the program:

```bash
dotnet run
```

## What you should see

```text
Name:    Pickles
Age:     3
Hungry?  True
Weight:  11.4 kg
```

## What just happened

You made four boxes, and each box has a label: `string` holds text, `int` holds whole numbers, `bool` holds `true` or `false`, and `double` holds decimals. The `$"..."` strings are called interpolated strings, and the `{name}` parts get swapped out for whatever sits in that box when the line runs. Microsoft's list of [built-in types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/built-in-types) has the full lineup when you're curious.

## Cloud translation

Azure resource types work the same way. A VNet can't moonlight as a SQL database, and an `int` box can't hold the word "Pickles." Each type has rules, minus the change advisory board.

## Break Pickles on Purpose

1. Change the age line so the int box gets text instead of a number:

   ```csharp
   int age = "Pickles";
   ```

2. Run `dotnet run` again. The build fails before anything runs:

   ```text
   error CS0029: Cannot implicitly convert type 'string' to 'int'
   ```

3. Change the line back to `int age = 3;` and run again to confirm you're healthy.

Getting yelled at during the build is a gift, by the way. An error at build time costs you ten seconds. The same mistake at 2am in production costs you a whole lot more.

## Check yourself

<details>
<summary>Which type would you use to store whether Pickles has been walked today?</summary>

`bool`. The answer is either `true` or `false`, and that's exactly the box `bool` provides.
</details>

<details>
<summary>What happens if you write <code>double weightKg = 11;</code> instead of <code>11.4</code>?</summary>

The build works. A whole number fits fine in a decimal box (C# quietly widens 11 into 11.0). The reverse, shoving a decimal into an `int`, gets refused.
</details>

**Stuck?** Compare with [`solutions/lab-01`](solutions/lab-01/).
**Next:** [Lab 02: Access Modifiers](lab-02-access-modifiers.md)
