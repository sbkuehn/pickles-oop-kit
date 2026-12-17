using System.Text;
using PicklesLab.Animals;

namespace PicklesLab.Art;

// Draws a dog in the terminal from a Dog object's own data.
// The collar tag shows her initial, and her face changes with IsHungry,
// so you can literally see object state on screen.
public static class DogArt
{
    public static string Render(Dog dog, string? message = null)
    {
        var eyes = dog.IsHungry ? "o    o" : "^    ^";
        var mouth = dog.IsHungry ? "   ()   " : @"  \__/  ";
        var initial = char.ToUpperInvariant(dog.Name[0]);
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
        sb.Append(pad + $"{dog.Name} | age {dog.Age} | hungry: {dog.IsHungry} | energy [{dog.EnergyBar}]");
        return sb.ToString();
    }
}
