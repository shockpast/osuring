using HarmonyLib;
using JetBrains.Annotations;
using osuring.Hook.Utils.Extensions;
using osuring.Hook.Utils.IL;
using System.Reflection;
using System.Reflection.Emit;

namespace osuring.Hook.Patches.Relax;

[UsedImplicitly]
[HarmonyPatch]
internal static class ComboBreakPatch
{
    // if (this.class1094_0.vmethod_0() > 20 && !Class507.bool_10 && !Class507.bool_11)
    private static readonly OpCode[] opCodes =
    [
        OpCodes.Ldarg_0,
        OpCodes.Ldfld,
        OpCodes.Callvirt,
        OpCodes.Ldc_I4_S,
        OpCodes.Ble_S,
        // ops (4) below are nop-d
        OpCodes.Ldsfld,
        OpCodes.Brtrue_S,
        OpCodes.Ldsfld,
        OpCodes.Brtrue_S
    ];

    [UsedImplicitly]
    static MethodBase TargetMethod()
    {
        return OpCodeMatcher.FindMethodBySignature(null, opCodes)!;
    }

    [UsedImplicitly]
    static IEnumerable<CodeInstruction> Transpiler(MethodBase _, IEnumerable<CodeInstruction> instructions)
    {
        return instructions.NoopAfterSignature([.. opCodes.Take(opCodes.Length - 4)], 4);
    }
}