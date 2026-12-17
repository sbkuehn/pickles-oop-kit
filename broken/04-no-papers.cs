// Step 8: Constructors. No name, no age, no dog.
// Expected: error CS7036: There is no argument given that corresponds to the required parameter 'name' of 'Dog.Dog(string, int)'

Dog mystery = new Dog();

public class Dog
{
    public Dog(string name, int age)
    {
        Name = name;
        Age = age;
    }

    public string Name { get; }
    public int Age { get; }
}
