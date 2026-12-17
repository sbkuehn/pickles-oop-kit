// Lab 08: Constructors.
var pickles = new Dog("Pickles", 3);     // papers in hand
var waffles = new Dog("Waffles", 5);

Console.WriteLine($"{waffles.Name} is {waffles.Age}. Hungry by default? {waffles.IsHungry}");
Console.WriteLine();
Console.WriteLine(DogArt.Render(pickles, "Born with papers."));
