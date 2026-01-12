using HarmonyLib;
using JetBrains.Annotations;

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
        Osu.Graphics.Notifications.ShowMessage("Loaded!", Osu.Graphics.Color.LightGreen);
        //

        return 0;
    }
}