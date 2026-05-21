using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public static class UIDisplay //Display now comes from specific instances
    {
        //methods
        public static void DisplayStartMenu()
        {
            Console.WriteLine($"+===========================================+");
            Console.WriteLine($"|           Console Command Center          |");
            Console.WriteLine($"|                 Start Menu                |");
            Console.WriteLine($"+===========================================+");
            Console.WriteLine($"|1) Start New Game                          |");
            Console.WriteLine($"|2) Load Game                               |");
            Console.WriteLine($"|3) Quit Game                               |");
            Console.WriteLine($"+===========================================+");
        }

        public static void DisplayNewGameMenu()
        {
            Console.WriteLine($"+===========================================+");
            Console.WriteLine($"|           Console Command Center          |");
            Console.WriteLine($"|                   New Game                |");
            Console.WriteLine($"+===========================================+");
            Console.WriteLine($"|Enter Player Name:                         |");
            Console.WriteLine($"|Enter Gameworld Name:                      |");
            Console.WriteLine($"+===========================================+");
        }
    }
}
