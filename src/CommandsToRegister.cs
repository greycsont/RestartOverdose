using GameConsole;
using GameConsole.CommandTree;
using plog;
using System.Linq;

namespace RestartOverdose;

public sealed class CommandsToRegister(Console con) : CommandRoot(con), IConsoleLogger
{
    public override string Name => "restartoverdose";
    public override string Description => "";

    protected override Branch BuildTree(Console con)
        => Branch(Name,
                Leaf<bool>("setoverride", val => Setting.overrideRestart = val),
                Leaf("getoverride", () => Log.Info($"overrideRestart: {Setting.overrideRestart}"))
            );
    public Logger Log { get; } = new("RestartOverdose");
}