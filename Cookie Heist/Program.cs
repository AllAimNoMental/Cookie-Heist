using Kids;
using MainJar;

public class Program
{
    public static async Task Main()
    {

        var kids = new List<Kid>();
        {
            Kid kid1 = new Kid("Luis");
            Kid kid2 = new Kid("Jefferson");
            Kid kid3 = new Kid("Aura");
        }
        ;

        List<Task> tasks = kids.Select(k => k.()).ToList();
        await Task.WhenAll(tasks);








    }

}