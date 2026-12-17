// Step 12: Interfaces. Claim IPet and you owe a Play() method.
// Expected: error CS0535: 'Dog' does not implement interface member 'IPet.Play()'

var dog = new Dog();

public interface IPet
{
    void Play();
}

public class Dog : IPet
{
    // no Play() here. the compiler notices.
}
