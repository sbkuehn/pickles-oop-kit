// Lab 12: Interfaces.
var pickles = new Dog("Pickles", 3);

IPet pet = pickles;                  // Pickles, seen through the IPet contract
pet.Play();

IGuardDog guard = pickles;           // the same Pickles, seen through IGuardDog
guard.AlertOnMailCarrier();
