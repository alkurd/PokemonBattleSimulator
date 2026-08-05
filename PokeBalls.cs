using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PokemonBattleSimulator
{
    public class PokeBalls
    {
        public Charmander Content { get; set; }
        public bool isOpen { get; private set; }

        public PokeBalls()
        {
            Content = new Charmander("Charmander");
            isOpen = false;
        }

        public void ThrowPokeBall()
        {
            isOpen = true;
            Console.WriteLine("PokeBall is thrown and opened!");
            ;
            if (Content != null)
            {
                Content.BattleCry(Content.Nickname);
            }
            else
            {
                Console.WriteLine("Error: No Pokemon inside the PokeBall.");
            }
        }
        public void ReturnPokemon()
        {
            if (isOpen)
            {
                isOpen = false;
                Console.WriteLine($"{Content.Nickname} has returned to the PokeBall.");
            }
            else
            {
                Console.WriteLine("Error: PokeBall is not open.");
            }
        }
    }
}
