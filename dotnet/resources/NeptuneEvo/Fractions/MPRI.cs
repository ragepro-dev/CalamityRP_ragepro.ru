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
    class MPRI : Script
    {
        private static readonly nLog Log = new nLog("Fractions.MPRI");

        //private static int PedSecretaryId = 0;

        public static Dictionary<string, (string, string)> WantedVehicles = new Dictionary<string, (string, string)>();

        public static Dictionary<ExtPlayer, ExtBlip> MPRICalls = new Dictionary<ExtPlayer, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> MPRIHouseCalls = new Dictionary<int, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> MPRICarsCalls = new Dictionary<int, ExtBlip>();//ToDo
        public static Dictionary<int, ExtBlip> MPRISafesCalls = new Dictionary<int, ExtBlip>();//ToDoe

        public static Vector3 GunsPosition = new Vector3(-1866.2356, 2065.1746, 135.43448);
        public static Vector3 CloakroomPosition = new Vector3(-1887.2872, 2070.2747, 145.57397);


        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Main.CreateBlip(new Main.BlipData(487, "MPRI International", GunsPosition, 40, true));

                // ����������
                CustomColShape.CreateCylinderColShape(CloakroomPosition, 1, 2, 0, ColShapeEnums.FractionMPRI, 2);
                NAPI.Marker.CreateMarker(30, CloakroomPosition, new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220));

                PedSystem.Repository.CreateQuest("s_m_m_ciasec_01", GunsPosition, 155.87929f, title: "������� ����� MPRI\n������ ������", colShapeEnums: ColShapeEnums.FracMPRI);
                PedSystem.Repository.CreateQuest("s_m_m_chemsec_01", new Vector3(-1874.5651, 2032.8473, 139.68544), -81.51429f, title: "����� MPRI\n������� ����������", colShapeEnums: ColShapeEnums.CallMPRIMember);
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.CallMPRIMember)]
        public static void OpenCallMPRIMemberDialog(ExtPlayer player, int _)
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

                Trigger.ClientEvent(player, "openDialog", "CallMPRIMemberDialog", LangFunc.GetText(LangType.Ru, DataName.AreYouWantToCallGov));
            }
            catch (Exception e)
            {
                Log.Write($"OpenCallMPRIMemberDialog Exception: {e.ToString()}");
            }
        }

        [Interaction(ColShapeEnums.FracMPRI)]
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
            if (fractionData == null || fractionData.Id != (int)Models.Fractions.MPRI)

            {
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "�� �� ��������� MPRI International.", 3000);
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
            GameLog.Money($"server", $"player({characterData.UUID})", Main.PoliceAward, $"MPRIAward");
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

        public static string OnCallMPRI(ExtPlayer player, string reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null)
                    return "��� �� �� ��� :-(";
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return "��� �� �� ��� :-(";
                if (MPRICalls.ContainsKey(player))
                    return "�� ��� ������� �����";

                if (Manager.FractionMembersCount(new[] { (int)Models.Fractions.MPRI, (int)Models.Fractions.FIB, (int)Models.Fractions.SHERIFF }) == 0)
                    return LangFunc.GetText(LangType.Ru, DataName.NoPoliceNear);

                if (characterData.AdminLVL == 0 && DateTime.Now < sessionData.TimingsData.NextCallPolice)
                    return LangFunc.GetText(LangType.Ru, DataName.AlreadyCallPolice);

                if (characterData.Unmute > 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouMutedMins, characterData.Unmute / 60), 3000);
                    return "� ���������, �� �� ����� ������� ��� ����� :(";
                }

                sessionData.TimingsData.NextCallPolice = DateTime.Now.AddMinutes(7);

                var blip = (ExtBlip)NAPI.Blip.CreateBlip(0, player.Position, 1, 70, $"MPRI Call from {player.Name.Replace('_', ' ')} [{player.Value}]", 0, 0, true, 0, 0);
                blip.Transparency = 0;
                MPRICalls.Add(player, blip);

                NAPI.Task.Run(() =>
                {
                    try
                    {
                        Selecting.onPlayerDisconnectedhandler(player);
                    }
                    catch (Exception e)
                    {
                        Log.Write($"OnCallMPRI Task Exception: {e.ToString()}");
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
                //Manager.sendFractionMessage((int) Models.Fractions.MPRI, $"�������� ����� �� ({player.Value}) - {reason}");
                Manager.sendFractionMessage((int)Models.Fractions.MPRI, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);
                //Manager.sendFractionMessage(9, $"�������� ����� �� ({player.Value}) - {reason}");
                Manager.sendFractionMessage((int)Models.Fractions.FIB, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);
                Manager.sendFractionMessage((int)Models.Fractions.SHERIFF, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.PoliceCallFrom, player.Name, player.Value, reason), true);

                if (characterData.Gender)
                    Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.HeCallPolice));
                else
                    Commands.RPChat("sme", player, LangFunc.GetText(LangType.Ru, DataName.SheCallPolice));

                return "����� ������";
            }
            catch (Exception e)
            {
                Log.Write($"OnCallMPRI Exception: {e.ToString()}");
            }
            return "��� �� �� ��� :-(";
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

                if (target != null && target.IsCharacterData() && MPRICalls.ContainsKey(target))
                {
                    Blip blip = MPRICalls[target];
                    if (blip != null && blip.Exists) Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_", " "), target.Value));
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + LangFunc.GetText(LangType.Ru, DataName.CallAccept, player.Name.Replace("_", " "), target.Value), true);
                        player.AddTableScore(TableTaskId.Item5);
                    }

                    Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouCallAccepted, player.Value), 3000);
                }
                else if (MPRIHouseCalls.ContainsKey(id))
                {
                    Blip blip = MPRIHouseCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "changeBlipAlpha", blip, 255);
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} ������ ����� �� ���� �{id}.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} ������ ����� �� ���� �{id}", true);
                        player.AddTableScore(TableTaskId.Item5);
                    }
                }
                else if (MPRICarsCalls.ContainsKey(id))
                {
                    Blip blip = MPRICarsCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "changeBlipAlpha", blip, 255);
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} ������ ����� ������������ ������ �{id}.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} ������ ����� ������������ ������ �{id}", true);
                        player.AddTableScore(TableTaskId.Item5);
                        player.AddTableScore(TableTaskId.Item8);
                    }
                }
                else if (MPRISafesCalls.ContainsKey(id))
                {
                    Blip blip = MPRISafesCalls[id];

                    if (blip != null && blip.Exists)
                    {
                        Trigger.ClientEvent(player, "createWaypoint", blip.Position.X, blip.Position.Y);
                    }

                    if (Configs.IsFractionPolic(fracId))
                    {
                        Manager.sendFractionMessage(fracId, $"{player.Name.Replace('_', ' ')} ������ ����� �� ���������� �����.");
                        Manager.sendFractionMessage(fracId, "!{#F08080}[F] " + $"{player.Name.Replace('_', ' ')} ������ ����� �� ���������� �����.", true);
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
                    Manager.sendFractionMessage((int)Models.Fractions.MPRI, "!{#FF8C00}[F] " + LangFunc.GetText(LangType.Ru, DataName.SdalNelegal, player.Name, rewardSumm), true);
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

        [Interaction(ColShapeEnums.FractionMPRI)]
        public static void OnFractionPolic(ExtPlayer player, int interact)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;


                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Models.Fractions.MPRI)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "�� �� ��������� MPRI International.", 3000);
                    return;
                }

                switch (interact)
                {
                    case 2:
                        FractionClothingSets.OpenFractionClothingSetsMenu(player);
                        return;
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
                        sessionData.OnFracStock = 21;
                        Chars.Repository.LoadOtherItemsData(player, "Fraction", "21", 5, Chars.Repository.InventoryMaxSlots["Fraction"]);
                        return;
                    case 10:
                        if (!player.IsFractionAccess(RankToAccess.OpenWeaponStock)) return;
                        sessionData.OnFracStock = 21;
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
                        if (!player.IsInVehicle || (player.Vehicle.Model != NAPI.Util.GetHashKey("MPRI") &&
                            player.Vehicle.Model != NAPI.Util.GetHashKey("MPRI2") && player.Vehicle.Model != NAPI.Util.GetHashKey("MPRI3") && player.Vehicle.Model != NAPI.Util.GetHashKey("MPRI4")))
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
                            if (vehicleLocalData.Access == VehicleAccess.Fraction && vehicleLocalData.Fraction == (int)Models.Fractions.MPRI)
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
                Manager.OpenFractionSM(player, "mpri");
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
