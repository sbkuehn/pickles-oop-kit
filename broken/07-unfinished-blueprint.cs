// Step 13: Abstraction. You can't deploy a blueprint that's still a sketch.
// Expected: error CS0144: Cannot create an instance of the abstract type or interface 'Pet'

Pet p = new Pet();

public abstract class Pet
{
    public abstract void Speak();
}
