using HarmonyLib;
using Hazel;
using InnerNet;

namespace SomeAUPlus
{
    [HarmonyPatch(typeof(AmongUsClient), nameof(AmongUsClient.CreatePlayer))]
    class PlayerJoinLeftPatch
    {
        public static PlayerControl Player => PlayerControl.LocalPlayer;
        public static void Postfix(AmongUsClient __instance, [HarmonyArgument(0)] ClientData client)
        {
            string chatText = "";
            chatText += $"この部屋では<{Main.ModColor}>{Main.PluginName}</color> v{Main.PluginVersion}を使用しています。\n";
            chatText += $"<size=125%><#ff1919>この部屋はMOD部屋です！</color></size>\n";

            MessageWriter messageWriter = AmongUsClient.Instance.StartRpcImmediately(Player.NetId, (byte)RpcCalls.SendChat, SendOption.None, client.Id);
            messageWriter.Write(chatText);
            AmongUsClient.Instance.FinishRpcImmediately(messageWriter);
        }
    }
}
