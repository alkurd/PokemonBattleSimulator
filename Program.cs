using System;
namespace PokemonBattleSimulator;

public class Program
{
    public static void Main(string[] args)
    {
        bool isRunning = true;
        while (isRunning)
        {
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

            Console.WriteLine("Battle begins!");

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
            Console.WriteLine("all 6 Pokemon have been used!");
            Console.Write("Do you want to play again? (y/n):");
            string playAgain = Console.ReadLine();
            if (playAgain.ToLower() != "y")
            {
                isRunning = false;
            }
        }


        //bool isRunning = true;
        //// Loop to keep the program running until the user decides to quit
        //while (isRunning)

        //{
        //    // Call the BattleCry method 10 times
        //    for (int i = 0; i < 10; i++)
        //    {
        //        petName.BattleCry(petName.Nickname);
        //    }
        //    // Ask the user to give their Pokemon a new nickname or type 'quit' to exit
        //    Console.WriteLine("Give your pokemon a new nickname (or type 'quit' to exit:)");
        //    // Read the new nickname from the console
        //    string newNickname = Console.ReadLine();
        //    // Check if the user wants to quit or if the new nickname is empty
        //    if (string.IsNullOrEmpty(newNickname) || newNickname.ToLower() == "quit")
        //    {
        //        isRunning = false;
        //    }
        //    else 
        //    {
        //        // Update the nickname of the Charmander instance
        //        petName.Nickname = newNickname;
        //        // Call the BattleCry method 5 times with the new nickname
        //        for (int i = 0; i < 5; i++) 
        //        {
        //            petName.BattleCry(petName.Nickname);
        //        }
        //    }
        //}


    }
}