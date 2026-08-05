using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonBattleSimulator
{
    public class Trainer
    {
        public string TrainerName { get; set; }
        List<PokeBalls> pokeBelt;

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
                AddPokeball(new PokeBalls { Content = new Charmander($"Charmander{i + 1}") });
                AddPokeball(new PokeBalls { Content = new Squirtle($"Squirtle{i + 1}") });
                AddPokeball(new PokeBalls { Content = new Bulbasaur($"Bulbasaur{i + 1}") });
            }
            
        }



        public void AddPokeball(PokeBalls pokeball)
        {
            // Add a new Pokeball to the trainer's belt
            pokeBelt.Add(pokeball);
            if (pokeBelt.Count > 6)
            {
                // Ensure that the trainer's belt can only hold a maximum of 6 Pokeballs
                throw new InvalidOperationException("Cannot add more than 6 Pokeballs to the trainer's belt.");
            }

        }
        
        public void ThrowPokeBall(int index)
        {
            if (index < 0 || index >= pokeBelt.Count)
            {
                // Ensure that the index is within the valid range of 0 to 5
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 0 and 5.");
            }
            // Call the OpenPokeBall method of the PokeBalls class to throw the Pokeball and release the Pokemon
            Console.WriteLine($"{TrainerName} throws Pokeball {index + 1}:");
            pokeBelt[index].OpenPokeBall();
        }

        public void ReturnPokemon(int index)
        {
            // Ensure that the index is within the valid range of 0 to 5
            if (index < 0 || index >= pokeBelt.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 0 and 5.");
            }
            // Call the ClosePokeBall method of the PokeBalls class to return the Pokemon to the Pokeball
            Console.WriteLine($"{TrainerName} returns Pokeball {index + 1}:");
            pokeBelt[index].ClosePokeBall();
        }
    }
}
