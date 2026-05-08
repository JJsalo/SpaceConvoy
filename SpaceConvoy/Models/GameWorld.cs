using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    internal static class GameWorld //Tracks the existence of items within universe
    {
        //Fields
        //Location startCoord = new Location(0,0);
        

        //Location endCoord = new Location(10,0);



        //Properties
        public static int Xcoord {  get; set; }
        public static int Ycoord { get; set; } 
        public static Location StartCoord { get; }
        public static Location EndCoord { get; set; }
        public static List<Ship> Ship_List { get; set; } = new List<Ship>();



        //Constructor
        //Methods
        //Ship creator method
        //    Includes a list which all ships are added to
        public static void CreateShip(string shipName)
        {
            Ship ship = new Ship(shipName);
            Ship_List.Add(ship);
        }

        public static void DestroyShip(Ship ship)
        {
            Ship_List.Remove(ship);
        }
        //Ship destroyer method
        //    removes ships from list
        //Planet creater method
    }
}
