using System;
using System.Collections.Generic;
using GTANetworkAPI;
using Localization;
using Microsoft.VisualBasic;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Functions;
using NeptuneEvo.Handles;
using NeptuneEvo.Houses;
using NeptuneEvo.Jobs.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Quests.Models;
using Calamity.SDK;

namespace NeptuneEvo.Quests
{
    public class Seva : Script
    {
        private static readonly nLog Log = new nLog("Seva");

        [ServerEvent(Event.ResourceStart)]
        public void OnResourceStart()
        {
            PedSystem.Repository.CreateQuest("seva", new Vector3(-2166.1548, 5198.435, 16.880405), 139f, questName: "seva", title: "�����������", isBlipVisible: false, colShapeEnums: ColShapeEnums.Seva);
            Main.CreateBlip(new Main.BlipData(864, "�����������", new Vector3(-2166.1548, 5198.435, 16.880405), 75, true));
        }
        [Interaction(ColShapeEnums.Seva)]
        public static void Open(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;

            if (sessionData.CuffedData.Cuffed)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsCuffed), 3000);
                return;
            }
            else if (sessionData.DeathData.InDeath)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.IsDying), 3000);
                return;
            }
            else if (Main.IHaveDemorgan(player, true)) return;
            Trigger.ClientEvent(player, "client.quest.open", index, "npc_seva", 0, 0, 0);
        }
    }
}