// Lab 11: a sibling class. Same Speak() call, very different energy.
public class Cat : Animal
{
    public Cat(string name) : base(name)
    {
    }

    public override void Speak()
    {
        Console.WriteLine(Bubble.Wrap("Meow. (This is judgment.)"));
        Console.WriteLine(@"     \");
        Console.WriteLine(@"      \   /\_/\");
        Console.WriteLine(@"          ( -.- )");
        Console.WriteLine(@"           > ^ <   " + Name);
    }
}
