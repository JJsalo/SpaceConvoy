using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Runtime.CompilerServices;
using System.Text;

namespace SpaceConvoy.Models
{
    public class MainMenuScreen : Screen
    {
        //Fields
        private string title = "Main Menu";

        private int selectedIndex = 0;
        
       
        //Properties
        public override string Title {  get { return title; } }
        public string PlayerInput { get; set; }
        public int SelectedIndex { get; set; }

        //Methods

        protected static int origRow;
        protected static int origCol;

        protected static void WriteAt(string s, int x, int y)
        {
            try
            {
                Console.SetCursorPosition(origCol + x, origRow + y);
                Console.Write(s);
            }
            catch (ArgumentOutOfRangeException e)
            {
                Console.Clear();
                Console.WriteLine(e.Message);
            }
        }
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

            }

        }

        public void Parse()
        {
            ConsoleKeyInfo key = Console.ReadKey(true);
                        
            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    this.SelectedIndex = (this.SelectedIndex - 1 + 3) % 3;
                    //Console.WriteLine(this.SelectedIndex);
                    break;
                    
                case ConsoleKey.DownArrow:
                    this.SelectedIndex = (this.SelectedIndex + 1 + 3) % 3;
                    //Console.WriteLine(this.SelectedIndex);
                    break;
                case ConsoleKey.D1:
                    this.SelectedIndex = 0;
                    //Console.WriteLine(this.SelectedIndex);
                    break;
                case ConsoleKey.D2:
                    this.SelectedIndex = 1;
                    //Console.WriteLine(this.SelectedIndex);
                    break;
                case ConsoleKey.D3:
                    this.SelectedIndex = 2;
                    //Console.WriteLine(this.SelectedIndex);
                    break;
                case ConsoleKey.Enter:
                    //Console.WriteLine("Pressed enter");
                    this.SelectOption();
                    break;

            }
        }

        public void OptionOne()
        {
            Console.WriteLine($"|1) Start New Game                          |");
        }
        public void OptionTwo()
        {
            Console.WriteLine($"|2) Continue Saved Game                     |");
        }
        public void OptionThree()
        {
            Console.WriteLine($"|3) Exit                                    |");
        }

        public void SelectOption()
        {
            switch (this.SelectedIndex)
            {
                case 0:
                    GameWorld.State = GameState.NewGameMenu;
                    break;
                case 1:
                    GameWorld.State = GameState.LoadScreen;
                    break;
                case 2:
                    GameWorld.State = GameState.ExitScreen;
                    break;
                default:
                    break;
            }
        }




    }
}
