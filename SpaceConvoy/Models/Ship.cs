using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Resources;
using System.Text;

namespace SpaceConvoy.Models
{
    public class Ship : Iturnable
    {
        //Fields
        
       

        //Properties
        public string ShipName {  get; set; }
        public int Health { get; set; }
        public Food Food { get; set; }
        
        public Crew Crew { get; set; }
        public Colonists Colonists { get; set; }
        public ConstructionMaterials ConstructionMaterials { get; set; }
        public string Direction { get; set; }
        public int Velocity { get; set; }
        public Power Power { get; set; }
        public Location Location { get; set; }

        public List<Resources> Resource_List { get; set; }

        //Constructor
        public Ship(string shipName)
        {
            this.Power = new Power(100);
            this.Food = new Food(100);
            this.Crew = new Crew(100);
            this.Colonists = new Colonists(100);
            this.ConstructionMaterials = new ConstructionMaterials(100);
            this.ShipName = shipName;
            this.Health = 100;
            this.Location = new Location(0, 0);

           this.Resource_List = new List<Resources> { this.Power, this.Food, this.Crew, this.Colonists, this.ConstructionMaterials };
        }
           
        //Methods
        public void Trade(string resource, int amount)
        {
           
        }

        public void ChangeDirection(string newDirection)
        {
            this.Direction = newDirection;
        }

        public void ChangeVelocity(int change)
        {
            this.Velocity = Velocity + change;
        }

        

        public void OneTurnResourceUse()
        {
            this.Food.Decrease(5);
            this.Power.Decrease(5);
            this.Location.XCoord += 1;

        }

        public void OneTurnResourcesCreated()
        {
            this.Power.Decrease(5);
        }

        public void ToString()
        {
            Console.WriteLine($"Location: {this.Location.XCoord},{this.Location.YCoord}");
        }

        public void ListSupplies()
        {
            Console.WriteLine(this.Food);

            foreach (Resources rec in Resource_List)
            {
                Console.WriteLine($"{rec}");
            }
        }

    }
}
