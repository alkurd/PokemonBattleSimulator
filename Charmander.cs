namespace PokemonBattleSimulator;
// Deze class representeert een Charmander met zijn eigenschappen en acties.
public class Charmander
{
    // properties (eigenschappen)
    public String Nickname { get; set; }
    public String Strangth { get; }
    public String Weakness { get; }

    // Constructor: Knoopt de naam, strength (Fire) en weakness (Water) vast bij aanmaak.
    public Charmander(String nickname)
    {
        Nickname = nickname;
        Strangth = "Fire";
        Weakness = "Water";
    }
    

    // Method: Voert de battle cry uit door de naam op het scherm te printen.
    public void Battlecry()
    {
        Console.WriteLine($"{Nickname}");
    }
}