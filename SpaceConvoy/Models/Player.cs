using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public class Player
    {
        //Properties
        public string Name { get; set; }
        public int UserId { get; set; }
        public Ship Ship { get; set; }
        
        //Constructor
        public Player(string name)
        {
            this.Name = name;
            this.Ship = new Ship();
        }
        
        //Methods
        public void CreatePlayer(string name)
        {
            Player player = new Player(name);
        }
    }
}
