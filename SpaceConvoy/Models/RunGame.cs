using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class RunGame
    {
        //public static GameState State { get; set; }

        //Methods
        //Run game loop
        public static void GameRun()
        {
            GameWorld.CreateShip("shipOne");
            GameWorld.State = GameState.StartMenu;
            int counter = 0;
            MainMenuScreen mainMenu = new MainMenuScreen();
            NewGameScreen newGame = new NewGameScreen(); //Can this be moved to point where new game is created?
            GamePlayScreen gamePlay = new GamePlayScreen();
            while (GameWorld.State != GameState.Finished)
            {
                
                switch (GameWorld.State)
                {
                    case GameState.StartMenu:
                        //ConsoleKeyInfo key = Console.ReadKey(true);
                        mainMenu.DisplayOptions();
                        mainMenu.Parse();
                        break;

                    case GameState.NewGameMenu:
                        //ConsoleKeyInfo newGameKey = Console.ReadKey(true);          
                        newGame.DisplayOptions();
                        newGame.Parse();
                        break;
                    case GameState.Running:
                        Console.Clear();
                        gamePlay.DisplayBanner();
                        gamePlay.DisplayOptions();
                        Console.ReadLine();
                        break;
                    //Create remaining gamestates
                }
            }


        }
    }
}
