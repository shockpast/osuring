using HoLLy.ManagedInjector;
using System.Diagnostics;

internal static class Injector
{
    public static void Main()
    {
        try
        {
            var proc = new InjectableProcess(GetProcessID());
            var path = Path.GetFullPath(typeof(Injector).Assembly.Location + @"\..\osuring.Hook.dll");

            Console.WriteLine(path + "\n");
            proc.Inject(path, "osuring.Hook.Hook", "Initialize");

            Console.ReadKey();
        }
        catch (Exception e)
        {
            Console.Error.WriteLine(e);
            Console.ReadKey();
        }
    }

    private static uint GetProcessID()
    {
        var process = Process.GetProcessesByName("osu!")[0];
        if (process == null) return 0;

        return (uint)process.Id;
    }    
}