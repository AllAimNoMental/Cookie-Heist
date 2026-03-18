using System;
using System.Collections.Generic;
using System.Text;
using MainJar;

namespace Kids
{

    public  class Kid
    {
        private static Random rnd = new Random();
         public string Name { get; set; }
         public int cookieCounter { get; set; }

        public Kid(string name)
        {
            Name = name;

        }

        public  async Task CookiesGrabbing()
        {
            
            int RandomDelay = rnd.Next(1000, 4000);
           
            await Task.Delay(RandomDelay);
            


        }
    }
}
