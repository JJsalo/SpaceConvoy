using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class Crew : Resources
    {
        public Crew(double quantity)
        {
            this.Quantity = quantity;
        }

        public override void ToString()
        {
            Console.WriteLine($"Crew: {this.Quantity}");
        }
    }
}
