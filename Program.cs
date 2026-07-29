namespace PokemonBattleSimulator;

// Het hoofdprogramma waarin de Pokemon Battle Simulator draait.
internal class Program
{
    private static void Main(string[] args)
    {
        // 1. The player start the game
        Console.WriteLine("Welkom to the Pokemon Battle Simulator!");

        // 2. The player gives a name to a charmander.
        Console.Write("Enter a nickname for your charmander: ");
        String roepNaam = Console.ReadLine();

        // Maak het Charmander-object aan met de gekozen naam
        Charmander myCharmander = new Charmander(roepNaam);

        // 3. The charmander dose it Battle cry for 10 time
        for(int i = 0; i < 10; i++)
        {
            myCharmander.Battlecry();
        }

        bool keeprunning  = true;
        while (keeprunning)
        {
            Console.Write("\nEnter a new name for your charmander (or type quit to exit): ");
            string inputName = Console.ReadLine();
            
            if (string.IsNullOrEmpty(inputName) || inputName.ToLower() == "quit")
            {
                keeprunning = false;
                Console.WriteLine("Thanks for playing");
            }
            else
            {
                myCharmander.Nickname = inputName;

                for(int i = 0; i < 5; i++)
                {
                    myCharmander.Battlecry();
                }
            }
        }
    }
}