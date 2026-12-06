using HarmonyLib;
using UnityEngine;

namespace SomeAUPlus
{
    [HarmonyPatch(typeof(GameSettingMenu), nameof(GameSettingMenu.ChangeTab))]
    class GameSettingMenuChangeTabPatch
    {
        public static void Postfix(GameSettingMenu __instance, [HarmonyArgument(0)] int tabNum, [HarmonyArgument(1)] bool previewOnly)
        {
            if (previewOnly) return;
            if (tabNum == 1)
            {
                if (__instance?.GameSettingsTab?.Children is null) return;
                foreach (var ob in __instance.GameSettingsTab.Children)
                {
                    switch (ob.Title)
                    {
                        case StringNames.GameShortTasks:
                        case StringNames.GameLongTasks:
                        case StringNames.GameCommonTasks:
                            ob.TryCast<NumberOption>().ValidRange = new FloatRange(0, 85);
                            break;
                        case StringNames.GameKillCooldown:
                            ob.TryCast<NumberOption>().Increment = 0.5f;
                            ob.TryCast<NumberOption>().ValidRange = new FloatRange(0.5f, 180);
                            break;
                        case StringNames.GameNumImpostors:
                            ob.TryCast<NumberOption>().ValidRange = new FloatRange(0, 7);
                            break;
                        case StringNames.GameTaskBarMode:
                        case StringNames.GameConfirmImpostor:
                            ob.transform.position = new Vector3(999f, 999f);
                            break;
                        case StringNames.GameVotingTime:
                        case StringNames.GameEmergencyCooldown:
                        case StringNames.GameDiscussTime:
                            ob.TryCast<NumberOption>().Increment = 0.5f;
                            ob.TryCast<NumberOption>().ValidRange = new FloatRange(0, 500);
                            break;
                        default:
                            break;
                    }
                }
            }
        }
    }
}