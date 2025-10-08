using System;
using Localization;
using GTANetworkAPI;
using NeptuneEvo.Core;
using Calamity.SDK;
using NeptuneEvo.Functions;
using NeptuneEvo.Players;
using NeptuneEvo.Character;
using NeptuneEvo.Handles;
using NeptuneEvo.Quests.Models;

namespace NeptuneEvo.AleSystems
{
    class Kachalka : Script
    {
            private static readonly nLog Log = new nLog(nameof(Kachalka));

            public static DateTime NextKachalkaProcess = DateTime.MinValue;

            public static Vector3[] KachalkaPosition = new Vector3[8]
                {
            new Vector3(-1200.0417, -1571.1727, 4.6093836), // 0 - Подтягивание
            new Vector3(-1204.7358, -1564.3451, 4.609508), // 1 - Подтягивание
            new Vector3(-1196.9862, -1572.9838, 4.612496), // 2 - Штанга
            new Vector3(-1199.1576, -1574.3323, 4.609554), // 3 - Штанга
            new Vector3(-1202.8447, -1565.3687, 4.611555), // 4 - Штанга
            new Vector3(-1210.321, -1561.4531, 4.607896), // 5 - Штанга
            new Vector3(-1202.6019, -1573.1466, 4.6078873), // 6 - Гантели
            new Vector3(-1209.3153, -1558.7826, 4.6082983) // 7 - Гантели
                };

            public static Vector3[] KachalkaRotation = new Vector3[8]
                {
            new Vector3(0, 0, -145.03812), // 0 - Подтягивание
            new Vector3(0, 0, 36.35458), // 1 - Подтягивание
            new Vector3(0, 0, -142.6718), // 2 - Штанга
            new Vector3(0, 0, -148.63629), // 3 - Штанга
            new Vector3(0, 0, 34.83052), // 4 - Штанга
            new Vector3(0, 0, 77.22939), // 5 - Штанга
            new Vector3(0, 0, 126.88766), // 6 - Гантели
            new Vector3(0, 0, 54.660595) // 7 - Гантели
                };

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Log.Write($"Качалка загружена " + "\u001B[33m" + "[by w1zarys]" + "\u001B[0m");

                // Метка на карте
                Main.CreateBlip(new Main.BlipData(311, "Качалка", new Vector3(-1201.4053, -1569.2816, 4.6092987), 4, true));

                // Бот
                PedSystem.Repository.CreateQuest("a_m_y_musclbeac_01", new Vector3(-1196.6759, -1566.2045, 4.621216), 123.42125f, questName: "npc_kachalka", title: "Билл Новгинс\nТренер", colShapeEnums: ColShapeEnums.KachalkaBot);

