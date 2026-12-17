using PicklesLab;
using PicklesLab.Animals;
using PicklesLab.Art;

// Usage: dotnet run -- [command] [args] [--name <name>] [--age <years>]
// Run `dotnet run -- help` for the full list.

var name = "Pickles";
var age = 3;
var positional = new List<string>();
var pause = false;

for (var i = 0; i < args.Length; i++)
{
    switch (args[i])
    {
        case "--name" when i + 1 < args.Length:
            name = args[++i];
            break;
        case "--age" when i + 1 < args.Length:
            if (!int.TryParse(args[++i], out age))
            {
                Ui.Error("--age needs a whole number. Types have trust issues, remember?");
                return 1;
            }
            break;
        case "--pause":
            pause = true;
            break;
        default:
            positional.Add(args[i]);
            break;
    }
}

Dog dog;
try
{
    dog = new Dog(name, age);                  // Step 8: the constructor checks her papers
}
catch (ArgumentException ex)
{
    Ui.Error(ex.Message);
    return 1;
}

var command = positional.Count > 0 ? positional[0].ToLowerInvariant() : "hello";
var rest = positional.Skip(1).ToArray();

switch (command)
{
    case "hello":
        Console.WriteLine(DogArt.Render(dog, $"Hi! I'm {dog.Name}. Run `dotnet run -- tour` and I'll teach you OOP. Treats accepted."));
        break;

    case "tour":
        Tour.Run(dog, pause);
        break;

    case "bark":
        dog.Bark();
        break;

    case "say":
        var message = rest.Length > 0 ? string.Join(' ', rest) : "Woof?";
        Console.WriteLine(DogArt.Render(dog, message));
        break;

    case "walk":
        var minutes = 20;
        if (rest.Length > 0 && !int.TryParse(rest[0], out minutes))
        {
            Ui.Error("walk needs minutes as a whole number, like: dotnet run -- walk 20");
            return 1;
        }
        try
        {
            dog.Walk(minutes);
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Ui.Error(ex.Message.Split(" (Parameter")[0]);
            return 1;
        }
        Console.WriteLine(DogArt.Render(dog, "That was great. Is it dinner yet?"));
        break;

    case "feed":
        Console.WriteLine($"Before Feed(): hungry = {dog.IsHungry}");
        dog.Feed();
        Console.WriteLine($"After Feed():  hungry = {dog.IsHungry}");
        Console.WriteLine(DogArt.Render(dog, "Best. Human. Ever."));
        break;

    case "years":
        Console.WriteLine(DogArt.Render(dog, $"I'm {dog.Age}, which is {dog.GetDogYears()} in dog years. The vets say the 7x rule is a myth. I say the math makes a great return value."));
        break;

    case "zoo":
        Animal[] crew = { dog, new Cat("Mochi") };
        foreach (Animal animal in crew)
        {
            animal.Speak();
            Console.WriteLine();
        }
        break;

    case "help":
    case "--help":
    case "-h":
        Ui.Help();
        break;

    default:
        Ui.Error($"Pickles doesn't know the trick \"{command}\" yet.");
        Ui.Help();
        return 1;
}

return 0;
