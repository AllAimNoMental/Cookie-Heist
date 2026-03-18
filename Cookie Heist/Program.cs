using Kids;
using MainJar;
using System.Threading.Tasks;

public class Program
{
    public static async Task Main()
    {
        CookieJar.Iniliatize();
        var jar = new CookieJar();

        var kids = new List<Kid>();
        
            Kid kid1 = new Kid("Luis");
            Kid kid2 = new Kid("Jefferson");
            Kid kid3 = new Kid("Aura");
        
        kids.Add(kid1);
        kids.Add(kid2);
        kids.Add(kid3);


        List<Task> tasks = new List<Task>();

        foreach (var kid in kids)
        {
            tasks.Add(jar.StealingCookies(kid));
        }

        await Task.WhenAll(tasks);
        
        var topKid = kids.MaxBy(k => k.cookieCounter);

        Console.WriteLine($"{topKid.Name} has the most cookies: {topKid.cookieCounter}");





    }

}