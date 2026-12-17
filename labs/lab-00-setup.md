# Lab 00: Set Up Your Kennel

**Objective:** Install the .NET SDK, create the project you'll build on for every lab, and run your first program.
**Time:** about 10 minutes
**Blog post section:** Before We Start: How to Follow Along

Every lab after this one builds on the same little project, so this is the only setup you'll do. Think of this lab as building the dog house before the dog shows up.

## Steps

1. Install the [.NET 10 SDK](https://dotnet.microsoft.com/download) for your operating system. Windows, macOS and Linux all work.

2. Open a terminal and confirm the install worked:

   ```bash
   dotnet --version
   ```

   You should see a version number that starts with `10.`.

3. From the root of this repo, create your workspace project. The `workspace/` folder is ignored by git, so you can make a mess in there with zero consequences.

   ```bash
   dotnet new console -n PicklesLab -o workspace/PicklesLab
   cd workspace/PicklesLab
   ```

4. Run the program .NET just generated for you:

   ```bash
   dotnet run
   ```

5. Optional but nice: open the folder in [Visual Studio Code](https://code.visualstudio.com/) with the [C# Dev Kit](https://code.visualstudio.com/docs/languages/csharp) extension. You get color, autocomplete and red squiggles that warn you about mistakes before you even run anything. Any text editor works, though.

## What you should see

```text
Hello, World!
```

## What just happened

`dotnet new console` scaffolded a tiny project: a `PicklesLab.csproj` file that describes the project, and a `Program.cs` file with one line of code. `dotnet run` compiled that code and ran the result. Every lab from here on follows the same loop: change some code, run `dotnet run`, look at what Pickles does.

## Cloud translation

This is the "deploy a hello world web app before you touch the real one" move. You're proving the toolchain works before you trust the toolchain with anything important.

## Check yourself

<details>
<summary>Which folder should your terminal be in for every lab?</summary>

`workspace/PicklesLab`, the folder that holds `PicklesLab.csproj`. If `dotnet run` ever complains about a missing project, check your current folder first.
</details>

**Next:** [Lab 01: Types](lab-01-types.md)
