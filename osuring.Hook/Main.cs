using HarmonyLib;
using JetBrains.Annotations;
using osuring.Hook.Utils;

namespace osuring.Hook;

[UsedImplicitly]
public static class Hook
{
    private static Harmony _harmony = null!;

    [UsedImplicitly]
    public static int Initialize(string _)
    {
        _harmony = new Harmony("osuring");
        _harmony.PatchAll();

        //
        Osu.Graphics.Notifications.ShowMessage("osuring loaded", Osu.Graphics.Color.GhostWhite);
        //

        return 0;
    }
}