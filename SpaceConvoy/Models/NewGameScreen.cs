using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class NewGameScreen : Screen
    {
        //Fields
        private string title = "New Game";
        //private List<Action> functionList = new List<Action>(OptionOne(),);
        //Properties
        public override string Title { get { return title; } }
        public string PlayerInput { get; set; }
        public int SelectedIndex { get; set; }
        //public List<Action> FunctionList = new List<Action>();

        //Methods

        public override void DisplayBanner()
        {
            string topBanner = "+===========================================+";
            Console.WriteLine(topBanner);
            Console.WriteLine($"|           Console Command Center          |");
            Console.WriteLine($"|                 {this.Title}                 |");  //Need better solution for this
            Console.WriteLine($"+===========================================+");

        }
        public void DisplayOptions()
        {
            switch (this.SelectedIndex)
            {
                case 0:
                    Console.Clear();
                    this.DisplayBanner();
                    Console.Write($"|");
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.Write($"1) Start New Game");
                    Console.ResetColor();
                    Console.Write("                          |\n");
                    OptionTwo();
                    OptionThree();
                    break;
                case 1:
                    Console.Clear();
                    this.DisplayBanner();
                    OptionOne();
                    Console.Write($"|");
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.Write($"2) Continue Saved Game");
                    Console.ResetColor();
                    Console.Write("                     |\n");
                    OptionThree();
                    break;
                case 2:
                    Console.Clear();
                    this.DisplayBanner();
                    OptionOne();
                    OptionTwo();
                    Console.Write($"|");
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.Write($"3) Exit");
                    Console.ResetColor();
                    Console.Write("                                    |\n");
                    break;
                default:
                    break;
            }

        }

        

        public void Parse(ConsoleKeyInfo key)
        {

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    this.SelectedIndex = (this.SelectedIndex - 1 + 3) % 3;
                    break;

                case ConsoleKey.DownArrow:
                    this.SelectedIndex = (this.SelectedIndex + 1 + 3) % 3;
                    break;
                case ConsoleKey.D1:
                    this.SelectedIndex = 0;
                    break;
                case ConsoleKey.D2:
                    this.SelectedIndex = 1;
                    break;
                case ConsoleKey.D3:
                    this.SelectedIndex = 2;
                    break;
            }
        }

        public void OptionOne()
        {
            Console.Write($"|1) Player Name:");
            Console.Read();
        }
        public void OptionTwo()
        {
            Console.Write($"|2) Game World Name:                     |");
            Console.Read();
        }
        public void OptionThree()
        {
            Console.WriteLine($"|3) Start Game                                  |");
        }
        public void OptionFour()
        {
            Console.WriteLine($"|4) Return                                  |");
        }

    }
}
