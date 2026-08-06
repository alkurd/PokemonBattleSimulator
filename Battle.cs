using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PokemonBattleSimulator
{
    public class Battle
    {
        public Trainer trainer1 { get; private set; }
        public Trainer trainer2 { get; private set; }

        public Battle(Trainer trainer1, Trainer trainer2)
        {
            this.trainer1 = trainer1;
            this.trainer2 = trainer2;
        }
        public int StartBattle()
        {
            int playdRounds = 0;
            int trainer1Score = 0;
            int trainer2Score = 0;

            Console.WriteLine("###########################################");
            Console.WriteLine($"          Battle begins {trainer1.TrainerName} vs {trainer2.TrainerName}");
            Console.WriteLine("###########################################");
            for (int i = 0; i < 6; i++)
            {
                playdRounds++;
                Console.WriteLine($"Round {playdRounds}");

                PokeBalls ball1 = trainer1.ThrowRandomPokeBall();
                PokeBalls ball2 = trainer2.ThrowRandomPokeBall();

                Console.WriteLine($" {trainer1.TrainerName} throws {ball1.GetType().Name}!");
                Console.WriteLine($" {trainer2.TrainerName} throws {ball2.GetType().Name}!");

                int result = ComparePokemon(ball1.Content, ball2.Content);
                if (result == 1)
                {
                    trainer1Score++;
                    Console.WriteLine($"{trainer1.TrainerName} wins this round!");
                }
                else if (result == -1)
                {
                    trainer2Score++;
                    Console.WriteLine($"{trainer2.TrainerName} wins this round!");
                }
                else if (result == 0)
                {
                    Console.WriteLine("It's a tie!");
                }

                ball1.ClosePokeBall();
                ball2.ClosePokeBall();

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.WriteLine();

                ShowFinalScore(trainer1Score, trainer2Score);
            }
            return playdRounds;
        }
        public int ComparePokemon(Pokemon ball1, Pokemon ball2)
        {
            if (ball1.GetType() == ball2.GetType())
            {
                return 0;
            }

            if (ball1 is Squirtle && ball2 is Bulbasaur || ball1 is Charmander && ball2 is Squirtle || ball1 is Bulbasaur && ball2 is Charmander)
            {
                return -1;
            }

            if (ball1 is Bulbasaur && ball2 is Squirtle || ball1 is Squirtle && ball2 is Charmander || ball1 is Charmander && ball2 is Bulbasaur)
            {
                return 1;
            }

            return 0;
        }
        public void ShowFinalScore(int trainer1Score, int trainer2Score)
        {
            Console.WriteLine("Final Score:");
            Console.WriteLine($"{trainer1.TrainerName}: {trainer1Score}");
            Console.WriteLine($"{trainer2.TrainerName}: {trainer2Score}");
            if (trainer1Score > trainer2Score)
            {
                Console.WriteLine($"{trainer1.TrainerName} wins the battle!");
            }
            else if (trainer2Score > trainer1Score)
            {
                Console.WriteLine($"{trainer2.TrainerName} wins the battle!");
            }
            else
            {
                Console.WriteLine("The battle ends in a tie!");
            }

        }
    }
}
