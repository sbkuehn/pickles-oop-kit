// Step 2: Access modifiers. Private means the locked desk drawer.
// Expected: error CS0122: 'Dog.treatStash' is inaccessible due to its protection level

var dog = new Dog();
dog.treatStash = 0;

public class Dog
{
    public string Name = "Pickles";
    private int treatStash = 12;
}
