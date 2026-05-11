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
            State = GameState.Running;
            while (State != GameState.Finished)
            {
                
                switch (RunGame.State)
                {
                    case GameState.Running:
                        Turn.RunTurn();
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
