using System;
// [Opschoning: Ongebruikte namespaces uitgecommentarieerd]
// using System.Collections.Generic;
// using System.Security.Cryptography.X509Certificates;
// using System.Text;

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
            int playedRounds = 0;
            int trainer1Score = 0;
            int trainer2Score = 0;

            int roundWinner = 0;
            PokeBalls activeBall1 = null;
            PokeBalls activeBall2 = null;

            Console.WriteLine("###########################################");
            Console.WriteLine($"          Battle begins {trainer1.TrainerName} vs {trainer2.TrainerName}");
            Console.WriteLine("###########################################");

            for (int i = 0; i < 6; i++)
            {
                playedRounds++;
                Console.WriteLine($"Round {playedRounds}");

                // Trainer 1
                if (activeBall1 == null)
                {
                    Console.WriteLine($"{trainer1.TrainerName} throws: PokeBall is thrown and opened! ");
                    activeBall1 = trainer1.ThrowRandomPokeBall();
                }
                else
                {
                    Console.WriteLine($"{trainer1.TrainerName}'s {activeBall1.Content.Nickname} stays in the arena!");
                }

                // Trainer 2
                if (activeBall2 == null)
                {
                    Console.WriteLine($"{trainer2.TrainerName} throws: PokeBall is thrown and opened! ");
                    activeBall2 = trainer2.ThrowRandomPokeBall();
                }
                else
                {
                    Console.WriteLine($"{trainer2.TrainerName}'s {activeBall2.Content.Nickname} stays in the arena!");
                }

                Console.WriteLine();

                int result = ComparePokemon(activeBall1.Content, activeBall2.Content);
                if (result == 1)
                {
                    trainer1Score++;
                    Console.WriteLine($"{trainer1.TrainerName} wins this round with his {activeBall1.Content.Nickname}!");
                    activeBall2.ClosePokeBall();
                    activeBall2 = null;
                    roundWinner = 1;
                }
                else if (result == -1)
                {
                    trainer2Score++;
                    Console.WriteLine($"{trainer2.TrainerName} wins this round with his {activeBall2.Content.Nickname}!");
                    activeBall1.ClosePokeBall();
                    activeBall1 = null;
                    roundWinner = -1;
                }
                else if (result == 0)
                {
                    if (roundWinner == 1)
                    {
                        Console.WriteLine($"{trainer1.TrainerName}'s {activeBall1.Content.Nickname} returns after the draw!");
                        activeBall1.ClosePokeBall();
                        activeBall1 = null;
                    }
                    else if (roundWinner == -1)
                    {
                        Console.WriteLine($"{trainer2.TrainerName}'s {activeBall2.Content.Nickname} returns after the draw!");
                        activeBall2.ClosePokeBall();
                        activeBall2 = null;
                    }
                    else
                    {
                        Console.WriteLine("Both Pokemon return to their Pokeballs!");
                        activeBall1.ClosePokeBall();
                        activeBall2.ClosePokeBall();
                        activeBall1 = null;
                        activeBall2 = null;
                    }
                    roundWinner = 0;
                }

                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
                Console.WriteLine();
            }

            ShowFinalScore(trainer1Score, trainer2Score);
            return playedRounds;
        }

        public int ComparePokemon(Pokemon ball1, Pokemon ball2)
        {
            if (ball1.GetType() == ball2.GetType()) { return 0; }

            if
            (ball1 is Squirtle && ball2 is Bulbasaur ||
            ball1 is Charmander && ball2 is Squirtle ||
            ball1 is Bulbasaur && ball2 is Charmander) { return -1; }

            if
            (ball1 is Bulbasaur && ball2 is Squirtle ||
            ball1 is Squirtle && ball2 is Charmander ||
            ball1 is Charmander && ball2 is Bulbasaur) { return 1; }

            return 0;
        }

        public void ShowFinalScore(int trainer1Score, int trainer2Score)
        {
            Console.WriteLine("############## Final Score ##############");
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