using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PokemonBattleSimulator
{
    public sealed class PokeBalls
    {
        // Properties of the PokeBalls class
        // hier gerbuikt de PokeBalls class een Charmander object als inhoud
        public Pokemon Content { get;  private set;}


        
        public bool isOpen { get; private set; }
        // Constructor to initialize a new instance of the PokeBalls class with a Charmander object as content

        public PokeBalls()
        {
            Content = new Charmander("Charmander");
            isOpen = false;
        }

        // Method to open the PokeBall and release the Charmander
        public void OpenPokeBall()
        
        {
            isOpen = true;
            // Console.WriteLine("PokeBall is thrown and opened!");
            ;
            if (Content != null)
            {
                // gebruik de BattleCry methode van de Charmander class (Composition gebruik)
                Content.BattleCry(Content.Nickname);
            }
            else
            {
                Console.WriteLine("Error: No Pokemon inside the PokeBall.");
            }
        }

        // Method to close the PokeBall and return the Charmander
        public void ClosePokeBall()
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
