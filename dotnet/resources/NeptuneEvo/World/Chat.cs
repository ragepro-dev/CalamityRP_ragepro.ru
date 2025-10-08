using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Core;
using Calamity.SDK;
using System;
using System.Linq;
using Localization;
using System.Collections.Generic;

namespace NeptuneEvo.World
{
    class Chat : Script
    {
        private static readonly nLog Log = new nLog("World.Chat");
        private static readonly Dictionary<int, DateTime> lastMessageTimes = new Dictionary<int, DateTime>();
        private static readonly TimeSpan messageCooldown = TimeSpan.FromSeconds(5); // Кулдаун на 5 секунд

        [ServerEvent(Event.ChatMessage)]
        public void API_onChatMessage(ExtPlayer player, string message)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (characterData.Unmute > 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouMutedMins, characterData.Unmute / 60), 3000);
                    return;
                }
                if (Main.IHaveDemorgan(player, true) || sessionData.DeathData.InDeath) return;

                if (characterData.AdminLVL < 5)
                {
                    if (lastMessageTimes.TryGetValue(player.Value, out DateTime lastMessageTime))
                    {
                        if (DateTime.Now - lastMessageTime < messageCooldown)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Подождите перед отправкой нового сообщения.", 5000);
                            return;
                        }
                    }
                }
                message = Main.BlockSymbols(Commands.RainbowExploit(message));
                string testmsg = message.ToLower();
                if (Main.stringGlobalBlock.Any(c => testmsg.Contains(c)))
                {
                    Trigger.SendToAdmins(4, $"!{{#c28e0c}}[A] {player.Name} ({player.Value}) попытался написать в чат: {message}");
                    return;
                }
                if (sessionData.DeathData.InDeath)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не можете сейчас писать в чат.", 3000);
                    return;
                }
                int[] id = new int[] { player.Value };
                string text = "{name}: " + message;

                var adminConfig = characterData.ConfigData.AdminOption;

                //Trigger.PlayAnimation(player, "amb@world_human_hang_out_street@male_a@idle_a", "idle_a", 48);

                if (characterData.AdminLVL > 0 && adminConfig.RedName)
                    text = "!{#5f9441}[IC чат] !{#FFF} !{#c28e0c}[Администратор] !{#FFF} {name}: " + message;

                if (characterData.AdminLVL > 8 && adminConfig.RedName)
                    text = "!{#5f9441}[IC чат] !{#FFF} !{#ff0f0f}[Руководитель] !{#FFF} {name}: " + message;

                if (characterData.AdminLVL > 1000 && adminConfig.RedName)
                    text = "!{#5f9441}[IC чат] !{#FFF} !{#000}[owner] !{#FFF} {name}: " + message;
                    
                foreach (ExtPlayer foreachPlayer in Main.GetPlayersInRadiusOfPosition(player.Position, 10f, UpdateData.GetPlayerDimension(player)))
                {
                    Trigger.ClientEvent(foreachPlayer, "sendRPMessage", "chat", text, id);
                    Log.Write($"{player.Name} ({player.Value}) написал в IC чат - {message}");
                    /*NAPI.Task.Run(() => {
                    Trigger.StopAnimation(player);
                    }, 6000);*/
                }
                VoiceData phoneMeta = sessionData.VoiceData;
                if (phoneMeta.CallingState == "talk")
                {
                    ExtPlayer target = phoneMeta.Target;
                    var targetCharacterData = target.GetCharacterData();
                    if (targetCharacterData == null) return;
                    int pSim = characterData.Sim;
                    string contactName = (targetCharacterData.Contacts.ContainsKey(pSim)) ? targetCharacterData.Contacts[pSim] : pSim.ToString();
                    Trigger.SendChatMessage(target, $"[В телефоне] {contactName}: {message}");
                    GameLog.AddInfo($"(CChat) игрок #{characterData.UUID} ({player.Value}) написал - {message} -> игроку #{targetCharacterData.UUID} ({target.Value})");
                }
                else GameLog.AddInfo($"(Chat) игрок #{characterData.UUID} ({player.Value}) написал - {message}");

                // Обновление времени последнего сообщения
                lastMessageTimes[player.Value] = DateTime.Now;
            }
            catch (Exception e)
            {
                Log.Write($"API_onChatMessage Exception: {e.ToString()}");
            }
        }
    }
}
