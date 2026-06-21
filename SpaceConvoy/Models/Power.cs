using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class Power : Resources
    {
        //Fields
        
        //Properties
        public int PowerLevel {  get; set; }
        

        //Constructor
        public Power(double quantity)
        {
            this.Quantity = quantity;
        }

        //Methods
        public override void ToString()
        {
            Console.WriteLine($"Power: {this.Quantity}");
        }

    }
}
