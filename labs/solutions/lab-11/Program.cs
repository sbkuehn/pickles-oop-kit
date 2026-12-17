// Lab 11: Polymorphism.
Animal[] crew = { new Dog("Pickles", 3), new Cat("Mochi") };

foreach (Animal animal in crew)
{
    animal.Speak();                  // one line of code...
    Console.WriteLine();
}
                                     // ...two very different answers
