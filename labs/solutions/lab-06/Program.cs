// Lab 06: Methods.
var pickles = new Dog();
pickles.Name = "Pickles";
pickles.Age = 3;

pickles.Walk(20);                            // 6.1: a method with input

int years = pickles.GetDogYears();           // 6.2: a method with a return value
Console.WriteLine($"{pickles.Name} is {years} in dog years.");
Console.WriteLine();

Console.WriteLine(DogArt.Render(pickles, "Walks make me hungry."));
Console.WriteLine();

pickles.Feed();                              // 6.3: void, but the dog changes
Console.WriteLine(DogArt.Render(pickles, "Fed! Look at my face."));
