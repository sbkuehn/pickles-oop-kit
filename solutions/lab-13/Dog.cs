// Lab 12: one parent class, two signed contracts.
public class Dog : Animal, IPet, IGuardDog   // CHANGED: one parent, two contracts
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

    public override void Speak()
    {
        Console.WriteLine(DogArt.Render(this, "Woof"));
    }

    public void Play()                // NEW: IPet contract, delivered
    {
        Console.WriteLine($"{Name} plays fetch. The ball comes back slightly damp.");
    }

    public void AlertOnMailCarrier()  // NEW: IGuardDog contract, delivered with her whole chest
    {
        Console.WriteLine(DogArt.Render(this, "BARK BARK BARK BARK"));
    }
}
