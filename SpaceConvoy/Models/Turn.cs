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
        //public static void RunTurn()                       Used for the Persistant gameworld with timer advanced system
        //{
        //    //Thread.Sleep(TimeSpan.FromSeconds(5));
        //    Console.WriteLine("One Tick");
        //    //Increment systems method call
        //    IncrementSystems();
        //}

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

        public static void AdvanceTurn()
        {
            TickCounter += 1;
            IncrementSystems();

        }

    }
}
