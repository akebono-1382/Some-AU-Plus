using HarmonyLib;

namespace SomeAUPlus;

// 参考　→　https://github.com/SuperNewRoles/SuperNewRoles/blob/master/SuperNewRoles/Patches/LobbyBehaviourPatch.cs
[HarmonyPatch(typeof(LobbyBehaviour))]
public class LobbyBehaviourPatch
{
    [HarmonyPatch(nameof(LobbyBehaviour.Update)), HarmonyPostfix]
    public static void UpdatePostfix(LobbyBehaviour __instance)
    {
        System.Func<ISoundPlayer, bool> lobbybgm = x =>
        {
            try { return x != null && x.Name == "MapTheme"; }
            catch { return false; }
        };
        ISoundPlayer MapThemeSound = SoundManager.Instance.soundPlayers.Find(lobbybgm);
        if (MapThemeSound == null) return;
        SoundManager.Instance.StopNamedSound("MapTheme");
    }
}