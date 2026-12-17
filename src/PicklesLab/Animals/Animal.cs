namespace PicklesLab.Animals;

// Step 10 + 11: the parent class.
// Everything that inherits from Animal gets Name, Breathe() and a Speak() it can override.
public class Animal
{
    private string name = "";              // Step 9: the real storage stays private

    protected Animal(string name)          // protected: only Animal and its kids can call this
    {
        Name = name;                       // goes through the bouncer below, even here
    }

    // Step 7: a property with a bouncer on the setter.
    public string Name
    {
        get => name;
        set
        {
            if (string.IsNullOrWhiteSpace(value) || value.Length > 30)
            {
                throw new ArgumentException("Every good dog needs a real name (1 to 30 characters).");
            }
            name = value.Trim();
        }
    }

    // Written once, up here. Every kid class gets this for free.
    public void Breathe()
    {
        Console.WriteLine($"{Name} breathes in... and out. (Inherited from Animal, no extra code needed.)");
    }

    // virtual = "kids, feel free to change me"
    public virtual void Speak()
    {
        Console.WriteLine("Generic sound");
    }
}
