// Lab 05: Objects. Three real dogs from one blueprint.
var pickles = new Dog();
pickles.Name = "Pickles";
pickles.Age = 3;
pickles.IsHungry = true;

var waffles = new Dog();
waffles.Name = "Waffles";
waffles.Age = 5;                     // we never set IsHungry for Waffles

var sirBarkalot = new Dog();
sirBarkalot.Name = "SirBarkalot";
sirBarkalot.Age = 1;
sirBarkalot.IsHungry = true;

Console.WriteLine($"{pickles.Name} is {pickles.Age}. Hungry? {pickles.IsHungry}");
Console.WriteLine($"{waffles.Name} is {waffles.Age}. Hungry? {waffles.IsHungry}");
Console.WriteLine($"{sirBarkalot.Name} is {sirBarkalot.Age}. Hungry? {sirBarkalot.IsHungry}");
Console.WriteLine();

Console.WriteLine(DogArt.Render(pickles, "Hi! I'm a real object now."));
