// Lab 11: Animal gets a Speak() its kids can override.
public class Animal
{
    private string name = "";

    protected Animal(string name)     // protected: only Animal and its kids can call this
    {
        Name = name;
    }

    public string Name                // MOVED here from Dog.cs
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

    public void Breathe()
    {
        Console.WriteLine($"{Name} breathes in... and out.");
    }

    public virtual void Speak()       // NEW: virtual = "kids, feel free to change me"
    {
        Console.WriteLine("Generic sound");
    }
}
