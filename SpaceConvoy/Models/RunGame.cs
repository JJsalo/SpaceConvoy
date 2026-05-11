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
            while (State != GameState.Finished)
            {
                
                switch (RunGame.State)
                {
                    case GameState.StartMenu:
                        UIDisplay.DisplayStartMenu();
                        ConsoleKeyInfo input = Console.ReadKey();
                        PlayerInputParse.StartMenuParse(input);
                        //Turn.RunTurn(); Change to advance turn method upon selection
                        GameWorld.EndGameConditionCheck();
                        break;

                    case GameState.Pause:
                        //
                        break;
                }
            }


        }
    }
}
