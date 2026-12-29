# Pickles Object Oriented Programming Kit

**Author:** Shannon Eldridge-Kuehn
**Date:** December 17, 2026

This is the companion repo for my Wrong Roads Worth Taking post, [**Pickles the Dog Teaches Object Oriented Programming**](https://wrongroadsworthtaking.com/post/pickles-the-dog-teaches-object-oriented-programming/), over at [wrongroadsworthtaking.com](https://wrongroadsworthtaking.com). The post explains classes, objects, methods, `void`, inheritance, polymorphism and the rest using a very hungry dog named Pickles. This repo lets you run every one of those ideas yourself, right in your terminal, and Pickles shows up in ASCII form to help.

You don't need any programming background. If you can open a terminal and type `dotnet run`, you're qualified.

```text
  ______________________________________
 / Hi! I'm Pickles. Run `dotnet run --  \
 | tour` and I'll teach you OOP. Treats |
 \ accepted.                            /
  --------------------------------------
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
        Pickles | age 3 | hungry: True | energy [####......]
```

Pickles isn't just a picture, by the way. Her face is drawn from her own object data. When `IsHungry` is `true` her mouth hangs open; call `Feed()` and the eyes and smile change. The letter on her collar comes from her `Name`. That's object state you can literally see.

## Two ways to use this repo

**1. Build Pickles yourself with the labs (recommended).** Fifteen short, step-by-step labs, one per concept from the blog post. You start from an empty console app and finish with a dog that inherits, overrides, signs contracts and draws herself in your terminal. Every lab shows the real output you should see, a cloud translation, and one "break Pickles on purpose" exercise with the real compiler error.

Start here: **[labs/README.md](labs/README.md)**

**2. Run the finished app.** Already comfortable, or want to see where the labs end up? The completed version lives in the `app` folder, with a guided tour of all 13 concepts. Keep reading for that path.

## What's in the repo

Everything sits at most one folder deep, so nothing hides.

```text
app/         the finished Pickles app (dotnet run from here)
art/         the two drawing helpers you copy in during Lab 05
bonus/       Pickles in PowerShell (Pickles.ps1) and Python (pickles.py)
broken/      seven programs that fail to compile on purpose
labs/        the 15 lab guides, start with labs/README.md
scripts/     run and show-errors helpers for bash and PowerShell
solutions/   lab-01 through lab-13, each lab's finished files
workspace/   created by you in Lab 00 (ignored by git)
```

## What you need

- The [.NET 10 SDK](https://dotnet.microsoft.com/download) for the main app. Check with `dotnet --version`.
- Optional: [PowerShell 7+](https://learn.microsoft.com/en-us/powershell/scripting/install/installing-powershell) for the PowerShell bonus and `.ps1` helper scripts.
- Optional: [Python 3.9+](https://www.python.org/downloads/) for the Python bonus.

Works on Windows, macOS and Linux.

## Quick start (finished app)

```bash
git clone https://github.com/sbkuehn/pickles-oop-kit.git
cd pickles-oop-kit/app
dotnet run
```

Then take the full tour, which walks through all 13 steps from the blog post in order:

```bash
dotnet run -- tour
```

Prefer one step at a time? Add `--pause` and press Enter between steps:

```bash
dotnet run -- tour --pause
```

The `--` matters. Everything after the `--` goes to Pickles instead of to `dotnet` itself.

## Everything Pickles knows

| Command | What you'll see | Blog post step |
|---|---|---|
| `dotnet run` | Pickles says hello | |
| `dotnet run -- tour` | All 13 steps, start to finish | 1 to 13 |
| `dotnet run -- bark` | A `void` method: does the thing, hands nothing back | 3, 6.3 |
| `dotnet run -- say "your text"` | Pickles says whatever you type | 6.1 |
| `dotnet run -- walk 20` | A method with input (and walks always end in hunger) | 6.1 |
| `dotnet run -- feed` | A `void` method that still changes the object | 6.3 |
| `dotnet run -- years` | A method with a return value | 6.2 |
| `dotnet run -- zoo` | Polymorphism: one `Speak()` call, a dog and a cat answer differently | 11 |
| `dotnet run -- help` | The trick list | |

Make your own dog with `--name` and `--age`. The constructor checks her papers, and the `Name` property won't accept a blank name:

```bash
dotnet run -- --name Waffles --age 5 feed
dotnet run -- --name "   " bark     # the property bouncer says no
```

Want to run from the repo root instead? Use the helper scripts:

```bash
./scripts/run.sh tour                # macOS / Linux
```

```powershell
./scripts/run.ps1 tour               # Windows / PowerShell 7
```

## Where each concept lives

| Blog post step | Concept | Finished file | Lab |
|---|---|---|---|
| 1 | Types | `app/Tour.cs` (Step 1) | [Lab 01](labs/lab-01-types.md) |
| 2 | Access modifiers | `app/Dog.cs` (`private int energy`) | [Lab 02](labs/lab-02-access-modifiers.md) |
| 3, 6 | Return types, `void`, methods | `app/Dog.cs` | [Lab 03](labs/lab-03-return-types.md), [Lab 06](labs/lab-06-methods.md) |
| 4, 5 | Classes and objects | `Dog.cs`, plus three dogs from one blueprint in `Tour.cs` (Step 5) | [Lab 04](labs/lab-04-classes.md), [Lab 05](labs/lab-05-objects.md) |
| 7 | Properties with a bouncer | `app/Animal.cs` (`Name`) | [Lab 07](labs/lab-07-properties.md) |
| 8 | Constructors | `app/Dog.cs` (`Dog(string name, int age)`) | [Lab 08](labs/lab-08-constructors.md) |
| 9 | Encapsulation | `Dog.cs` (`energy`, `Eat()`, `Feed()`, `EnergyBar`) | [Lab 09](labs/lab-09-encapsulation.md) |
| 10 | Inheritance | `Animal.cs` (`Breathe()`), inherited by `Dog` and `Cat` | [Lab 10](labs/lab-10-inheritance.md) |
| 11 | Polymorphism | `Animal.cs` (`virtual Speak()`), `Dog.cs` and `Cat.cs` (`override`) | [Lab 11](labs/lab-11-polymorphism.md) |
| 12 | Interfaces | `app/Interfaces.cs` (`IPet`, `IGuardDog`) | [Lab 12](labs/lab-12-interfaces.md) |
| 13 | Abstraction | `app/Pet.cs` (`abstract class Pet`, `Puppy`) | [Lab 13](labs/lab-13-abstraction.md) |

The ASCII art lives in `app/DogArt.cs` and `app/Bubble.cs`. `DogArt.cs` draws Pickles from a `Dog` object and `Bubble.cs` draws the speech bubble.

## Broken on purpose

The `broken/` folder holds seven tiny programs that **don't compile**, on purpose. Each one breaks a rule from the post and says which compiler error to expect:

| File | Rule broken | Expected error |
|---|---|---|
| `01-wrong-box.cs` | Putting a dog in a number box | CS0029 |
| `02-treat-stash.cs` | Raiding a private field | CS0122 |
| `03-void-return.cs` | Catching a return value from `void` | CS0029 |
| `04-no-papers.cs` | Building a dog without constructor arguments | CS7036 |
| `05-energy.cs` | Skipping the front door to private state | CS0122 |
| `06-broken-contract.cs` | Claiming an interface without delivering | CS0535 |
| `07-unfinished-blueprint.cs` | Creating an abstract class directly | CS0144 |

Run all seven and compare the real compiler error to the promised one:

```bash
./scripts/show-errors.sh             # macOS / Linux
```

```powershell
./scripts/show-errors.ps1            # Windows / PowerShell 7
```

Each file gets built in a throwaway scratch project, so nothing in the repo changes. Honestly, reading compiler errors on purpose is one of the best ways to stop being scared of them.

## Bonus: Pickles speaks PowerShell and Python

Same dog, same ideas, different accent.

```powershell
cd bonus
./Pickles.ps1                        # hello
./Pickles.ps1 -Command feed
./Pickles.ps1 -Command zoo
./Pickles.ps1 -Command say -Message 'hello from PowerShell'
```

```bash
cd bonus
python3 pickles.py                   # hello
python3 pickles.py feed
python3 pickles.py zoo
python3 pickles.py say "hello from Python"
```

Both versions use real classes: a parent `Animal`, a `Dog` with a constructor, a `Cat` that overrides `Speak`, and a little encapsulated energy meter.

## Ideas to try next

- Add a `Sit()` method to `Dog` that only works when she isn't hungry. (Good luck.)
- Make a `Corgi` class that inherits from `Dog` and overrides `Speak()`.
- Give `Cat` the `IPet` contract and see what the compiler demands.
- Add a new file to `broken/` that breaks a rule your own way, then run `show-errors` to confirm.

## License

MIT. See `LICENSE`. Pickles herself remains unlicensed and would like a treat.
