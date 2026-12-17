// Lab 03: methods that return something, and methods that don't.
public class Dog
{
    public string Name = "Pickles";
    private int treatStash = 12;

    public int CountTreats()
    {
        return treatStash;
    }

    public int GetAge()               // NEW: promises to hand back an int
    {
        return 3;
    }

    public void Bark()                // NEW: void. Does the thing, hands nothing back.
    {
        Console.WriteLine("Woof!");
    }
}
