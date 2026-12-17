// Step 3: void hands nothing back, so there is nothing to catch.
// Expected: error CS0029: Cannot implicitly convert type 'void' to 'int'

var dog = new Dog();
int oops = dog.Bark();

public class Dog
{
    public void Bark() => Console.WriteLine("Woof!");
}
