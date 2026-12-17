// Lab 06: three flavors of methods.
public class Dog
{
    public string Name = "";
    public int Age;
    public bool IsHungry;

    private int treatStash = 12;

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

    public void Walk(int minutes)     // NEW 6.1: input goes in the parentheses
    {
        Console.WriteLine($"{Name} walked for {minutes} minutes.");
        IsHungry = true;              // walks always end in hunger
    }

    public int GetDogYears()          // NEW 6.2: hands back a value
    {
        return Age * 7;
    }

    public void Feed()                // NEW 6.3: void, but it changes the dog
    {
        IsHungry = false;
    }
}
