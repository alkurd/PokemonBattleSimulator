using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonBattleSimulator
{
    // Charmander class represents a Pokemon with a nickname, strength, and weakness
    public class Charmander
    {
        // Properties of the Charmander class
        public string Nickname { get; set; }
        public String Strength { get; set; }
        public String Weakness { get; set; }

        // Constructor to initialize a new instance of the Charmander class with a given nickname
        public Charmander(String petName)
        {
            Nickname = petName;
            Strength = "Fire";
            Weakness = "Water";
        }
        // Method to display the battle cry of the Charmander
        public void BattleCry(String petName)
        {
            Console.WriteLine($"{petName}!");
        }

    }
}
