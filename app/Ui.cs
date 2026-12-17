namespace PicklesLab;

// Small console helpers. Color is skipped when NO_COLOR is set or output is redirected.
public static class Ui
{
    private static bool UseColor =>
        Environment.GetEnvironmentVariable("NO_COLOR") is null && !Console.IsOutputRedirected;

    public static void Header(string text)
    {
        if (UseColor)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
        }
        Console.WriteLine($"== {text} ==");
        if (UseColor)
        {
            Console.ResetColor();
        }
    }

    public static void Error(string text)
    {
        if (UseColor)
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        Console.Error.WriteLine(text);
        if (UseColor)
        {
            Console.ResetColor();
        }
    }

    public static void Help()
    {
        Console.WriteLine("""

        Pickles knows these tricks:

          dotnet run                     say hello
          dotnet run -- tour             walk through all 13 steps from the blog post
          dotnet run -- tour --pause     same tour, one step at a time (press Enter)
          dotnet run -- bark             a void method, in dog form
          dotnet run -- say <text>       Pickles says whatever you type
          dotnet run -- walk <minutes>   a method with input
          dotnet run -- feed             a void method that changes state
          dotnet run -- years            a method with a return value
          dotnet run -- zoo              polymorphism: one Speak() call, two animals
          dotnet run -- help             this list

        Make your own dog (the constructor checks her papers):

          dotnet run -- --name Waffles --age 5 bark
        """);
    }
}
