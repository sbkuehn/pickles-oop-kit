// Lab 10: Inheritance.
var pickles = new Dog("Pickles", 3);

pickles.Breathe();                   // Dog never wrote Breathe(). Animal did.
pickles.Bark();                      // Dog's own extra
Console.WriteLine($"Her name came from Animal too: {pickles.Name}");
