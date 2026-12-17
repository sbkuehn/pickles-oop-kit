// Lab 09: energy lives behind a locked door.
public class Dog
{
    private string name = "";         // NEW: the real storage, locked away

    public string Name                // NEW: the property everyone else uses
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

    public int Age;
    public bool IsHungry;

    public Dog(string name, int age)  // NEW: the constructor. No papers, no dog.
    {
        Name = name;                  // goes through the property bouncer
        Age = age;
        IsHungry = true;              // a sensible default. she is always hungry.
    }

    private int treatStash = 12;
    private int energy = 4;           // NEW: private. Only Dog's own methods touch this.

    public string EnergyBar => new string('#', energy).PadRight(10, '.');   // NEW: a read-only window

    public int CountTreats()
    {
        return treatStash;
    }

    public int GetAge()
    {
        return Age;
    }

    public void Bark()
    {
        Console.WriteLine("Woof!");
    }

    public void Walk(int minutes)
    {
        Console.WriteLine($"{Name} walked for {minutes} minutes.");
        IsHungry = true;
        energy = Math.Max(0, energy - 2);      // NEW: walks burn energy
    }

    public int GetDogYears()
    {
        return Age * 7;
    }

    public void Feed()
    {
        IsHungry = false;
        energy = Math.Min(10, energy + 3);     // NEW: dinner restores energy
    }

    public void Eat()                          // NEW: the front door for a snack
    {
        energy = Math.Min(10, energy + 1);
    }
}
