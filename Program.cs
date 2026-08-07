using System;
namespace PokemonBattleSimulator;

public class Program
{
    public static void Main(string[] args)
    {
        bool isRunning = true;
        Arena arena = new Arena();

        // Main loop to run the Pokemon Battle Simulator
        while (isRunning)
        {
            // Clear the console for a fresh start
            Console.Clear();
            // Create a new instance of the Charmander class
            Console.WriteLine("Welkom to the Pokemon Battle Simulator!");
            Console.WriteLine();

            Console.Write("Enter the name for trainer 1:");
            String name1 = Console.ReadLine() ??  "Ash";
            Trainer trainer1 = new Trainer(name1) ;
            Console.WriteLine();

            Console.Write("Enter the name for trainer 2:");
            String name2 = Console.ReadLine() ?? "Gray";
            Trainer trainer2 = new Trainer(name2);
            Console.WriteLine();

            arena.StartBattle(trainer1, trainer2);
            Arena.ShowScoreBoard();

            Console.WriteLine();
            Console.WriteLine("Do you want to fight another battle in the arena? (y/n):");
            String playAgina = Console.ReadLine();
            if (!playAgina.Equals("y", StringComparison.CurrentCultureIgnoreCase))
            {
                isRunning = false;
            }
#pragma warning restore CS8602 // Dereference of a possibly null reference.
            Console.WriteLine("\nThanks for playing in the Pokemon Arena!");

        }
    }
}



//    // Create a new instance of the Trainer class for trainer 1
//    Console.Write("Enter a name for trainer 1:");
//    String trainer1 = Console.ReadLine();
//    Trainer name1 = new Trainer(trainer1);

//    // Create a new instance of the Trainer class for trainer 2
//    Console.Write("Enter a name for trainer 2:");
//    String trainer2 = Console.ReadLine();
//    Trainer name2 = new Trainer(trainer2);

//    // Start the battle simulation
//    Console.WriteLine("Battle begins!");

//    // Loop through 6 rounds of the battle simulation
//    for (int i = 0; i < 6; i++)
//    {
//        Console.WriteLine($"Round {i + 1}:");

//        PokeBalls pokeball1 = name1.ThrowRandomPokeBall();
//        PokeBalls pokeball2 = name2.ThrowRandomPokeBall();

//        Pokemon p1 = pokeball1.Content;
//        Pokemon p2 = pokeball2.Content;
//        Console.WriteLine($"Trainer {name1.TrainerName} throws a  ({p1.GetType().Name})");
//        Console.WriteLine();

//        Console.WriteLine($"Trainer {name2.TrainerName} throws a  ({p2.GetType().Name})");
//        Console.WriteLine();

//        name1.ReturnPokemon(0);
//        name2.ReturnPokemon(0);

//        Console.WriteLine("\nPress any key to continue...");
//        Console.ReadKey();
//    }
//    // End of the battle simulation
//    Console.WriteLine("all 6 Pokemon have been used!");
//    // Ask the user if they want to play again
//    Console.Write("Do you want to play again? (y/n):");
//    string playAgain = Console.ReadLine();
//    if (playAgain.ToLower() != "y")
//    {
//        isRunning = false;
//    }