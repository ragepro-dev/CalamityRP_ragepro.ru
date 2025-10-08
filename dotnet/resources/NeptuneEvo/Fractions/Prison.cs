using System;
using System.Collections.Generic;
using GTANetworkAPI;
using NeptuneEvo.Core;
using Calamity.SDK;
using Newtonsoft.Json;
using NeptuneEvo.Chars.Models;
using Localization;
using NeptuneEvo.Functions;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using NeptuneEvo.Table.Models;
using NeptuneEvo.Table.Tasks.Models;
using NeptuneEvo.Table.Tasks.Player;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;

namespace NeptuneEvo.Fractions
{
    class Prison : Script
    {
        private static readonly nLog Log = new nLog("Fractions.Prison");

        private static int PedSecretaryId = 0;

        public static Dictionary<string, (string, string)> WantedVehicles = new Dictionary<string, (string, string)>();

        public static Dictionary<ExtPlayer, ExtBlip> PrisonCalls = new Dictionary<ExtPlayer, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> PrisonHouseCalls = new Dictionary<int, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> PrisonCarsCalls = new Dictionary<int, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> PrisonSafesCalls = new Dictionary<int, ExtBlip>();//ToDoe

        public static Vector3 ArrestPosition = new Vector3(1687.8700, 2587.1000, 45.908062);
	    public static Vector3 VorotaPosition = new Vector3(1820.43, 2604.76, 44.58);
	    public static Vector3 VorotaExitPosition = new Vector3(1816.6012, 2602.7188, 44.58);
        public static Vector3 VorotaExitPosition2 = new Vector3(1816.6012, 2602.7188, 45.48);
        public static Vector3 GunsPosition = new Vector3(1838.6055, 2582.9734, 45.890823);
        public static Vector3 CloakroomPosition = new Vector3(1834.5005, 2571.7993, 45.890804);
        //private static Vector3 CloakroomSpecialPosition = new Vector3(-463.5043, -999.32587, -230.68949);
        public static Vector3 PrisonPosition = new Vector3(1697.0002, 2444.2896, 45.602943);
        public static Vector3 ExitPrisonPosition = new Vector3(1846.6996, 2587.4607, 45.67207);
        private static Vector3 StockPosition = new Vector3(1834.1772, 2576.5527, 45.890778);
        //private static Vector3 VehicleBoostPosition = new Vector3(1408.2571, -183.5331, -409.280865);//463.32733, -1019.0836, 28.10166
        private static Vector3 VehicleRepairPosition = new Vector3(1838.4441, 2560.3896, 45.671993);

        public static Vector3 PrisonTrevoga = new Vector3(1778.648, 2564.3662, 45.574123);


        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Main.CreateBlip(new Main.BlipData(768, "Федеральная тюрьма", GunsPosition, 38, true));

                // Склад
                CustomColShape.CreateCylinderColShape(StockPosition, 1, 2, 0, ColShapeEnums.FractionPrison, 10);
                NAPI.Marker.CreateMarker(1, StockPosition - new Vector3(0, 0, 1.05), new Vector3(), new Vector3(), 0.80f, new Color(255, 255, 255, 220));
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("Склад"), new Vector3(StockPosition.X, StockPosition.Y, StockPosition.Z + 0.2), 5F, 0.5F, 0, new Color(255, 255, 255));

                // Ворота тюрьмы - вьезд
                CustomColShape.CreateCylinderColShape(VorotaPosition, 1, 1, 0, ColShapeEnums.VorotaPrison, 0);
                NAPI.Marker.CreateMarker(1, VorotaPosition - new Vector3(0, 0, 0.27), new Vector3(), new Vector3(), 0.80f, new Color(255, 255, 255, 220));

                // Ворота тюрьмы - выезд
                CustomColShape.CreateCylinderColShape(VorotaExitPosition2, 1, 1, 0, ColShapeEnums.VorotaPrison, 0);
                NAPI.Marker.CreateMarker(1, VorotaExitPosition - new Vector3(0, 0, 0.27), new Vector3(), new Vector3(), 0.80f, new Color(255, 255, 255, 220));

                // Тюрьма
                CustomColShape.CreateCylinderColShape(PrisonPosition, 240, 20, 0, ColShapeEnums.FractionPrisonPosition, 3);

                // Кнопка тревоги
                CustomColShape.CreateCylinderColShape(PrisonTrevoga, 1, 1, 0, ColShapeEnums.FractionPrison, 3);
                NAPI.Marker.CreateMarker(1, PrisonTrevoga - new Vector3(0, 0, 1.05), new Vector3(), new Vector3(), 0.80f, new Color(255, 255, 255, 220));
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Кнопка тревоги"), new Vector3(PrisonTrevoga.X, PrisonTrevoga.Y, PrisonTrevoga.Z + 0.2), 5F, 0.3F, 0, new Color(255, 255, 255), true);

