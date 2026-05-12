using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public abstract class Screen
    {
        //Properties
        public virtual string Title { get; }
        //Methods
        public void DisplayBanner()
        {
            Console.WriteLine($"+===========================================+");
            Console.WriteLine($"|           Console Command Center          |");
            Console.WriteLine($"|                 {this.Title}              |");
            Console.WriteLine($"+===========================================+");
        }
        public virtual void Display()
        {

        }
        
        public virtual void Parse()
        {

        }
    }
}
