using JetBrains.Annotations;
using osuring.Hook.Utils.IL;
using System.Reflection.Emit;

namespace osuring.Hook.Osu.Graphics;

[PublicAPI]
public static class Notifications
{
    public static void ShowMessage(string message, object color, int duration = 3000, Action? action = null)
    {
        var method = OpCodeMatcher.FindMethodBySignature(null, [
            OpCodes.Ldarg_1,
            OpCodes.Stfld,
            OpCodes.Ldloc_0,
            OpCodes.Ldarg_3,
            OpCodes.Stfld,
            OpCodes.Ldsfld,
            OpCodes.Ldloc_0,
            OpCodes.Ldftn,
            OpCodes.Newobj,
        ]);

        if (method == null)
            return;

        var voidDelegate = Delegate.CreateDelegate(method.GetParameters()[3].ParameterType, action ?? delegate { }, "Invoke");

        method.Invoke(null, [message, color, duration, voidDelegate]);
    }
}