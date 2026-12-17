// Lab 13: an abstract class. A blueprint with one room left unfinished on purpose.
public abstract class Pet
{
    public abstract void Speak();     // every pet speaks. details: TBD by the kid class.

    public void Nap()                 // shared, finished behavior
    {
        Console.WriteLine("zzz...");
    }
}

public class Puppy : Pet
{
    public override void Speak()      // finishes the room
    {
        Console.WriteLine(Bubble.Wrap("Yip!"));
        Console.WriteLine(@"     \");
        Console.WriteLine(@"   U o o U");
        Console.WriteLine(@"    \ w /");
    }
}
