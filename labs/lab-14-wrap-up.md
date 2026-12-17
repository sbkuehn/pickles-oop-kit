# Lab 14: Wrap-Up (Pickles Would Like a Treat)

**Objective:** Run the finished app, review every concept in one go, and pick a challenge.
**Time:** as long as you like

You made it to the end. You built a class, made objects, wrote all three flavors of methods, guarded data with properties and constructors, locked up internals, inherited, overrode, signed contracts and finished an abstract blueprint. That's every core idea of object oriented programming, and you wrote every line yourself.

## Take the full tour

The finished version of Pickles lives in `src/PicklesLab`. The finished app has every lab's ideas in one place, plus a guided tour. From the repo root:

```bash
cd src/PicklesLab
dotnet run -- tour --pause
```

Press Enter to move through all 13 steps. Other tricks to try:

```bash
dotnet run -- say "I finished all the labs"
dotnet run -- walk 45
dotnet run -- feed
dotnet run -- zoo
dotnet run -- --name YourDogsName --age 4 bark
```

## Watch every error on purpose, all at once

From the repo root, run every broken example and compare the real compiler error to the promised one:

```bash
./scripts/show-errors.sh       # macOS / Linux
```

```powershell
./scripts/show-errors.ps1      # Windows / PowerShell 7
```

## Read the drawing helpers

Remember the two files from Lab 05 you didn't need to understand yet? Open `Art/DogArt.cs` in your workspace now. You'll recognize a `static` class, methods with input and return values, a `string?` parameter, and an `if` that reads `dog.IsHungry` to pick her face. Not so mysterious anymore, right?

## Pickles speaks PowerShell and Python

Same dog, same ideas, different accent. The `bonus/` folder has Pickles as real classes in both languages, with the same ASCII art.

```powershell
./bonus/powershell/Pickles.ps1 -Command zoo
```

```bash
python3 bonus/python/pickles.py zoo
```

## Challenges

Pick one, or all of them. There are no solutions for these on purpose.

1. **Sit, if you're not hungry.** Add a `Sit()` method to `Dog` that only works when `IsHungry` is `false`, and prints a dramatic refusal otherwise.
2. **A Corgi.** Create `class Corgi : Dog` that overrides `Speak()`. (Hint: `Dog.Speak()` needs `virtual` or `override` in its chain. The compiler will guide you.)
3. **Contract for the cat.** Make `Cat` sign `IPet` and deliver a `Play()` that is suitably unimpressed.
4. **A real treat counter.** Replace the hard-coded `treatStash = 12` with a constructor parameter and a `GiveTreat()` method that refuses when the stash is empty.
5. **Your own broken example.** Write a new file in `broken/` that breaks a rule your own way, put the expected error in a comment, and run `show-errors` to prove the compiler agrees with you.

Pickles remains unbothered by every single concept in this repo. She would also like a treat.
