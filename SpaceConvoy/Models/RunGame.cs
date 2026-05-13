using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class RunGame
    {
        public static GameState State { get; set; }

        //Methods
        //Run game loop
        public static void GameRun()
        {
            GameWorld.CreateShip("shipOne");
            State = GameState.StartMenu;
            int counter = 0;
            MainMenuScreen mainMenu = new MainMenuScreen();
            while (State != GameState.Finished)
            {
                
                switch (RunGame.State)
                {
                    case GameState.StartMenu:
                        
                        ConsoleKeyInfo key = Console.ReadKey(true);
                        mainMenu.Parse(key);
                        mainMenu.DisplayOptions();
                        Console.WriteLine(counter++);
                        //Turn.RunTurn(); Change to advance turn method upon selection
                        break;

                    case GameState.NewGameMenu:
                        //Create logic for new game menu
                        break;
                    //Create remaining gamestates
                }
            }


        }
    }
}
