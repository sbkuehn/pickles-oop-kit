# Lab 05: Objects (The Blueprint, Now With Consequences)

**Objective:** Build three real dogs from one class, and meet Pickles in the terminal.
**Time:** about 15 minutes
**You'll touch:** `Program.cs`, plus two drop-in helper files
**Blog post section:** Step 5

## Before you start

Finish [Lab 04](lab-04-classes.md). Your terminal should be in `workspace/PicklesLab`.

## Steps

1. Copy the drawing helpers into your project. These two files draw Pickles and her speech bubbles. You don't need to understand them yet (Lab 14 invites you back to read them).

   macOS or Linux:

   ```bash
   cp -r ../../labs/assets/Art .
   ```

   Windows PowerShell:

   ```powershell
   Copy-Item -Recurse ../../labs/assets/Art .
   ```

2. Leave `Dog.cs` exactly as Lab 04 left the file. Replace `Program.cs` with the code below:

```csharp
// Lab 05: Objects. Three real dogs from one blueprint.
var pickles = new Dog();
pickles.Name = "Pickles";
pickles.Age = 3;
pickles.IsHungry = true;

var waffles = new Dog();
waffles.Name = "Waffles";
waffles.Age = 5;                     // we never set IsHungry for Waffles

var sirBarkalot = new Dog();
sirBarkalot.Name = "SirBarkalot";
sirBarkalot.Age = 1;
sirBarkalot.IsHungry = true;

Console.WriteLine($"{pickles.Name} is {pickles.Age}. Hungry? {pickles.IsHungry}");
Console.WriteLine($"{waffles.Name} is {waffles.Age}. Hungry? {waffles.IsHungry}");
Console.WriteLine($"{sirBarkalot.Name} is {sirBarkalot.Age}. Hungry? {sirBarkalot.IsHungry}");
Console.WriteLine();

Console.WriteLine(DogArt.Render(pickles, "Hi! I'm a real object now."));
```

3. Run the program:

```bash
dotnet run
```

## What you should see

```text
Pickles is 3. Hungry? True
Waffles is 5. Hungry? False
SirBarkalot is 1. Hungry? True

  ____________________________
 < Hi! I'm a real object now. >
  ----------------------------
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

Hi, Pickles.

## What just happened

Each `new Dog()` built a separate object from the same blueprint, and each object carries its own copy of the data. Setting Waffles' age never touches Pickles. Also notice that Waffles says `Hungry? False`. We never set `IsHungry` for Waffles, so the `bool` box got its default value, which is `false`. (Lab 08 fixes that with a constructor, because a not-hungry dog is clearly a bug.)

The drawing helper reads Pickles' own object data: the letter on her collar comes from `Name`, and her open mouth comes from `IsHungry` being `true`. That's object state you can literally see.

## Cloud translation

The class is the VM image. The object is the actual VM you now have to pay for. Same image, three VMs, three separate disks, and one of them is definitely going to end up named "test" with nobody remembering what that VM does. The idea holds across clouds too: Azure Compute Gallery images, AWS AMIs and Google Compute Engine images are all classes, and every VM you launch from one is an object with a bill attached.

## Break Pickles on Purpose

1. In `Program.cs`, right after `pickles.Age = 3;`, give Pickles a property the blueprint never described:

   ```csharp
   pickles.Breed = "Mystery mutt";
   ```

2. Run `dotnet run`:

   ```text
   error CS1061: 'Dog' does not contain a definition for 'Breed' and no accessible extension method 'Breed' accepting a first argument of type 'Dog' could be found (are you missing a using directive or an assembly reference?)
   ```

   Objects can only have what their class describes. No `Breed` in the blueprint, no `Breed` on the dog.

3. Delete the line and run again. (Want a `Breed`? Add `public string Breed = "";` to `Dog.cs` and the same line works. Give the Breed field a try!)

## Check yourself

<details>
<summary>If you change <code>waffles.Name</code> to "Pancake", what happens to <code>pickles.Name</code>?</summary>

Nothing. Separate objects, separate data. Pickles stays Pickles.
</details>

**Stuck?** Compare with [`solutions/lab-05`](solutions/lab-05/).
**Next:** [Lab 06: Methods](lab-06-methods.md)
