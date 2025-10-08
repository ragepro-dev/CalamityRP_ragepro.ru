using System;
using GTANetworkAPI;
using Calamity.SDK;
using NeptuneEvo.Players;
using NeptuneEvo.Character;
using NeptuneEvo.Handles;
using GTANetworkMethods;
using NeptuneEvo.Chars;
using NeptuneEvo.Accounts;
using NeptuneEvo.Functions;
using Localization;
using NeptuneEvo.Quests.Models;
using NeptuneEvo.Core;
using NeptuneEvo.AleSystems.Diver.Classes;
using NeptuneEvo.AleSystems.Diver.Data;
using System.Threading;
using System.Collections.Generic;
using NeptuneEvo.AleSystems.Fishing;
using NeptuneEvo.AleSystems.Diver;

namespace NeptuneEvo.AleSystems
{
    class DiverManager : Script
    {
        private static readonly nLog Log = new nLog(nameof(DiverManager));
        public static Vector3 skinDiverPos = new Vector3(1696.06, 42.73, 161.76);
        private static int count = 0;
        public static bool is_skindiver_success5 = false;

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Log.Write("Система дайвинга загружена " + "\u001B[33m" + "[by w1zarys]" + "\u001B[0m");

                Main.CreateBlip(new Main.BlipData(729, "Дайвинг", skinDiverPos, 3, true));
                PedSystem.Repository.CreateQuest("ig_devin", skinDiverPos, 99.88f, questName: "npc_skindiver", title: "Майк Уотер\nДайвер", colShapeEnums: ColShapeEnums.skinDiver);
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }
        [RemoteEvent("server_ale_skinDiver_take")]
        private static void skinDiverTake(ExtPlayer player, int e)
        {
            try
            {
                if (e >= 1 && e <= 85)
                {
                    count++;
                    if (count == 5) {
                        is_skindiver_success5 = true;
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Write($"skinDiverTake Exception: {ex.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.skinDiver)]
        public static void OpenskinDiver(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;
            var characterData = player.GetCharacterData();
            if (characterData == null) return;

            if (sessionData.CuffedData.Cuffed)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsCuffed), 3000);
                return;
            }
            if (sessionData.DeathData.InDeath)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsDying), 3000);
                return;
            }
            if (Main.IHaveDemorgan(player, true)) return;

            player.SelectQuest(new PlayerQuestModel("npc_skindiver", 0, 0, false, DateTime.Now));
            Trigger.ClientEvent(player, "client.quest.open", index, "npc_skindiver", 0, 0, 0);
        }
        public static void Perform(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (!player.GetData<bool>("ON_WORK_DIVER"))
                {
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы начали работу дайвера.", 3000);

                    Trigger.ClientEvent(player, "client_ale_skinDiver_start");

                    player.SetData("ON_WORK_DIVER", true);

                    player.SetClothes(11, 243, 0);
                    player.SetClothes(8, 151, 0);
                    player.SetClothes(6, 67, 0);
                    player.SetClothes(4, 94, 0);
                    player.SetClothes(1, 122, 0);
                    player.SetAccessories(1, 26, 0);
                }
                else if (player.GetData<bool>("ON_WORK_DIVER")) {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Кажется ты уже работаешь.", 3000);
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Write($"Perform Exception: {ex.ToString()}");
            }
        }
        public static void Take(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (is_skindiver_success5 == true && player.GetData<bool>("ON_WORK_DIVER"))
                {
                    var DiverPlayerData = player.GetDivingPlayer();
                    if (DiverPlayerData is null) return;

                    int money = Config.DivingAward;
                    switch (DiverPlayerData.LVL)
                    {
                        case 1:
                        money = Config.DivingAward;
                            break;
                        case 2:
                        money = Config.DivingAward + 2500;
                            break;
                        case 3:
                        money = Config.DivingAward + 4500;
                            break;
                        case 4:
                        money = Config.DivingAward + 10000;
                            break;
                        case 5:
                        money = Config.DivingAward + 18500;
                            break;
                        default:
                        money = Config.DivingAward;
                            break;
                    }

                    string moneyNotify = money.ToString("N0").Replace(',', '.');

                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, $"Вы закончили работу дайвера и получили {moneyNotify}$.", 3000);
                    MoneySystem.Wallet.Change(player, money);
                    count = 0;
                    is_skindiver_success5 = false;
                    DiverPlayerData.AddProgress(player);

                    Trigger.ClientEvent(player, "client_ale_skinDiver_end");

                    player.SetData("ON_WORK_DIVER", false);

                    Customization.ApplyCharacter(player);
                    ClothesComponents.SetAccessories(player, 1, 0, 0);
                }
                else if (player.GetData<bool>("ON_WORK_DIVER"))
                {
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Вы закончили работу дайвера.", 3000);

                    Trigger.ClientEvent(player, "client_ale_skinDiver_end");

                    player.SetData("ON_WORK_DIVER", false);

                    Customization.ApplyCharacter(player);
                    ClothesComponents.SetAccessories(player, 1, 0, 0);
                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Кажется ты ещё не работал.", 3000);
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Write($"Take Exception: {ex.ToString()}");
            }
        }
    }
}