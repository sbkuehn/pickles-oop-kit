using PicklesLab.Art;

namespace PicklesLab.Animals;

// One parent class (Animal), many contracts (IPet, IGuardDog).
public class Dog : Animal, IPet, IGuardDog
{
    private const int MaxEnergy = 10;
    private int energy = 4;                      // Step 9: encapsulated. No touching from outside.

    // Step 8: no dog gets born without papers.
    public Dog(string name, int age) : base(name)
    {
        if (age < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(age), "Dogs can't be negative years old.");
        }

        Age = age;
        IsHungry = true;                         // a sensible default. she is always hungry.
    }

    public int Age { get; set; }

    // Anyone can read IsHungry, but only Dog's own methods can change the value.
    public bool IsHungry { get; private set; }

    // Read-only window into the private energy field.
    public string EnergyBar => new string('#', energy).PadRight(MaxEnergy, '.');

    // Step 3 + 6.2: a method that hands something back.
    public int GetDogYears()
    {
        return Age * 7;
    }

    // Step 3 + 6.3: void. Does the thing, hands nothing back.
    public void Bark()
    {
        Console.WriteLine(DogArt.Render(this, "Woof!"));
    }

    // Step 6.1: a method with input.
    public void Walk(int minutes)
    {
        if (minutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(minutes), "A walk needs at least one minute.");
        }

        energy = Math.Max(0, energy - Math.Max(1, minutes / 10));
        IsHungry = true;                         // walks always end in hunger
        Console.WriteLine($"{Name} walked for {minutes} minutes.");
    }

    // Step 6.3: void, but it still changes the object.
    public void Feed()
    {
        IsHungry = false;
        energy = Math.Min(MaxEnergy, energy + 3);
    }

    // Step 9: the front door to the private energy field. A snack, not a meal.
    public void Eat()
    {
        energy = Math.Min(MaxEnergy, energy + 1);
    }

    // Step 11: same call as every Animal, her own answer.
    public override void Speak()
    {
        Console.WriteLine(DogArt.Render(this, "Woof"));
    }

    // IPet contract, delivered.
    public void Play()
    {
        Console.WriteLine($"{Name} plays fetch. The ball comes back slightly damp.");
    }

    // IGuardDog contract, delivered with her whole chest.
    public void AlertOnMailCarrier()
    {
        Console.WriteLine(DogArt.Render(this, "BARK BARK BARK BARK"));
    }
}
