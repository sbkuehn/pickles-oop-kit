// Lab 02: a tiny Dog class with two kinds of badges.
public class Dog
{
    public string Name = "Pickles";   // public: the name tag. Anyone can read it.
    private int treatStash = 12;      // private: the locked desk drawer.

    public int CountTreats()          // a public door into the private drawer
    {
        return treatStash;
    }
}
