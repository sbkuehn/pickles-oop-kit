// Lab 10: Dog inherits from Animal. Name and Breathe() now come from the parent.
public class Dog : Animal             // CHANGED: ": Animal" means "I'm an Animal, plus extras"
{
    public Dog(string name, int age) : base(name)   // CHANGED: hand the name up to Animal
    {
        Age = age;
        IsHungry = true;
    }

    public int Age;
    public bool IsHungry;

    private int treatStash = 12;
    private int energy = 4;

    public string EnergyBar => new string('#', energy).PadRight(10, '.');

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
        energy = Math.Max(0, energy - 2);
    }

    public int GetDogYears()
    {
        return Age * 7;
    }

    public void Feed()
    {
        IsHungry = false;
        energy = Math.Min(10, energy + 3);
    }

    public void Eat()
    {
        energy = Math.Min(10, energy + 1);
    }
}
