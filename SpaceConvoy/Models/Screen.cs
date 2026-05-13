using System;
using System.Collections.Generic;
using System.Text;

namespace SpaceConvoy.Models
{
    public abstract class Screen
    {
        //Fields
        private static string topBanner = "+===========================================+";
        private static int bannerLength = TopBanner.Length;
        //Properties
        public static string TopBanner {  get { return topBanner; } }
        public static int BannerLength { get { return bannerLength; } }
        public virtual string Title { get; }
        //Methods
        public abstract void DisplayBanner();
      
        public virtual void DisplayMain()
        {

        }
        
        public virtual void Parse()
            
        {
            
        }
    }
}
