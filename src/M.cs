using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.ComponentModel;
using HarmonyLib;

namespace RestartOverdose;

[Description("能写出这种傻逼东西的真不是人吧")]
public class M
{
    private readonly List<CodeMatch> _list = new();

    public static M operator >>(M m, OpCode op)
        { m._list.Add(new CodeMatch(op)); return m; }

    public static M operator >>(M m, (OpCode op, object operand) t)
        { m._list.Add(new CodeMatch(t.op, t.operand)); return m; }

    public static M operator >>(M m, Func<CodeInstruction, bool> pred)
        { m._list.Add(new CodeMatch(pred)); return m; }

    public static M operator <<(M m, OpCode op)
        { m._list.Add(new CodeMatch(op)); return m; }

    public static M operator <<(M m, (OpCode op, object operand) t)
        { m._list.Add(new CodeMatch(t.op, t.operand)); return m; }

    public static M operator <<(M m, Func<CodeInstruction, bool> pred)
        { m._list.Add(new CodeMatch(pred)); return m; }

    public static implicit operator CodeMatch[](M m) => m._list.ToArray();
}