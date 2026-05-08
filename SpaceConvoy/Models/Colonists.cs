using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class Colonists : Resources
    {
        public Colonists(double quantity)
        {
            this.Quantity = quantity;
        }

        public override void ToString()
        {
            Console.WriteLine($"Colonists: {this.Quantity}");
        }

    }
}
