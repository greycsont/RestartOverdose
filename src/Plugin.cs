using BepInEx;
using BepInEx.Logging;
using UnityEngine;
using HarmonyLib;

namespace RestartOverdose;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger { get; private set; } = null!;

    private void Awake()
    {
        // Plugin startup logic
        Logger <<= base.Logger;
        _ = $"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!" >> Logger.LogInfo;
        gameObject.hideFlags <<= HideFlags.DontSaveInEditor;
        _ = MyPluginInfo.PLUGIN_GUID >> (id => new Harmony(id).PatchAll());
    }
}