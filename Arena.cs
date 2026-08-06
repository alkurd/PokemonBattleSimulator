using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonBattleSimulator
{
    public class Arena
    {
        public static int totalBattles = 0;
        public static int totalRounds = 0;

        public void StartBattle(Trainer t1 , Trainer t2)
        {
            Battle battle = new Battle(t1, t2);

            int playdRoundsInThisBattle = battle.StartBattle();
            totalBattles++;
            totalRounds += playdRoundsInThisBattle;
        }
        public static void ShowScoreBoard()
        {
            Console.WriteLine("######################################");
            Console.WriteLine("           Arena Scoreboard           ");
            Console.WriteLine("######################################");
            Console.WriteLine($"Total Battles Fought {totalBattles}");
            Console.WriteLine($"Total Rounds Fought {totalRounds}");
            Console.WriteLine("######################################");
        }
    }
}
