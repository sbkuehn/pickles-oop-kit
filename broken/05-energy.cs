// Step 9: Encapsulation. Go through the front door, Eat(), like a civilized program.
// Expected: error CS0122: 'Dog.energy' is inaccessible due to its protection level

var dog = new Dog();
dog.energy = -100;

public class Dog
{
    private int energy;

    public void Eat() => energy++;
}
