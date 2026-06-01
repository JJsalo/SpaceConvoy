using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    
 
    
    public class GamePlayScreen : Screen
    {
        //Fields


        protected static int origRow;
        protected static int origCol;
        
        //Properties
        public string Title {  get; set; }
        public List<string> OptionList { get; set; } = new List<string> {"Increase Speed", "Decrease Speed", "Access Build List", "Next Turn"};


       public override void DisplayBanner()
        {
            string topBanner = "+===========================================+";
            Console.WriteLine(topBanner);
            Console.WriteLine($"|           Console Command Center          |");
            Console.WriteLine($"|  {GameWorld.PlayerName}'s Console         |");  //Need better solution for this
            Console.WriteLine($"+===========================================+");

        }

        public void DisplayOptions()
        {
            for (int i = 0; i < this.OptionList.Count; i++)
            {
                Console.WriteLine($"|{i+1}:{this.OptionList[i]}");
            }
        }

        public void SelectOption()
        {

        }

        //protected static void WriteAt(string s, int x, int y)
        //{
        //    try
        //    {
        //        Console.SetCursorPosition(origCol + x, origRow + y);
        //        Console.Write(s);
        //    }
        //    catch (ArgumentOutOfRangeException e)
        //    {
        //        Console.Clear();
        //        Console.WriteLine(e.Message);
        //    }
        //}
        //public void DrawScreen()
        //{
        //    Console.Clear();
        //    origRow = Console.CursorTop;
        //    origCol = Console.CursorLeft;

        //    // Draw the left side of a 5x5 rectangle, from top to bottom.
        //    WriteAt("+", 0, 0);
        //    WriteAt("|", 0, 1);
        //    WriteAt("|", 0, 2);
        //    WriteAt("|", 0, 3);
        //    WriteAt("+", 0, 4);

        //    // Draw the bottom side, from left to right.
        //    WriteAt("-", 1, 4); // shortcut: WriteAt("---", 1, 4)
        //    WriteAt("-", 2, 4); // ...
        //    WriteAt("-", 3, 4); // ...
        //    WriteAt("+", 4, 4);

        //    // Draw the right side, from bottom to top.
        //    WriteAt("|", 4, 3);
        //    WriteAt("|", 4, 2);
        //    WriteAt("|", 4, 1);
        //    WriteAt("+", 4, 0);

        //    // Draw the top side, from right to left.
        //    WriteAt("-", 3, 0); // shortcut: WriteAt("---", 1, 0)
        //    WriteAt("-", 2, 0); // ...
        //    WriteAt("-", 1, 0); // ...
        //                        //
        //    WriteAt("All done!", 0, 6);
        //    Console.WriteLine();
        //}

        //public void selectOption()
        //{
        //    Console.ReadLine();
        //}
    }
}
    

