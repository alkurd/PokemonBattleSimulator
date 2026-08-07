	# PokemonBattleSimulator

# Cheatsheet P1

### Why use an OOP language?
An Object-Oriented Programming language helps organize code into small, logical parts called classes. Instead of writing long scripts, OOP groups data and functions together into real-world entities. This makes the code cleaner, reusable, and much easier to debug. It also allows developers to collaborate without breaking each other's code.

### Difference between a class and an object?
A class is a blueprint that defines data and behaviors. An object is a real instance created from that blueprint using the `new` keyword. We pass initial values using a constructor. Properties with `{ get; set; }` can be modified later, while properties with `{ get; }` remain fixed.

*Example:* `Charmander` is the class blueprint, while `myCharmander` named "Fireball" is the real object.

# Cheatsheet P2
###What is Composition?
Composition is a way of working in OOP where you build a bigger object using smaller objects. It represents a "has-a" relationship between objects in memory.
Why do you use Composition?
•	Reason 1: It allows for code reuse because I don't have to rewrite the logic of Charmander inside Pokeball or Trainer.
•	Reason 2: It models real-world relationships: some objects need other objects to function properly (like a car needing an engine, or a Pokeball holding a Pokemon).
How do you use Composition inside your code?
In my code, I use a top-down relationship:
•	A Trainer HAS a belt containing Pokeballs (List<PokeBalls>).
•	A Pokeball HAS a Charmander inside of it (Content).
When building the code, I worked in reverse (bottom-up):
1.	First, I created Charmander.cs.
2.	Second, I created PokeBalls.cs.
3.	Finally, I created Trainer.cs.

# Cheatsheet P3
What is Inheritance?
Inheritance is a mechanism in OOP that allows a class to acquire the properties and methods of another class.
The class that inherits is called the child class or derived class, while the class being inherited from is called the parent class or base class.
Why do you use Inheritance?
a. It promotes code reusability by allowing the child class to use the existing code of the parent class.
b. It establishes a hierarchical relationship between classes, making it easier to understand and maintain the code.
How do we use inheritance in our code?
a. We create a base class called `Pokemon` that contains common properties and methods shared by all Pokemon.
b. We create child classes for specific Pokemon types (e.g., `Charmander`, `Squirtle`, `Bulbasaur`) that inherit from the `Pokemon` base class.
c. The child classes can override or extend the functionality of the base class as needed, allowing for specialized behavior.

# Cheatsheet P4
What are static variables and methods?
Static Variable: A single variable shared across all instances of a class.
Static Method: A function you can call directly on the class without creating an object.

Why do we use static variables and methods?
We use static when a variable or method belongs to the class itself, not to a specific object.

Because you don't need to use new to create an object first, you just call it directly using the class name (like Arena.totalBattles or Arena.ShowScoreBoard()).

How do we use static variables and methods in our code?
In my code, I used static in the Arena class like this:
Declared them: I added static to variables and a method in Arena.cs:
public static int totalBattles;
public static void ShowScoreBoard()
Used them: In Program.cs, I called the method directly using the class name without creating a new object:
Arena.ShowScoreBoard();

# Cheatsheet P5
Wat is encapsulation?
Encapsulation hides a class's internal data from the outside, allowing changes only through controlled rules within the class
Why do we use encapsulation?
In the programming world, we protect the code from itself. Without encapsulation, it would be possible to change the code from anywhere. For example, using trainer.pokeBelt.Add(), a developer would be able to make it 10 instead of the wanted or fixed amount.
How do we use encapsulation in our code?
Data Protection: private fields and private set (e.g., Nickname, pokeBelt) allow outside code to read data, but prevent unauthorized changes.
Enforcing Rules: Methods like AddPokeballToTheBelt() validate game logic internally (e.g., maximum of 6 Pokéballs) before updating data.
Locking Down Classes: sealed class PokeBalls prevents class behavior from being altered through inheritance.
