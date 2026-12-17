// Lab 09: Encapsulation.
var pickles = new Dog("Pickles", 3);

Console.WriteLine($"Energy at the start:  [{pickles.EnergyBar}]");
pickles.Walk(30);
Console.WriteLine($"After the walk:       [{pickles.EnergyBar}]");
pickles.Eat();
Console.WriteLine($"After a snack:        [{pickles.EnergyBar}]");
pickles.Feed();
Console.WriteLine($"After dinner:         [{pickles.EnergyBar}]");
