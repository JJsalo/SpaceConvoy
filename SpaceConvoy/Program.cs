using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using SpaceConvoy.Models;

namespace SpaceConvoy
{
    internal class Program
    {
        static void Main(string[] args)
        {
            RunGame.GameRun();

        }
           
            
            //Console.WriteLine($"Welcome to the Space Convoy. What is your name?");
            //string playerName = Console.ReadLine();
            //Console.WriteLine($"What is your ships name?");
            //string playerShip = Console.ReadLine();
            //Ship shipOne = new Ship(playerShip);
            //Console.WriteLine($"Welcome to the space convoy Commander {playerName}. Let us begin. Your mission is to balance ship" +
            //    " supplies, meeting the demands of your crew and maintenance demands. Only by balancing your stockpiles will" +
            //    " you make it to the destination alive.");

            //Console.WriteLine($"Turn One");
            //shipOne.ToString();
            //shipOne.OneTurnResourceUse();
            //Console.WriteLine("What would you like to do Commander?");

            //shipOne.ToString();
            //shipOne.OneTurnResourcesCreated();
            //shipOne.ToString();

            //Location startCoord = new Location(0, 0);


            //Location endCoord = new Location(10, 0);

            //while (shipOne.Local.XCoord < endCoord.XCoord)
            //{
            //    shipOne.OneTurnResourceUse();
            //    shipOne.OneTurnResourcesCreated();
            //    shipOne.ToString();
            //}
        

    }
}
