using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SpaceConvoy.Models
{
    public static class GameWorld //Tracks the existence of items within universe
    {
        //Fields
        //private Location startCoord = new Location(0,0);
        

        //private Location endCoord = new Location(10,0);



        //Properties
        public static int Xcoord {  get; set; }
        public static int Ycoord { get; set; } 
        public static Location StartCoord { get; } = new Location(0,0);
        public static Location EndCoord { get; set; } = new Location(2,0); 
        public static List<Ship> Ship_List { get; set; } = new List<Ship>();
        public static GameState State { get; set; }

        public static string PlayerName { get; set; }
        public static string GameName { get; set; }



        //Constructor
        //Methods
        public static void CreateShip(string shipName)
        {
            Ship ship = new Ship();
            Ship_List.Add(ship);
        }

        public static void DestroyShip(Ship ship)
        {
            Ship_List.Remove(ship);
        }
        //Planet creater method
        public static void EndGameConditionCheck()
        {
            foreach (Ship ship in Ship_List)
            {
                if (ship.Location.XCoord == EndCoord.XCoord)
                {
                    GameWorld.State = GameState.Finished;
                }
            }
        }
    }
}
