
using System.Reflection.Emit;
using System.Collections.Generic;
using HarmonyLib;
using System;
using System.ComponentModel;


namespace RestartOverdose;

[Description("<<  <<  << << << | >>  >>  >> >> >>")]
[HarmonyPatch(typeof(StatsManager))]
public static class StatsManagerPatch
{
    [Description("<< <<  <<  << << << | >> >>  >>  >> >> >>")]
    [HarmonyTranspiler]
    [HarmonyPatch(nameof(StatsManager.Restart))]
    public static IEnumerable<CodeInstruction> RestartTranspiler(IEnumerable<CodeInstruction> instructions, ILGenerator il)
    {
        var matcher = new CodeMatcher(instructions);

        matcher.MatchForward(false,
            new M() 
            << OpCodes.Ldarg_0
            << (OpCodes.Ldfld, AccessTools.Field(typeof(StatsManager), nameof(StatsManager.currentCheckPoint)))
            >> OpCodes.Ldnull
            >> OpCodes.Call
            >> (i => i.opcode == OpCodes.Brfalse_S || i.opcode == OpCodes.Brfalse)
        );

        matcher.Advance(4);

        var skipLabel = (Label)matcher.Operand;
        var bodyLabel = il.DefineLabel();

        return matcher
        .SetInstruction(new CodeInstruction(OpCodes.Brtrue_S, bodyLabel))
        .Advance(1)
        .AddLabels(new[] { bodyLabel })
        .Insert(
            new CodeInstruction(OpCodes.Ldsfld, AccessTools.Field(typeof(Setting), nameof(Setting.overrideRestart))),
            new CodeInstruction(OpCodes.Brfalse_S, skipLabel)
        )
        .InstructionEnumeration();
    }
}



