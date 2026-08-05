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