                // Туалеты
                CustomColShape.CreateCylinderColShape(new Vector3(1703.71, 2459.19, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1703.71, 2459.19, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1705.2, 2459.22, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1705.2, 2459.22, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1706.97, 2459.19, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1706.97, 2459.19, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1708.42, 2459.18, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1708.42, 2459.18, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1710.13, 2459.18, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1710.13, 2459.18, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1703.58, 2457.18, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1703.58, 2457.18, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1705.28, 2457.22, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1705.28, 2457.22, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1706.94, 2457.19, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1706.94, 2457.19, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1708.53, 2457.18, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1708.53, 2457.18, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                CustomColShape.CreateCylinderColShape(new Vector3(1710.09, 2457.2, 44.8), 1, 1, 0, ColShapeEnums.Prison_MiniGame, 0);
                NAPI.Marker.CreateMarker(1, new Vector3(1710.09, 2457.2, 44.8), new Vector3(), new Vector3(), 0.70f, new Color(255, 255, 255, 220));

                // Оформление
                CustomColShape.CreateCylinderColShape(ArrestPosition, 1, 1, 0, ColShapeEnums.Server_prison, 0);
                CustomColShape.CreateCylinderColShape(ArrestPosition, 1, 1, 0, ColShapeEnums.FractionPrisonArrest, 3);
                NAPI.Marker.CreateMarker(1, ArrestPosition - new Vector3(0, 0, 1.05), new Vector3(), new Vector3(), 0.80f, new Color(237, 194, 21, 220));
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("Оформление"), new Vector3(ArrestPosition.X, ArrestPosition.Y, ArrestPosition.Z + 0.2), 5F, 0.5F, 0, new Color(255, 255, 255));

                // Раздевалка
                CustomColShape.CreateCylinderColShape(CloakroomPosition, 1, 2, 0, ColShapeEnums.FractionPrison, 2);
                NAPI.Marker.CreateMarker(30, CloakroomPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                /*CustomColShape.CreateCylinderColShape(CloakroomSpecialPosition, 1, 2, 0, ColShapeEnums.FractionPrison, 3);
                NAPI.Marker.CreateMarker(30, CloakroomSpecialPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));*/

                /*CustomColShape.CreateCylinderColShape(PrisonCheckpoints[7], 1, 2, 0, ColShapeEnums.FractionPrison, 4);
                CustomColShape.CreateCylinderColShape(StockPosition, 1, 2, 0, ColShapeEnums.FractionPrison, 5);
                NAPI.Marker.CreateMarker(1, StockPosition - new Vector3(0, 0, 1.05), new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));*/

                /*CustomColShape.CreateCylinderColShape(VehicleBoostPosition, 3, 5, 1, ColShapeEnums.FractionPrison, 6);
                NAPI.Marker.CreateMarker(44, VehicleBoostPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220), dimension: 1);*/

                // Ремонт
                CustomColShape.CreateCylinderColShape(VehicleRepairPosition, 3, 5, 0, ColShapeEnums.FractionPrison, 9); // repair
                NAPI.Marker.CreateMarker(1, new Vector3(VehicleRepairPosition.X, VehicleRepairPosition.Y, VehicleRepairPosition.Z - 1.75), new Vector3(), new Vector3(), 3f, new Color(255, 255, 255, 220));
                NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Ремонт наземного транспорта"), VehicleRepairPosition, 5F, 0.3F, 0, new Color(255, 255, 255));

                Ped ped = PedSystem.Repository.CreateQuest("s_m_y_cop_01", new Vector3(-15401.612, 1563.6086, -80f), 89.897484f, title: "Офицер Энтони\nДежурный", colShapeEnums: ColShapeEnums.FracPrison);
                PedSecretaryId = ped.Value;

                PedSystem.Repository.CreateQuest("s_m_m_fibsec_01", GunsPosition, 138.69058f, title: "Агент Роберт\nВыдача оружия", colShapeEnums: ColShapeEnums.FracPrison);
                PedSystem.Repository.CreateQuest("s_f_y_cop_01", new Vector3(1835.6783, 2586.5286, 45.890835), -2.22839f, title: "Офицер Муро\nВызвать сотрудника", colShapeEnums: ColShapeEnums.CallPrisonMember);
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.CallPrisonMember)]
        public static void OpenCallPrisonMemberDialog(ExtPlayer player, int _)
        {
            try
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

                Trigger.ClientEvent(player, "openDialog", "CallPrisonMemberDialog", LangFunc.GetText(LangType.Ru, DataName.AreYouWantToCallGov));
            }
            catch (Exception e)
            {
                Log.Write($"OpenCallPrisonMemberDialog Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.FracPrison)]
        public static void Open(ExtPlayer player, int index)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;
            var fractionData = player.GetFractionData();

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
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.PRISON)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не сотрудник федеральной тюрьмы.", 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                if (!sessionData.WorkData.OnDuty)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                    return;
                }
                OpenPoliceGunMenu(player);
                return;
        }
        [Interaction(ColShapeEnums.Prison_MiniGame)]
        private void Prison_MiniGame(ExtPlayer player)
        {
            var sessionData = player.GetSessionData();
            if (sessionData == null)
                return;

            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;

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
            if (characterData.ArrestType == 0)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не отбываете срок в тюрьме.", 3000);
                return;
            }
                Main.OnAntiAnim(player);
                Trigger.PlayAnimation(player, "missfbi_s4mop", "clean_mop_back_player", 1);
            NAPI.Task.Run(() => {
                Main.OffAntiAnim(player);
                Trigger.StopAnimation(player);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы успешно почистили туалет.", 3000);

                MoneySystem.Wallet.Change(player, 3000);
                characterData.ArrestTime -= 15;
            }, 5000);
            return;
        }
        public static void Perform(ExtPlayer player)
        {
            var characterData = player.GetCharacterData();
            if (characterData == null) return;
            InventoryItemData Bags = Chars.Repository.GetItemData(player, "accessories", 8);
            if (Bags.ItemId != ItemId.BagWithDrill && Bags.ItemId != ItemId.BagWithMoney)
            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoBagDrillMoney), 3000);
                return;
            }
            Chars.Repository.RemoveIndex(player, "accessories", 8);
            MoneySystem.Wallet.Change(player, Main.PoliceAward);
            GameLog.Money($"server", $"player({characterData.UUID})", Main.PoliceAward, $"PrisonAward");
            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Reward, Main.PoliceAward), 3000);
            return;
        }

        [ServerEvent(Event.PlayerExitVehicle)]
        public void Event_OnPlayerExitVehicle(ExtPlayer player, Vehicle vehicle)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.VehicleSeat != (int)VehicleSeat.Driver || player.VehicleSeat != (int)VehicleSeat.RightFront) return;
                if (!Configs.IsFractionPolic(player.GetFractionId())) return;
                Trigger.ClientEvent(player, "closePc");
            }
            catch (Exception e)
            {
                Log.Write($"Event_OnPlayerExitVehicle Exception: {e.ToString()}");
            }
        }

        public static string OnCallPrison(ExtPlayer player, string reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null)
                    return "Что то не так :-(";
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return "Что то не так :-(";
                if (PrisonCalls.ContainsKey(player))
                    return "Вы уже сделали вызов";

                if (Manager.FractionMembersCount(new[] { (int)Models.Fractions.PRISON, (int)Models.Fractions.FIB, (int)Models.Fractions.SHERIFF }) == 0)
                    return LangFunc.GetText(LangType.Ru, DataName.NoPoliceNear);

                if (characterData.AdminLVL == 0 && DateTime.Now < sessionData.TimingsData.NextCallPolice)
                    return LangFunc.GetText(LangType.Ru, DataName.AlreadyCallPolice);

                if (characterData.Unmute > 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouMutedMins, characterData.Unmute / 60), 3000);
                    return "К сожалению, мы не можем принять ваш вызов :(";
                }

                sessionData.TimingsData.NextCallPolice = DateTime.Now.AddMinutes(7);

                var blip = (ExtBlip)NAPI.Blip.CreateBlip(0, player.Position, 1, 70, $"Prison Call from {player.Name.Replace('_', ' ')} [{player.Value}]", 0, 0, true, 0, 0);
                blip.Transparency = 0;
                PrisonCalls.Add(player, blip);

                NAPI.Task.Run(() =>
                {
                    try
                    {
                        Selecting.onPlayerDisconnectedhandler(player);
                    }
                    catch (Exception e)
                    {
                        Log.Write($"OnCallPrison Task Exception: {e.ToString()}");
                    }
                }, 60000);

                foreach (var foreachPlayer in Character.Repository.GetPlayers())
                {
                    var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                    if (foreachMemberFractionData == null)
                        continue;

                    if (!Configs.IsFractionPolic(foreachMemberFractionData.Id))
                        continue;

                    Trigger.ClientEvent(foreachPlayer, "changeBlipAlpha", blip, 255);
                }
                //Manager.sendFractionMessage((int) Models.Fractions.Models.Fractions.Prison, $"Поступил вызов от ({player.Value}) - {reason}");
                Manager.sendFractionMessage((int)Models.Fractions.PRISON, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);
                //Manager.sendFractionMessage(9, $"Поступил вызов от ({player.Value}) - {reason}");
                Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);
                Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);

                if (characterData.Gender)
                    Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.HeCallPolice));
                else
                    Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.SheCallPolice));

                return "Вызов принят";
            }
            catch (Exception e)
            {
                Log.Write($"OnCallPrison Exception: {e.ToString()}");
            }
            return "Что то не так :-(";
        }

        public static void acceptCall(ExtPlayer player, int id)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var fracId = player.GetFractionId();

                if (!sessionData.WorkData.OnDuty && Manager.FractionTypes[fracId] == FractionsType.Gov)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                    return;
                }

                ExtPlayer target = Main.GetPlayerByID(id);

                if (target != null && target.IsCharacterData() && PrisonCalls.ContainsKey(target))
                {
                    Blip blip = PrisonCalls[target];
                    if (blip != null && blip.Exists) Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_", " "), target.Value));
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_", " "), target.Value), true);
                        player.AddTableScore(TableTaskId.Item5);
                    }

                    Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouCallAccepted, player.Value), 3000);
                }
                else if (PrisonHouseCalls.ContainsKey(id))
                {
                    Blip blip = PrisonHouseCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "changeBlipAlpha", blip, 255);
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} принял вызов из дома №{id}.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} принял вызов из дома №{id}", true);
                        player.AddTableScore(TableTaskId.Item5);
                    }
                }
                else if (PrisonCarsCalls.ContainsKey(id))
                {
                    Blip blip = PrisonCarsCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "changeBlipAlpha", blip, 255);
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} принял вызов сигнализации машины №{id}.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} принял вызов сигнализации машины №{id}", true);
                        player.AddTableScore(TableTaskId.Item5);
                        player.AddTableScore(TableTaskId.Item8);
                    }
                }
                else if (PrisonSafesCalls.ContainsKey(id))
                {
                    Blip blip = PrisonSafesCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} принял вызов по ограблению сейфа.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} принял вызов по ограблению сейфа.", true);
                        player.AddTableScore(TableTaskId.Item5);
                        player.AddTableScore(TableTaskId.Item7);
                    }
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindCall), 3000);
            }
            catch (Exception e)
            {
                Log.Write($"acceptCall Exception: {e.ToString()}");
            }
        }

        public static void PlayerSoloArrest(ExtPlayer player)
        {
            try
            {
                if (!FunctionsAccess.IsWorking("PlayerSoloArrest"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (characterData.ArrestTime != 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouAlreadyInPrison), 3000);
                    return;
                }
                else if (characterData.WantedLVL == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouNotWanted), 3000);
                    return;
                }
                else if (Main.IHaveDemorgan(player, true)) return;

                player.Eval($"mp.game.audio.playSoundFrontend(-1, \"Mission_Pass_Notify\", \"DLC_HEISTS_GENERAL_FRONTEND_SOUNDS\", true);");

                characterData.ArrestTime = Convert.ToInt32(((characterData.WantedLVL.Level >= 5) ? 3600 : (characterData.WantedLVL.Level * 10 * 60)) / 2);

                if (player.Position.DistanceTo(PrisonPosition) <= 150) characterData.ArrestType = 3;

                int minutes = Convert.ToInt32(characterData.ArrestTime / 60);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouArrested, minutes), 3000);

                FractionCommands.arrestPlayer(player);

                Manager.sendFractionMessage((int)Models.Fractions.PRISON, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceSdalsya, player.Name, minutes), true);
                Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceSdalsya, player.Name, minutes), true);
                Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceSdalsya, player.Name, minutes), true);
                Fractions.Table.Logs.Repository.AddLogs(player, FractionLogsType.Arrest, $"{player.Name} ({characterData.UUID}) сдался с поличным и был посажен в КПЗ на {minutes} минут.");
            }
            catch (Exception e)
            {
                Log.Write($"PlayerSoloArrest Exception: {e.ToString()}");
            }
        }

        public static readonly Dictionary<ItemId, int> IllegalsItems = new Dictionary<ItemId, int>
        {
            { ItemId.Drugs, 2 },
            { ItemId.BagWithDrill, 1000 },
            { ItemId.Lockpick, 15 },
            { ItemId.ArmyLockpick, 75 },
            { ItemId.Cuffs, 25 },
            { ItemId.Pocket, 25 },
            { ItemId.Pistol, 36 },
            { ItemId.SNSPistol, 34 },
            { ItemId.CeramicPistol, 38 },
            { ItemId.HeavyPistol, 72 },
            { ItemId.VintagePistol, 40 },
            { ItemId.Pistol50, 55 },
            { ItemId.DoubleBarrelShotgun, 91 },
            { ItemId.SawnOffShotgun, 99 },
            { ItemId.PumpShotgun, 122 },
            { ItemId.MicroSMG, 115 },
            { ItemId.SMGMk2, 190 },
            { ItemId.MachinePistol, 108 },
            { ItemId.MiniSMG, 122 },
            { ItemId.CombatPDW, 180 },
            { ItemId.CompactRifle, 207 },
            { ItemId.AssaultRifle, 215 },
            { ItemId.PistolMk2, 41 },
            { ItemId.SNSPistolMk2, 38 },
            { ItemId.PumpShotgunMk2, 148 },
            { ItemId.SweeperShotgun, 76 },
            { ItemId.Gusenberg, 495 },
            { ItemId.AssaultRifleMk2, 247 },
            { ItemId.BullpupRifle, 400 },
            { ItemId.CombatPistol, 45 },
            { ItemId.CarbineRifle, 220 },
            { ItemId.CombatRifle, 220 },
            { ItemId.StunGun, 99 },
            { ItemId.APPistol, 305 },
            { ItemId.BullpupShotgun, 144 },
            { ItemId.AssaultShotgun, 495 },
            { ItemId.SMG, 160 },
            { ItemId.AssaultSMG, 190 },
            { ItemId.AdvancedRifle, 300 },
            { ItemId.CarbineRifleMk2, 280 },
            { ItemId.MilitaryRifle, 280 },
            { ItemId.TacticalRifle, 280 },
            { ItemId.HeavyRifle, 280 },
            { ItemId.PrecisionRifle, 280 },
            { ItemId.CombatShotgun, 280 },
            { ItemId.Nightstick, 10 },
            { ItemId.HeavyShotgun, 550 },
            { ItemId.CombatMGMk2, 1000 },
            { ItemId.BullpupRifleMk2, 250 },
            { ItemId.HeavySniper, 2500 },
            { ItemId.MarksmanRifleMk2, 3000 },
            { ItemId.CombatMG, 1000 },
            { ItemId.SpecialCarbine, 330 },
            { ItemId.SpecialCarbineMk2, 350 },
            { ItemId.SniperRifle, 9000 },
            { ItemId.Revolver, 223 },
            { ItemId.MarksmanRifle, 10000 },
            { ItemId.DoubleAction, 5000 },
            { ItemId.Musket, 5000 },
            { ItemId.NavyRevolver, 7500 },
            { ItemId.HeavySniperMk2, 12500 },
            { ItemId.RevolverMk2, 4500 },
            { ItemId.MG, 5000 },
            { ItemId.BodyArmor, 50 },
            //{ ItemId.PistolAmmo, 1 },
            //{ ItemId.SMGAmmo, 1 },
            //{ ItemId.RiflesAmmo, 1 },
            //{ ItemId.SniperAmmo, 1 },
            //{ ItemId.ShotgunsAmmo, 1 }
        };

        public static readonly Dictionary<int, int> WeaponsMaxHP = new Dictionary<int, int>
        {
            /* Pistols */
            { 100, 300 },
            { 101, 300 },
            { 102, 300 },
            { 103, 300 },
            { 104, 300 },
            { 105, 300 },
            { 106, 300 },
            { 107, 300 },
            { 108, 300 },
            { 109, 300 },
            { 110, 300 },
            { 111, 300 },
            { 112, 400 },
            { 113, 400 },
            { 114, 400 },
            /* SMG */
            { 115, 1000 },
            { 116, 1000 },
            { 117, 1000 },
            { 118, 1000 },
            { 119, 1000 },
            { 120, 1000 },
            { 121, 1000 },
            { 122, 1000 },
            { 123, 1000 },
            { 124, 1200 },
            { 125, 1500 },
            /* Rifles */
            { 126,  2000},
            { 127,  2000},
            { 128,  2000},
            { 129,  2000},
            { 130,  2000},
            { 131,  2000},
            { 132,  3000},
            { 133,  3000},
            { 134,  3000},
            { 135,  3000},
            { 266,  3000},
            /* Sniper */
            { 136,  150},
            { 137,  150},
            { 138,  150},
            { 139,  300},
            { 140,  300},
            /* Shotguns */
            { 141, 300},
            { 142, 300},
            { 143, 300},
            { 144, 300},
            { 145, 300},
            { 146, 300},
            { 147, 300},
            { 148, 300},
            { 149, 400},
            /* NEW WEAPONS */
            { 150, 9999},
            { 151, 9999},
            { 152, 9999},
            { 153, 9999},
            { 154, 9999},
            { 155, 9999},
            { 156, 9999},
            { 157, 9999},
            { 158, 9999},
            { 159, 9999},
            { 160, 9999},
            { 161, 9999},
            { 162, 9999}
        };

        public static void TakeIllegalStuff(ExtPlayer player)
        {
            try
            {
                if (!FunctionsAccess.IsWorking("TakeIllegalStuff"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                string locationName = $"char_{characterData.UUID}";
                int rewardSumm = 0;

                if (Chars.Repository.ItemsData.ContainsKey(locationName))
                {
                    foreach (string Location in Chars.Repository.ItemsData[locationName].Keys)
                    {
                        //if (Location == "fastSlots") continue;
                        foreach (KeyValuePair<int, InventoryItemData> itemData in Chars.Repository.ItemsData[locationName][Location])
                        {
                            if (Location == "inventory" || Location == "fastSlots")
                            {
                                if (itemData.Value.ItemId == ItemId.Debug || itemData.Value.ItemId == ItemId.Wrench || itemData.Value.ItemId == ItemId.Flashlight || itemData.Value.ItemId == ItemId.Ball || itemData.Value.ItemId == ItemId.Bag) continue;

                                if (itemData.Value.Data.Contains("_") && WeaponsMaxHP.ContainsKey((int)itemData.Value.ItemId))
                                {
                                    int weaponHP = Convert.ToInt32(itemData.Value.Data.Split("_")[1]);
                                    int condition = Convert.ToInt32(((double)weaponHP / WeaponsMaxHP[(int)itemData.Value.ItemId]) * 100);
                                    if (condition < 20) continue;
                                }

                                InventoryItemData item = itemData.Value;
                                if (IllegalsItems.ContainsKey(item.ItemId))
                                {
                                    if (item.ItemId == ItemId.PistolAmmo || item.ItemId == ItemId.SMGAmmo || item.ItemId == ItemId.RiflesAmmo || item.ItemId == ItemId.SniperAmmo || item.ItemId == ItemId.ShotgunsAmmo) rewardSumm += IllegalsItems[item.ItemId] * item.Count;
                                    else if (item.ItemId == ItemId.Drugs)
                                    {
                                        int dCount = Chars.Repository.getCountItem($"char_{characterData.UUID}", ItemId.Drugs, bagsToggled: false);
                                        rewardSumm += IllegalsItems[item.ItemId] * dCount;
                                    }
                                    else rewardSumm += IllegalsItems[item.ItemId];
                                }
                            }
                        }
                    }
                }

                if (rewardSumm > 0)
                {
                    Chars.Repository.RemoveAllIllegalStuff(player, IsRemoveBag: false);
                    MoneySystem.Wallet.Change(player, rewardSumm);
                    GameLog.Money($"server", $"player({characterData.UUID})", rewardSumm, $"TakeIllegalStuff({rewardSumm})");
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucSdalNelegal, rewardSumm), 3000);
                    Manager.sendFractionMessage((int)Models.Fractions.PRISON, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.SdalNelegal, player.Name, rewardSumm), true);
                    Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.SdalNelegal, player.Name, rewardSumm), true);
                    Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.SdalNelegal, player.Name, rewardSumm), true);
                }
                else
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoNelegal), 3000);
                }
            }
            catch (Exception e)
            {
                Log.Write($"TakeIllegalStuff Exception: {e.ToString()}");
            }
        }

        public static void Event_PlayerDeath(ExtPlayer player, ExtPlayer killer, uint reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (sessionData.WorkData.OnDuty && sessionData.InCpMode)
                {
                    Manager.SetSkin(player);
                    sessionData.InCpMode = false;
                }
            }
            catch (Exception e)
            {
                Log.Write($"Event_PlayerDeath Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.FractionPrison)]
        public static void OnFractionPolic(ExtPlayer player, int interact)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;


                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.PRISON)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы не сотрудник федеральной тюрьмы.", 3000);
                    return;
                }

                switch (interact)
                {
                    case 2:
                        FractionClothingSets.OpenFractionClothingSetsMenu(player);
                        return;
                    case 3:
                    if (!player.IsCharacterData()) return;
                        if (fractionData.Id != (int) Models.Fractions.PRISON) return;
                        if (!player.IsFractionAccess(RankToAccess.Warg)) return;
                        string message = "";
                        is_warg = !is_warg;
                        Trigger.ClientEventForAll("alarm", "PRISON_ALARMS", is_warg);
                        if (is_warg)
                        {
                            message = LangFunc.GetText(LangType.Ru, DataName.EnableWargPRISON, player.Name);
                            GameLog.FracLog(fractionData.Id, player.GetUUID(), -1, player.Name, "-1", "enableWarg");
                        }
                        else
                        {
                            message = LangFunc.GetText(LangType.Ru, DataName.DisableWargPRISON, player.Name);
                            GameLog.FracLog(fractionData.Id, player.GetUUID(), -1, player.Name, "-1", "disableWarg");
                        }
                        
                        foreach (var foreachPlayer in Character.Repository.GetPlayers())
                        {
                            var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                            if (foreachMemberFractionData == null) continue;
                            
                            if (foreachMemberFractionData.Id == (int) Models.Fractions.PRISON) 
                                Notify.Send(foreachPlayer, NotifyType.Warning, NotifyPosition.BottomCenter, message, 3000);
                        }
                        return;
                    /*case 3:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!is_warg)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoEmergency), 3000);
                            return;
                        }
                        OpenSpecialPoliceMenu(player);
                        return;*/
                    /*case 5:
                        if (characterData.Licenses[6])
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У Вас уже есть лицензия на оружие", 3000);
                            return;
                        }
                        if (!MoneySystem.Wallet.Change(player, -30000))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У Вас недостаточно средств.", 3000);
                            return;
                        }
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы купили лицензию на оружие", 3000);
                        characterData.Licenses[6] = true;
                        //Chars.Repository.PlayerStats(player);
                        return;*/
                    case 5:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!fractionData.IsOpenGunStock)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.Warehouse2Closed), 3000);
                            return;
                        }
                        if (!player.IsFractionAccess(RankToAccess.OpenWeaponStock)) return;
                        sessionData.OnFracStock = 17;
                        Chars.Repository.LoadOtherItemsData(player, "Fraction", "17", 5, Chars.Repository.InventoryMaxSlots["Fraction"]);
                        return;
                    case 10:
                        if (!player.IsFractionAccess(RankToAccess.OpenWeaponStock)) return;
                        sessionData.OnFracStock = 17;
                        if (sessionData.OnFracStock == 0)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NotOnSkladPoint), 3000);
                            return;
                        }

                        fractionData = player.GetFractionData();
                        if (fractionData == null)
                            return;

                        if (fractionData.Id != sessionData.OnFracStock)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.ClubNotInFraction, Manager.GetName(sessionData.OnFracStock)), 3000);
                            return;
                        }
                        if (!fractionData.IsOpenStock)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                            return;
                        }
                        OpenFracStockMenu(player);
                        return;
                    case 6:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!player.IsInVehicle || (player.Vehicle.Model != NAPI.Util.GetHashKey("Prison") &&
                            player.Vehicle.Model != NAPI.Util.GetHashKey("Prison2") && player.Vehicle.Model != NAPI.Util.GetHashKey("Prison3") && player.Vehicle.Model != NAPI.Util.GetHashKey("Prison4")))
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustCarPolice), 3000);
                            return;
                        }
                        player.Vehicle.SetSharedData("BOOST", 20);
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CarBoost), 3000);
                        return;
                    case 9:
                        if (!sessionData.WorkData.OnDuty)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustWorkDay), 3000);
                            return;
                        }
                        if (!player.IsInVehicle)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustInCar), 3000);
                            return;
                        }
                        if (player.Vehicle.Class == 15 || player.Vehicle.Class == 16)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.RepairFlatVeh), 3000);
                            return;
                        }
                        if (DateTime.Now < Main.NextFixcarPoliceVeh)
                        {
                            long ticks = Main.NextFixcarPoliceVeh.Ticks - DateTime.Now.Ticks;
                            if (ticks <= 0) return;
                            DateTime g = new DateTime(ticks);
                            if (g.Hour >= 1) Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NextRepair1h, g.Hour, g.Minute, g.Second), 3000);
                            else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NextRepair, g.Minute, g.Second), 3000);
                            return;
                        }
                        var vehicle = (ExtVehicle)player.Vehicle;
                        var vehicleLocalData = vehicle.GetVehicleLocalData();
                        if (vehicleLocalData != null)
                        {
                            if (vehicleLocalData.Access == VehicleAccess.Fraction && vehicleLocalData.Fraction == (int)Models.Fractions.PRISON)
                            {
                                Main.NextFixcarPoliceVeh = DateTime.Now.AddMinutes(3);
                                VehicleManager.RepairCar(vehicle);
                                Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.RepairedVeh));
                                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucRepairVeh), 3000);
                            }
                            else
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.MustCarPolice), 3000);
                                return;
                            }
                        }
                        return;
                    default:
                        // Not supposed to end up here. 
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Write($"OnFractionPolic Exception: {e.ToString()}");
            }
        }

        #region shapes
        [Interaction(ColShapeEnums.FractionPrisonPosition, In: true)]
        public static void InFractionPrisonPosition(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
            }
            catch (Exception e)
            {
                Log.Write($"InFractionPrisonPosition Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.FractionPrisonPosition, Out: true)]
        public static void OutFractionPrisonPosition(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (characterData.ArrestTime != 0) player.Position = PrisonPosition;
            }
            catch (Exception e)
            {
                Log.Write($"OutFractionPrisonPosition Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.FractionPrisonArrest, In: true)]
        public static void InFractionPrisonArrest(ExtPlayer player, int index)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                sessionData.InArrestArea = index;
            }
            catch (Exception e)
            {
                Log.Write($"InFractionPrisonArrest Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.FractionPrisonArrest, Out: true)]
        public static void OutFractionPrisonArrest(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                sessionData.InArrestArea = -1;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
            }
            catch (Exception e)
            {
                Log.Write($"OutFractionPrisonArrest Exception: {e.ToString()}");
            }
        }
        private static bool VorotaPrison = false;

        [Interaction(ColShapeEnums.VorotaPrison)]
        public static void Vorota_Prison(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.PRISON) return;

                if (VorotaPrison)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Ворота закрыты.", 3000);
                    Trigger.ClientEvent(player, "client.jail.close.gate");
                    return;
                }

                Trigger.ClientEvent(player, "client.jail.open.gate");
                Commands.RPChat("sme", player, $"открыл" + $" ворота в федеральную тюрьму на 15 секунд.");
                VorotaPrison = true;

                NAPI.Task.Run(() => {
                    Trigger.ClientEvent(player, "client.jail.close.gate");
                    VorotaPrison = false;
                }, 15000);
            }
            catch (Exception e)
            {
                Log.Write($"Vorota_Prison Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.Server_prison)]
        public static void server_prison(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                Trigger.ClientEvent(player, "client.jail.form");
            }
            catch (Exception e)
            {
                Log.Write($"server_prison Exception: {e.ToString()}");
            }
        }
        #endregion
        [RemoteEvent("server_prison_form")]
        public void server_prison_form(ExtPlayer player, int localId, string article, int time)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (!player.IsCharacterData()) return;

                FractionCommands.arrestTarget(player, Main.GetPlayerByID(localId), time, article);
            }
            catch (Exception e)
            {
                Log.Write($"server_prison_form Exception: {e.ToString()}");
            }
        }
        [RemoteEvent("server.jail.form.close.menu")]
        public void server_jail_form_close_menu(ExtPlayer player)
        {
            try
            {
                Trigger.ClientEvent(player, "client.jail.form.close");
            }
            catch (Exception e)
            {
                Log.Write($"server_jail_form_close_menu Exception: {e.ToString()}");
            }
        }
        public static void onPlayerDisconnectedhandler(ExtPlayer player, DisconnectionType type, string reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (!player.IsCharacterData()) return;
                if (sessionData.TimersData.ArrestTimer != null)
                {
                    Timers.Stop(sessionData.TimersData.ArrestTimer);
                    sessionData.TimersData.ArrestTimer = null;
                }
                if (sessionData.Following != null)
                {
                    var target = sessionData.Following;
                    var targetSessionData = target.GetSessionData();
                    if (targetSessionData != null) targetSessionData.Follower = null;
                }
                if (sessionData.Follower != null)
                {
                    var target = sessionData.Follower;
                    var targetSessionData = target.GetSessionData();
                    if (targetSessionData != null)
                    {
                        targetSessionData.Following = null;
                        Trigger.ClientEvent(target, "follow", false);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDisconnectedhandler Exception: {e.ToString()}");
            }
        }

        public static void setPlayerWantedLevel(ExtPlayer player, WantedLevel wantedlevel)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                characterData.WantedLVL = wantedlevel;
                if (wantedlevel != null)
                    Trigger.ClientEvent(player, "client.charStore.Wanted", wantedlevel.Level);
                else
                    Trigger.ClientEvent(player, "client.charStore.Wanted", 0);
            }
            catch (Exception e)
            {
                Log.Write($"setPlayerWantedLevel Exception: {e.ToString()}");
            }
        }

        public static bool is_warg = false;

        #region menus
        public static void OpenPoliceGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Manager.OpenFractionSM(player, "prison");
            }
            catch (Exception e)
            {
                Log.Write($"OpenPoliceGunMenu Exception: {e.ToString()}");
            }
        }

        public static void OpenFracStockMenu(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null)
                    return;

                var fractionData = player.GetFractionData();
                if (fractionData == null)
                    return;

                var counter = new List<string>
                {
                    fractionData.Money.ToString(),
                    fractionData.MedKits.ToString(),
                    fractionData.Drugs.ToString(),
                    fractionData.Materials.ToString(),
                    Chars.Repository.getCountToStockItems($"Fraction_{fractionData.Id}"),
                };

                string json = JsonConvert.SerializeObject(counter);
                Manager.Log.Debug(json);
                Trigger.ClientEvent(player, "openStock", json);
                sessionData.IsOrgStockActive = false;
            }
            catch (Exception e)
            {
                Manager.Log.Write($"OpenFracStockMenu Exception: {e.ToString()}");
            }
        }
        #endregion
    }
}
