using System;
using System.Collections.Generic;
using System.Text;
using MainJar;

namespace Kids
{

    public  class Kid
    {
       static public string Name { get; set; }
        static public int cookieCounter { get; set; }

        public Kid(string name)
        {
            Name = name;

        }

        public  async Task CookiesGrabbing()
        {
            Random rnd = new Random();
            int RandomDelay = rnd.Next(100, 400);
           
            await Task.Delay(RandomDelay);
            CookieJar.jar--;
            cookieCounter++;


        }
    }
}
