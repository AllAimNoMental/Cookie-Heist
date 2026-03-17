using System;
using System.Collections.Generic;
using System.Text;
using Kids;


namespace MainJar
{
    public class CookieJar
    {
        public static int jar { get; set; }


        public static void Iniliatize()
        {
          jar = 10;
        }

        public async Task StealingCookies(Kid kid)
        {
            if (jar > 0)
            {
                await kid.CookiesGrabbing();
                Console.WriteLine($"{Kid.Name} stealth a cookie");
                Console.WriteLine("Cookies left:");
                Console.WriteLine(jar);
            }
            else
            {
                Console.WriteLine("There is no cookies in the jar");
                Console.WriteLine("Cookies in the jar");
                Console.WriteLine(jar);
            }

        }

    }
}
