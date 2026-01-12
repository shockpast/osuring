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

        Console.SetOut(new System.IO.StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true });
        Console.SetIn(new System.IO.StreamReader(Console.OpenStandardInput()));
        Console.SetError(new System.IO.StreamWriter(Console.OpenStandardError()) { AutoFlush = true });
    }

    public static void DetachConsole()
    {
        FreeConsole();
    }
}