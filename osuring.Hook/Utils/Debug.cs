using System.Runtime.InteropServices;

namespace osuring.Hook.Utils;

public static class Debug
{
    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool AllocConsole();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool FreeConsole();

    public static void AttachConsole()
    {
        AllocConsole();
        Console.Clear();
    }

    public static void DetachConsole()
    {
        FreeConsole();
    }
}