// Lab 03: Return types and void.
var dog = new Dog();

int age = dog.GetAge();              // catch the int GetAge() hands back
Console.WriteLine($"{dog.Name} is {age} years old.");

dog.Bark();                          // nothing to catch. Bark() just barks.
