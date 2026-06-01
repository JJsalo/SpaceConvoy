using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class NewGameScreen : Screen
    {
        //Fields
        private string title = "New Game";
        private int selectedIndex = 0;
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
            Console.Clear();
            this.DisplayBanner();
            this.OptionOne();
            this.OptionTwo();
            switch (this.SelectedIndex)
            {
                case 0:
                    Console.Clear();
                    this.DisplayBanner();
                    this.OptionOne();
                    this.OptionTwo();
                    Console.Write($"|");
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.WriteLine($"1) Start Game");
                    Console.ResetColor();
                    //Console.WriteLine("|");
                    this.OptionFour();
                    break;
                case 1:
                    Console.Clear();
                    this.DisplayBanner();
                    this.OptionOne();
                    this.OptionTwo();
                    this.OptionThree();
                    Console.Write($"|");
                    Console.BackgroundColor = ConsoleColor.Green;
                    Console.Write($"2) Return");
                    Console.ResetColor();
                    
                    break;



            }
            

        }

        

        public void Parse()
        {
            ConsoleKeyInfo newKey = Console.ReadKey(true);

            switch (newKey.Key)
            {
                case ConsoleKey.UpArrow:
                    this.SelectedIndex = (this.SelectedIndex - 1 + 2) % 2;
                    break;

                case ConsoleKey.DownArrow:
                    this.SelectedIndex = (this.SelectedIndex + 1 + 2) % 2;
                    break;
                case ConsoleKey.D1:
                    this.SelectedIndex = 0;
                    break;
                case ConsoleKey.D2:
                    this.SelectedIndex = 1;
                    break;
                case ConsoleKey.Enter:
                    this.SelectOption();
                    break;
            }
        }

        public void OptionOne()
        {
            if (GameWorld.PlayerName is null)
            {
                Console.Write($"Player Name:");
                GameWorld.PlayerName = Console.ReadLine();
            }
            else
            {
                Console.WriteLine($"|Player Name: {GameWorld.PlayerName}     ");
            }
        }
        public void OptionTwo()
        {
            if (GameWorld.GameName is null)
            {
                Console.Write($"Game File Name:");
                GameWorld.GameName = Console.ReadLine();
            }
            else
            {
                Console.WriteLine($"|Game File Name: {GameWorld.GameName}     ");
            }
        }
        public void OptionThree()
        {
            Console.WriteLine($"|1) Start Game                                  |");
        }
        public void OptionFour()
        {
            Console.WriteLine($"|2) Return                                  |");
        }

        public void SelectOption()
        {
            switch (this.SelectedIndex)
            {
                case 0:
                    GameWorld.State = GameState.Running;
                    break;
                case 1:
                    GameWorld.State = GameState.StartMenu;
                    break;
                default:
                    break;
            }
        }
        

    }
}
