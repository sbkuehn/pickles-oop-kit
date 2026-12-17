using PicklesLab.Animals;

namespace PicklesLab;

// Walks through every step of the blog post, in order, with Pickles doing the demos.
public static class Tour
{
    public static void Run(Dog dog, bool pause)
    {
        Step(1, "Types (boxes with trust issues)", pause, () =>
        {
            string name = dog.Name;
            int age = dog.Age;
            bool isHungry = dog.IsHungry;
            double weightKg = 11.4;
            Console.WriteLine($"string name     = \"{name}\"");
            Console.WriteLine($"int age         = {age}");
            Console.WriteLine($"bool isHungry   = {isHungry.ToString().ToLowerInvariant()}");
            Console.WriteLine($"double weightKg = {weightKg}");
            Console.WriteLine("Each value sits in a box that only accepts its own type.");
            Console.WriteLine("Try `int nope = \"Pickles\";` and the compiler says CS0029 before anything runs.");
        });

        Step(2, "Access modifiers (badges, but for code)", pause, () =>
        {
            Console.WriteLine($"dog.Name is public, so reading the name works: {dog.Name}");
            Console.WriteLine("dog.energy is private. Outside code gets CS0122 and a closed door.");
            Console.WriteLine($"The public EnergyBar property is the window in: [{dog.EnergyBar}]");
        });

        Step(3, "Return types, including the loud silence of void", pause, () =>
        {
            int years = dog.GetDogYears();
            Console.WriteLine($"GetDogYears() returned {years}. A value you can store and use.");
            Console.WriteLine("Bark() is void. Watch the method do the thing and hand nothing back.");
            dog.Bark();
        });

        Step(4, "Classes (blueprints, not buildings)", pause, () =>
        {
            Console.WriteLine("The Dog class lives in src/PicklesLab/Animals/Dog.cs.");
            Console.WriteLine("The class describes data (Name, Age, IsHungry) and behavior (Bark, Walk, Feed).");
            Console.WriteLine("On its own, the class never barks. Only objects bark.");
        });

        Step(5, "Objects (the blueprint, now with consequences)", pause, () =>
        {
            var waffles = new Dog("Waffles", 5);
            var sirBarkalot = new Dog("SirBarkalot", 1);
            waffles.Feed();
            Console.WriteLine("Three objects from one blueprint, each with its own data:");
            foreach (var d in new[] { dog, waffles, sirBarkalot })
            {
                Console.WriteLine($"  {d.Name,-12} age {d.Age}  hungry: {d.IsHungry,-5}  energy [{d.EnergyBar}]");
            }
            Console.WriteLine("Feeding Waffles changed nothing about Pickles. Separate objects, separate data.");
        });

        Step(6, "Methods (things the dog can do)", pause, () =>
        {
            Console.WriteLine("6.1 input:  dog.Walk(20)");
            dog.Walk(20);
            Console.WriteLine($"6.2 return: dog.GetDogYears() => {dog.GetDogYears()}");
            Console.WriteLine($"6.3 void that changes state: before Feed(), IsHungry = {dog.IsHungry}");
            dog.Feed();
            Console.WriteLine($"                             after Feed(),  IsHungry = {dog.IsHungry}");
            dog.Bark();
        });

        Step(7, "Properties (data with a bouncer)", pause, () =>
        {
            try
            {
                dog.Name = "   ";
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Tried to rename her to a blank string. Bouncer says: {ex.Message}");
            }
            Console.WriteLine($"Her name is still {dog.Name}.");
        });

        Step(8, "Constructors (no object gets born without papers)", pause, () =>
        {
            var pup = new Dog("Biscuit", 0);
            Console.WriteLine($"new Dog(\"Biscuit\", 0) => {pup.Name}, age {pup.Age}, hungry: {pup.IsHungry} (the default)");
            Console.WriteLine("new Dog() with no papers won't compile: CS7036.");
        });

        Step(9, "Encapsulation (hands off the internals)", pause, () =>
        {
            Console.WriteLine($"Energy before a snack: [{dog.EnergyBar}]");
            dog.Eat();
            Console.WriteLine($"Energy after Eat():    [{dog.EnergyBar}]");
            Console.WriteLine("The only way in is the front door. dog.energy = -100 gets CS0122.");
        });

        Step(10, "Inheritance (standing on a bigger class's shoulders)", pause, () =>
        {
            dog.Breathe();
        });

        Step(11, "Polymorphism (same command, different chaos)", pause, () =>
        {
            Animal[] crew = { dog, new Cat("Mochi") };
            foreach (Animal animal in crew)
            {
                animal.Speak();
                Console.WriteLine();
            }
            Console.WriteLine("One loop, one Speak() call, two very different answers.");
        });

        Step(12, "Interfaces (contracts you can't half deliver)", pause, () =>
        {
            IPet pet = dog;
            IGuardDog guard = dog;
            pet.Play();
            guard.AlertOnMailCarrier();
            Console.WriteLine("One parent class, two signed contracts.");
        });

        Step(13, "Abstraction (no need to watch the sausage get made)", pause, () =>
        {
            Pet p = new Puppy();
            p.Speak();
            p.Nap();
            Console.WriteLine("`new Pet()` won't compile (CS0144). Abstract blueprints have to be finished first.");
        });

        Console.WriteLine();
        Console.WriteLine("That's the whole tour. Pickles would like a treat now.");
    }

    private static void Step(int number, string title, bool pause, Action demo)
    {
        Console.WriteLine();
        Ui.Header($"Step {number}: {title}");
        demo();
        if (pause && !Console.IsInputRedirected)
        {
            Console.Write("\n(press Enter for the next step) ");
            Console.ReadLine();
        }
    }
}
