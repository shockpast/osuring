using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using JetBrains.Annotations;
using osuring.Hook.Utils.Extensions;
using osuring.Hook.Utils.IL;

namespace osuring.Hook.Patches.Relax;

[UsedImplicitly]
[HarmonyPatch]
internal static class MissPatch
{
    // if (@enum == (Enum118)(-131072) && !Class507.bool_10 && !Class507.bool_11)
    private static readonly OpCode[] opCodes =
    [
        OpCodes.Ldloc_0,
        OpCodes.Ldc_I4,
        OpCodes.Bne_Un,
        // ops (4) below are nop-d
        OpCodes.Ldsfld,
        OpCodes.Brtrue,
        OpCodes.Ldsfld,
        OpCodes.Brtrue,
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