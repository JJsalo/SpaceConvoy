using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class ConstructionMaterials : Resources
    {
        public ConstructionMaterials(double quantity)
        {
            this.Quantity = quantity;
        }

        public override void ToString()
        {
            Console.WriteLine($"Colonists: {this.Quantity}");
        }
    }
}
