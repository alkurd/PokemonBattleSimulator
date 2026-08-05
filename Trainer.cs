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
            TrainerName = name;
            pokeBelt = new List<PokeBalls>();
            for (int i = 0; i < 6; i++)
            {
                Charmander charmander = new Charmander($"Charmander {i + 1}");
                PokeBalls pokeball = new PokeBalls();
                pokeball.Content = charmander;
                AddPokeball(pokeball);
            }
        }

        public void AddPokeball(PokeBalls pokeball)
        {
            pokeBelt.Add(pokeball);
            if (pokeBelt.Count > 6)
            {
                throw new InvalidOperationException("Cannot add more than 6 Pokeballs to the trainer's belt.");
            }

        }
        
        public void ThrowPokeBall(int index)
        {
            if (index < 0 || index >= pokeBelt.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 0 and 5.");
            }
            Console.WriteLine($"{TrainerName} throws Pokeball {index + 1}:");
            pokeBelt[index].OpenPokeBall();
        }

        public void ReturnPokemon(int index)
        {
            if (index < 0 || index >= pokeBelt.Count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index must be between 0 and 5.");
            }
            Console.WriteLine($"{TrainerName} returns Pokeball {index + 1}:");
            pokeBelt[index].ClosePokeBall();
        }
    }
}
