using System;
using System.Collections.Generic;
using System.Text;
using System.Timers;


namespace SpaceConvoy.Models
{
    public static class Turn
    {
        //Properties
        public static int TickCounter {  get; set; }
        //Methods
        public static void RunTurn()
        {
            Thread.Sleep(TimeSpan.FromSeconds(5));
            Console.WriteLine("Hello World");
            
            //Increment systems method call
            IncrementSystems();
        }

        public static void IncrementSystems()
        {
            TickCounter += 1;
            foreach (Ship ship in GameWorld.Ship_List)
            {
                ship.OneTurnResourcesCreated();
                ship.OneTurnResourceUse();
                ship.ToString();
                foreach (Resources res in ship.Resource_List)
                {
                    res.ToString();
                }

            }
        }

    }
}