                // Точки где можно будет качаться
                CustomColShape.CreateCylinderColShape(KachalkaPosition[0], 1, 1, 0, ColShapeEnums.KachalkaPoint, 1);
                CustomColShape.CreateCylinderColShape(KachalkaPosition[1], 1, 1, 0, ColShapeEnums.KachalkaPoint, 2);
                CustomColShape.CreateCylinderColShape(KachalkaPosition[2], 1, 1, 0, ColShapeEnums.KachalkaPoint, 3);
                CustomColShape.CreateCylinderColShape(KachalkaPosition[3], 1, 1, 0, ColShapeEnums.KachalkaPoint, 4);
                CustomColShape.CreateCylinderColShape(KachalkaPosition[4], 1, 1, 0, ColShapeEnums.KachalkaPoint, 5);
                CustomColShape.CreateCylinderColShape(KachalkaPosition[5], 1, 1, 0, ColShapeEnums.KachalkaPoint, 6);
                CustomColShape.CreateCylinderColShape(KachalkaPosition[6], 1, 1, 0, ColShapeEnums.KachalkaPoint, 7);
                CustomColShape.CreateCylinderColShape(KachalkaPosition[7], 1, 1, 0, ColShapeEnums.KachalkaPoint, 8);
        }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.KachalkaPoint)]
        public static void KachalkaPoint(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (Main.IHaveDemorgan(player, true)) return;

                if (characterData.AbonimentTime == 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет абонемента в качалку.", 3000);
                    return;
                }

                DateTime NextKachalkaProcess = sessionData.TimingsData.NextKachalkaProcess;
                if (DateTime.Now < NextKachalkaProcess)
                {
                    long ticks = sessionData.TimingsData.NextKachalkaProcess.Ticks - DateTime.Now.Ticks;
                    if (ticks >= 1)
                    {
                        DateTime g = new DateTime(ticks);
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы перезанимались, подождите {g.Second} секунд что бы выполнять упражнения снова.", 1488);
                        return;
                    }
                }

                switch (index)
                {
                    case 1:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[0]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[0]);
                        Trigger.PlayAnimation(player, "amb@prop_human_muscle_chin_ups@male@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    case 2:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[1]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[1]);
                        Trigger.PlayAnimation(player, "amb@prop_human_muscle_chin_ups@male@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    case 3:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        BasicSync.AttachObjectToPlayer(player, NAPI.Util.GetHashKey("prop_barbell_02"), 28422, new Vector3(0, 0, 0), new Vector3(0, 180, 0));
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[2]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[2]);
                        Trigger.PlayAnimation(player, "amb@world_human_muscle_free_weights@male@barbell@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    case 4:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        BasicSync.AttachObjectToPlayer(player, NAPI.Util.GetHashKey("prop_barbell_02"), 28422, new Vector3(0, 0, 0), new Vector3(0, 180, 0));
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[3]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[3]);
                        Trigger.PlayAnimation(player, "amb@world_human_muscle_free_weights@male@barbell@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    case 5:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        BasicSync.AttachObjectToPlayer(player, NAPI.Util.GetHashKey("prop_barbell_02"), 28422, new Vector3(0, 0, 0), new Vector3(0, 180, 0));
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[4]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[4]);
                        Trigger.PlayAnimation(player, "amb@world_human_muscle_free_weights@male@barbell@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    case 6:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        BasicSync.AttachObjectToPlayer(player, NAPI.Util.GetHashKey("prop_barbell_02"), 28422, new Vector3(0, 0, 0), new Vector3(0, 180, 0));
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[5]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[5]);
                        Trigger.PlayAnimation(player, "amb@world_human_muscle_free_weights@male@barbell@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    case 7:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        BasicSync.AttachObjectToPlayer(player, NAPI.Util.GetHashKey("prop_barbell_01"), 64112, new Vector3(0.025, -0.03, 0), new Vector3(0, 90, 0));
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[6]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[6]);
                        Trigger.PlayAnimation(player, "amb@world_human_muscle_free_weights@male@barbell@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    case 8:
                        if (player.IsInVehicle) return;
                        if (sessionData.Following != null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SomebodyYouFollow), 3000);
                            return;
                        }
                        Main.OnAntiAnim(player);
                        BasicSync.AttachObjectToPlayer(player, NAPI.Util.GetHashKey("prop_barbell_01"), 64112, new Vector3(.025, -.03, 0), new Vector3(0, 90, 0));
                        NAPI.Entity.SetEntityPosition(player, KachalkaPosition[7]);
                        NAPI.Entity.SetEntityRotation(player, KachalkaRotation[7]);
                        Trigger.PlayAnimation(player, "amb@world_human_muscle_free_weights@male@barbell@base", "base", 1);
                        Trigger.ClientEvent(player, "keysMinigame.start");
                        return;

                    default:
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Пимздец, ошибка какая то, вас кикнет через 10 секунд, напишите Ale.", 9999999);
                    NAPI.Task.Run(() => {
                        player.Kick();
                    }, 10000);
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Write($"index Exception: {e.ToString()}");
            }
        }

        [RemoteEvent("KachalkaProcessEnd")]
        public void KachalkaProcessEnd(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                Main.OffAntiAnim(player);
                Trigger.StopAnimation(player);
                BasicSync.DetachObject(player);
                BasicSync.DetachObject(player);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы успешно выполнили упражнение!", 3000);

                int rand = new Random().Next(1000, 500000);
                MoneySystem.Wallet.Change(player, rand);

                sessionData.TimingsData.NextKachalkaProcess = DateTime.Now.AddSeconds(5);
            }
            catch (Exception e)
            {
                Log.Write($"KachalkaProcessEnd Exception: {e.ToString()}");
            }
        }
        public static void Perform(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (characterData.AbonimentTime > 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас уже есть абонемент в качалку.", 3000);
                    return;
                }
                Trigger.ClientEvent(player, "openDialog", "KachalkaBuy", "Вы действительно хотите купить абонемент в качалку на 2 часа за 5.000.000$ ?");
            }
            catch (Exception e)
            {
                Log.Write($"Perform Exception: {e.ToString()}");
            }
        }
        public static void AbonimentTimer(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (characterData.AbonimentTime-- <= 0) AbonimentEnd(player);
            }
            catch (Exception e)
            {
                Log.Write($"AbonimentTimer Exception: {e.ToString()}");
            }
        }
        public static void AbonimentEnd(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (sessionData.TimersData.AbonimentTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.AbonimentTimer);
                    sessionData.TimersData.AbonimentTimer = null;
                }
                characterData.AbonimentTime = 0;
                Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "У вас закончился абонемент в качалку.", 3000);

            }
            catch (Exception e)
            {
                Log.Write($"AbonimentEnd Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.KachalkaBot)]
        public static void OpenKachalkaBot(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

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

            player.SelectQuest(new PlayerQuestModel("npc_kachalka", 0, 0, false, DateTime.Now));
            Trigger.ClientEvent(player, "client.quest.open", index, "npc_kachalka", 0, 0, 0);
        }
        [Command("aboniment")]
        public static void CMD_Aboniment(ExtPlayer player)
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
            if (characterData.AbonimentTime == 0)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас нет абонемента в качалку.", 3000);
                return;
            }

            var time = characterData.AbonimentTime / 60;
            var timeS = characterData.AbonimentTime;
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Абонемент действует ещё {time} минут или {timeS} секунд.", 5000);
        }

    }
}