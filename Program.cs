using System;
namespace PokemonBattleSimulator;

public class Program
{
    public static void Main(string[] args)
    {
        bool isRunning = true;
        // Main loop to run the Pokemon Battle Simulator
        while (isRunning)
        {
            // Clear the console for a fresh start
            Console.Clear();
            // Create a new instance of the Charmander class
            Console.WriteLine("Welkom to the Pokemon Battle Simulator!");
            Console.WriteLine();

            // Create a new instance of the Trainer class for trainer 1
            Console.Write("Enter a name for trainer 1:");
            String trainer1 = Console.ReadLine();
            Trainer name1 = new Trainer(trainer1);

            // Create a new instance of the Trainer class for trainer 2
            Console.Write("Enter a name for trainer 2:");
            String trainer2 = Console.ReadLine();
            Trainer name2 = new Trainer(trainer2);

            // Start the battle simulation
            Console.WriteLine("Battle begins!");

            // Loop through 6 rounds of the battle simulation
            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"Round {i + 1}:");

                name1.ThrowPokeBall(i);
                Console.WriteLine();

                name2.ThrowPokeBall(i);
                Console.WriteLine();

                name1.ReturnPokemon(i);
                name2.ReturnPokemon(i);

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
            // End of the battle simulation
            Console.WriteLine("all 6 Pokemon have been used!");
            // Ask the user if they want to play again
            Console.Write("Do you want to play again? (y/n):");
            string playAgain = Console.ReadLine();
            if (playAgain.ToLower() != "y")
            {
                isRunning = false;
            }
        }
    }
}