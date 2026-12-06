using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using HarmonyLib;

namespace SomeAUPlus;

[BepInPlugin(PluginGuid, PluginName, PluginVersion)]
public class Main : BasePlugin
{
    public const string PluginGuid = "com.akebono1382.lobbymutemod";
    public const string PluginName = "Some AU Plus";
    public const string PluginVersion = "1.0.2";
    public const string ModColor = "#5b44a5";
    public static string credentialsText = string.Empty;
    public Harmony Harmony { get; } = new Harmony(PluginGuid);
    internal static ManualLogSource Logger;
    public override void Load()
    {
        Logger = BepInEx.Logging.Logger.CreateLogSource("TOH_Zero");
        Log.LogInfo($"Plugin {PluginName} is loaded!");

        Harmony.PatchAll();
    }
}
