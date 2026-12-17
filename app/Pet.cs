using PicklesLab.Art;

namespace PicklesLab.Animals;

// Step 13: an abstract class. A blueprint with a room left unfinished on purpose.
// You can't write `new Pet()`; you can only build a kid class that finishes Speak().
public abstract class Pet
{
    public abstract void Speak();            // every pet speaks. details: TBD by the kid class.

    public void Nap()                        // shared, finished behavior
    {
        Console.WriteLine("zzz...");
    }
}

public class Puppy : Pet
{
    public override void Speak()             // finishes the room
    {
        Console.WriteLine(Bubble.Wrap("Yip!"));
        Console.WriteLine(@"     \");
        Console.WriteLine(@"   U o o U");
        Console.WriteLine(@"    \ w /");
    }
}
