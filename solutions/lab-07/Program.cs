// Lab 07: Properties.
var pickles = new Dog();
pickles.Name = "Pickles";
pickles.Age = 3;
Console.WriteLine($"Name set to: {pickles.Name}");

try
{
    pickles.Name = "   ";             // a blank name. The bouncer should refuse.
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Bouncer says: {ex.Message}");
}

Console.WriteLine($"Her name is still: {pickles.Name}");
