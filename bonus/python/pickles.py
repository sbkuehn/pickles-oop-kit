"""Pickles in Python: the same dog, the same ideas, a different accent.

Usage:
    python3 pickles.py                 # Pickles says hello
    python3 pickles.py bark
    python3 pickles.py feed
    python3 pickles.py say "hello from Python"
"""

import sys
import textwrap


class Animal:
    """Parent class. Every animal can breathe and speak."""

    def __init__(self, name: str):
        self.name = name  # goes through the property bouncer below

    @property
    def name(self) -> str:
        return self._name

    @name.setter
    def name(self, value: str) -> None:
        if not value or not value.strip() or len(value) > 30:
            raise ValueError("Every good dog needs a real name (1 to 30 characters).")
        self._name = value.strip()

    def breathe(self) -> None:
        print(f"{self.name} breathes in... and out.")

    def speak(self) -> None:  # kids override this one
        print("Generic sound")


class Dog(Animal):
    """Inherits from Animal, then adds dog things."""

    def __init__(self, name: str, age: int):  # constructor
        super().__init__(name)
        self.age = age
        self.is_hungry = True
        self._energy = 4  # leading underscore: "please don't touch" (Python's polite version of private)

    def get_dog_years(self) -> int:  # returns a value
        return self.age * 7

    def feed(self) -> None:  # "-> None" is Python's void
        self.is_hungry = False
        self._energy = min(10, self._energy + 3)

    def speak(self) -> None:  # polymorphism: same call, dog answer
        print(render(self, "Woof"))


class Cat(Animal):
    def speak(self) -> None:  # same call, cat answer
        print(bubble("Meow. (This is judgment.)"))
        print("     \\")
        print("      \\   /\\_/\\")
        print("          ( -.- )")
        print(f"           > ^ <   {self.name}")


def bubble(message: str, width: int = 38) -> str:
    lines = textwrap.wrap(message, width) or [""]
    w = max(len(line) for line in lines)
    out = ["  " + "_" * (w + 2)]
    if len(lines) == 1:
        out.append(f" < {lines[0].ljust(w)} >")
    else:
        for i, line in enumerate(lines):
            left, right = ("/", "\\") if i == 0 else ("\\", "/") if i == len(lines) - 1 else ("|", "|")
            out.append(f" {left} {line.ljust(w)} {right}")
    out.append("  " + "-" * (w + 2))
    return "\n".join(out)


def render(dog: Dog, message: str = "") -> str:
    eyes = "o    o" if dog.is_hungry else "^    ^"
    mouth = "   ()   " if dog.is_hungry else "  \\__/  "
    pad = " " * 8
    art = [
        "   __         __",
        "  /  \\_______/  \\",
        "  \\__/       \\__/",
        f"    |  {eyes}  |",
        "    |   (__)   |",
        f"     \\{mouth}/",
        "      \\______/",
        f"     __|[{dog.name[0].upper()}] |__",
        "    /          \\",
        "   |  |      |  |",
        "   |__|______|__|",
        "     (__)  (__)",
    ]
    lines = []
    if message:
        lines += [bubble(message), "      \\", "       \\"]
    lines += [pad + a for a in art]
    energy = ("#" * dog._energy).ljust(10, ".")
    lines.append(pad + f"{dog.name} | age {dog.age} | hungry: {dog.is_hungry} | energy [{energy}]")
    return "\n".join(lines)


def main(argv: list[str]) -> int:
    pickles = Dog("Pickles", 3)
    command = argv[0] if argv else "hello"

    if command == "hello":
        print(render(pickles, "Hi from Python! Same dog, different accent."))
    elif command == "bark":
        print(render(pickles, "Woof!"))
    elif command == "feed":
        pickles.feed()
        print(render(pickles, "Best. Human. Ever."))
    elif command == "say":
        print(render(pickles, " ".join(argv[1:]) or "Woof?"))
    elif command == "zoo":
        for animal in (pickles, Cat("Mochi")):  # one loop, two answers
            animal.speak()
            print()
    else:
        print(f'Pickles doesn\'t know the trick "{command}" yet. Try: bark, feed, say, zoo')
        return 1
    return 0


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
