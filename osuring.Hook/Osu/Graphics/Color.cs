namespace osuring.Hook.Osu.Graphics;

public static class Color
{
    public static readonly object Red = Get("Red");
    public static readonly object LightGreen = Get("LightGreen");
    public static readonly object Orange = Get("Orange");
    public static readonly object GhostWhite = Get("GhostWhite");

    private static object Get(string name)
    {
        return Assembly
            .GetType("Microsoft.Xna.Framework.Graphics.Color")
            .GetProperty(name)!
            .GetMethod
            .Invoke(null, null);
    }
}