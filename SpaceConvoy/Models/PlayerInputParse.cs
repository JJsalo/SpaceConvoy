using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public static class PlayerInputParse
    {
       //Properties  
       public static int SelectedIndex {  get; set; }

        //Methods
        public static int StartMenuParse(ConsoleKeyInfo key)
        {
            switch (key.Key)
            {
                case ConsoleKey.D1:
                    SelectedIndex = 0;
                    break;
                case ConsoleKey.D2:
                    SelectedIndex = 1;
                    break;
                case ConsoleKey.D3:
                    SelectedIndex = 2;
                    break;
                default:
                    break;

            }
            return SelectedIndex;
        }
        
        public static void NewGameParse()
        {

        }

    }

    
}
