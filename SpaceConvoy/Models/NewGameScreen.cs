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
                case ConsoleKey.Enter:
                    this.SelectOption();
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
