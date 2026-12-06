using HarmonyLib;
using TMPro;
using UnityEngine;

namespace SomeAUPlus
{
    [HarmonyPatch(typeof(VersionShower), nameof(VersionShower.Start))]
    class VersionShowerStartPatch
    {
        static void Postfix(VersionShower __instance)
        {
            TMPTemplate.SetBase(__instance.text);
            Main.credentialsText = $"<color={Main.ModColor}>{Main.PluginName}</color> v{Main.PluginVersion}";
            var credentials = TMPTemplate.Create(
                "MAMCredentialsText",
                Main.credentialsText,
                fontSize: 2f,
                alignment: TextAlignmentOptions.Right,
                setActive: true);
            credentials.transform.position = new Vector3(1f, 2.65f, -2f);
        }
    }
    [HarmonyPatch(typeof(PingTracker), nameof(PingTracker.Update))]
    class PingTrackerUpdatePatch
    {
        private static float deltaTime = 0.0f;
        public static bool IsFreePlay => AmongUsClient.Instance.NetworkMode == NetworkModes.FreePlay;
        static void Postfix(PingTracker __instance)
        {
            deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
            float fps = 1.0f / deltaTime;
            __instance.text.text = $"<color={Main.ModColor}>{Main.PluginName}</color> v{Main.PluginVersion}\n" +__instance.text.text;
            __instance.text.text += $"({AmongUsClient.Instance.Ping / 1000f}秒) FPS: {Mathf.Ceil(fps)}\n";
            __instance.text.alignment = TextAlignmentOptions.Top;
        }
    }
}
