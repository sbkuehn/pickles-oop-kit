using System.Text;

// Drop-in helper for the labs: draws a Dog object in the terminal.
// The face reads the dog's IsHungry value and the collar shows the first letter of Name,
// so you can see object data on screen. Works with every lab from Lab 05 onward.
public static class DogArt
{
    public static string Render(Dog dog, string? message = null)
    {
        var eyes = dog.IsHungry ? "o    o" : "^    ^";
        var mouth = dog.IsHungry ? "   ()   " : @"  \__/  ";
        var initial = string.IsNullOrEmpty(dog.Name) ? '?' : char.ToUpperInvariant(dog.Name[0]);
        var pad = "        ";

        var sb = new StringBuilder();
        if (!string.IsNullOrWhiteSpace(message))
        {
            sb.AppendLine(Bubble.Wrap(message));
            sb.AppendLine(@"      \");
            sb.AppendLine(@"       \");
        }

        sb.AppendLine(pad + @"   __         __");
        sb.AppendLine(pad + @"  /  \_______/  \");
        sb.AppendLine(pad + @"  \__/       \__/");
        sb.AppendLine(pad + $"    |  {eyes}  |");
        sb.AppendLine(pad + @"    |   (__)   |");
        sb.AppendLine(pad + $"     \\{mouth}/");
        sb.AppendLine(pad + @"      \______/");
        sb.AppendLine(pad + $"     __|[{initial}] |__");
        sb.AppendLine(pad + @"    /          \");
        sb.AppendLine(pad + @"   |  |      |  |");
        sb.AppendLine(pad + @"   |__|______|__|");
        sb.AppendLine(pad + @"     (__)  (__)");
        sb.Append(pad + $"{dog.Name} | age {dog.Age} | hungry: {dog.IsHungry}");
        return sb.ToString();
    }
}
