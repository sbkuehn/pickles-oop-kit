// Lab 04: the full blueprint. Data up top, behavior underneath.
public class Dog
{
    public string Name = "";          // CHANGED: no more hard-coded "Pickles"
    public int Age;                   // NEW
    public bool IsHungry;             // NEW

    private int treatStash = 12;

    public int CountTreats()
    {
        return treatStash;
    }

    public int GetAge()
    {
        return Age;                   // CHANGED: uses the dog's own Age now
    }

    public void Bark()
    {
        Console.WriteLine("Woof!");
    }
}
