using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class Food : Resources
    {
        //Fields
        


        //Properties
        

        //Constructor
        public Food(double quantity)
        {
            this.Quantity = quantity;
        }

        //Methods

        public override void ToString()
        {
            Console.WriteLine($"Food: {this.Quantity}");
        }
    }
    
}
