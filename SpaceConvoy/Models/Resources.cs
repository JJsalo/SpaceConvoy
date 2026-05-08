using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public abstract class Resources
    {
        //Properties
        public double Quantity { get; set; }
        //Methods
        public void Increase(double amount)
        {
            this.Quantity += amount;
        }

        public virtual void Decrease(double amount)
        {
            this.Quantity -= amount;
        }
        public virtual void ToString()
        {
            
        }
        
    }
}
