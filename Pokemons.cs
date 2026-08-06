using System;
using System.Collections.Generic;
using System.Text;
using PokemonBattleSimulator;

namespace PokemonBattleSimulator
{
    // Abstract class representing a Pokemon
    // Een abstracte class is een blauwedruk voor andere classen, je kan geen objecte van maken
    public abstract class Pokemon
    {
        // Properties of the Charmander class
        public string Nickname { get; private set; }
        public Elemant Strength { get; private set; }
        public Elemant Weakness { get; private set; }
        public enum Elemant
        {
            Fire,Water,leaf
        }

        // een super constructor die de properties van de Pokemon class initialiseerd
        public Pokemon(String petName, Elemant strength, Elemant weakness)
        {
            Nickname = petName;
            Strength = strength;
            Weakness = weakness;
        }
        // methode die de BattleCry van de Pokemon class definieert, maar niet implementeert. Dit moet worden gedaan in de afgeleide kinder classen 
        public abstract void BattleCry(String nickname);
        

    }
    // Charmander class that inherits from the Pokemon class
    public class Charmander : Pokemon
    {
        // Constructor to initialize a new instance of the Charmander class with a nickname
        public Charmander(string nickname) : base(nickname, Elemant.Fire, Elemant.Water)
        {
        }
        // Override the BattleCry method to provide a specific implementation for Charmander
        public override void BattleCry(String nickname)
        {
            Console.WriteLine($"{nickname}");
        }
    }


    public class Squirtle : Pokemon
    {
        public Squirtle(string nickname) : base(nickname, Elemant.Water, Elemant.leaf)
        {
        }
        public override void BattleCry(String nickname)
        {
            Console.WriteLine($"{nickname}");
        }
    }

    public class Bulbasaur : Pokemon
    {
        public Bulbasaur(string nickname) : base(nickname, Elemant.leaf, Elemant.Fire)
        {
        }
        public override void BattleCry(String nickname)
        {
            Console.WriteLine($"{nickname}");
        }

    }
}

