using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonBattleSimulator
{
    public class Trainer
    {
        private const int MaxPokeBalls = 6;
        private readonly  List<PokeBalls> pokeBelt;
        private readonly Random random = new Random();
        public string TrainerName { get; }

        public Trainer(string name)
        {
            // porperties of the Trainer class
            TrainerName = name;
            // Composition: The Trainer class contains a list of PokeBalls
            //which in turn contain Charmander objects. This demonstrates the "has-a" relationship between the classes.
            pokeBelt = new List<PokeBalls>();
            // Add 2 of each Pokemon to the trainer's belt
            for (int i = 0; i < 2; i++)
            {
                // Add a new PokeBall with a Charmander, Squirtle, and Bulbasaur to the trainer's belt
                AddPokeballToTheBelt(new PokeBalls { Content = new Charmander($"Charmander{i + 1}") });
                AddPokeballToTheBelt(new PokeBalls { Content = new Squirtle($"Squirtle{i + 1}") });
                AddPokeballToTheBelt(new PokeBalls { Content = new Bulbasaur($"Bulbasaur{i + 1}") });
            }
            
        }

        public void AddPokeballToTheBelt(PokeBalls pokeball)
        {
            // Add a new Pokeball to the trainer's belt
            pokeBelt.Add(pokeball);
            if (pokeBelt.Count > MaxPokeBalls)
            {
                // Ensure that the trainer's belt can only hold a maximum of 6 Pokeballs
                throw new InvalidOperationException($"Cannot add more than {MaxPokeBalls} Pokeballs to the trainer's belt.");
            }

        }
        
        public PokeBalls ThrowRandomPokeBall()
        {
            if (pokeBelt.Count == 0)
            {
                // Ensure that the trainer has Pokeballs available
                throw new InvalidOperationException("No Pokeballs available to throw.");
            }
            // Call the OpenPokeBall method of the PokeBalls class to throw the Pokeball and release the Pokemon
            int randomIndex = random.Next(0, pokeBelt.Count);
            PokeBalls pokeball = GetPokeball(randomIndex);
            pokeball.OpenPokeBall();
            pokeBelt.RemoveAt(randomIndex);
            return pokeball;
        }

        public void ReturnPokemon(int index)
        {
            // Ensure that the index is within the valid range of 0 to 5
            if (index < 0 || index >= pokeBelt.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Index must be between 0 and {pokeBelt.Count -1}.");
            }
            // Call the ClosePokeBall method of the PokeBalls class to return the Pokemon to the Pokeball
            Console.WriteLine($"{TrainerName} returns Pokeball {index + 1}:");
            pokeBelt[index].ClosePokeBall();
        }

        public PokeBalls GetPokeball(int index)
        { 
            if(index >= 0 && index < pokeBelt.Count)
            {  
                return pokeBelt[index]; 
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(index), $"Index must be between 0 and {pokeBelt.Count - 1}.");
            }
        }
    }
}
