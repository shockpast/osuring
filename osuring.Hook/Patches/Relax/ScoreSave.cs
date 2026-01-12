using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using JetBrains.Annotations;
using osuring.Hook.Utils.Extensions;
using osuring.Hook.Utils.IL;

namespace osuring.Hook.Patches.Relax;

[UsedImplicitly]
[HarmonyPatch]
internal static class ScoreSavePatch
{
    //	Mods mods = Class507.class613_0.gclass76_0;
    //	if ((mods & Mods.Relax) <= Mods.None)
    //	{
    //		mods = Class507.class613_0.gclass76_0;
    //		if ((mods & Mods.Relax2) <= Mods.None)
    private static readonly OpCode[] opCodes =
    [
        OpCodes.Ldarg_0,
        OpCodes.Ldfld,
        OpCodes.Ldfld,
        OpCodes.Brfalse,
        OpCodes.Ldarg_0,
        OpCodes.Ldfld,
        OpCodes.Brtrue,
        // ops (24) below are nop-d
        OpCodes.Ldsfld,
        OpCodes.Ldfld,
        OpCodes.Call,
        OpCodes.Ldc_I4,
        OpCodes.Stloc_2,
        OpCodes.Stloc_1,
        OpCodes.Ldloc_1,
        OpCodes.Ldloc_2,
        OpCodes.And,
        OpCodes.Ldc_I4_0,
        OpCodes.Cgt,
        OpCodes.Brtrue,
        OpCodes.Ldsfld,
        OpCodes.Ldfld,
        OpCodes.Call,
        OpCodes.Ldc_I4,
        OpCodes.Stloc_2,
        OpCodes.Stloc_1,
        OpCodes.Ldloc_1,
        OpCodes.Ldloc_2,
        OpCodes.And,
        OpCodes.Ldc_I4_0,
        OpCodes.Cgt,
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
        return instructions.NoopAfterSignature([.. opCodes.Take(opCodes.Length - 24)], 24);
    }
}