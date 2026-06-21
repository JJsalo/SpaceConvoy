using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace SpaceConvoy.Models
{
    public class Location()
    {
        public enum Directions
        {
            Forward,
            Backward,
            Left,
            Right
        }
        public int XCoord { get; set; } = 0;
        public int YCoord { get; set; } = 0;
        public Directions Direction { get; set; }

        public Location(int x, int y): this() 
        {
            this.XCoord = x;
            this.YCoord = y;
        }

        //Methods
        //public void UpdateLocation(int velocity, string direction)
        //{
        //    //this.Direction = direction;
        //    this.XCoord += velocity;  
        //    this.YCoord += velocity;


        

        //public static void ChangeDirection(string  newDirection) 
        //{
        //    switch (newDirection) 
        //    { 
        //        case "Forward":
                    
                    
                    

        //}

        public void ToString()
        {
            Console.WriteLine($"You have moved to {this.XCoord}, {this.YCoord}");
        }

        
    }
}
