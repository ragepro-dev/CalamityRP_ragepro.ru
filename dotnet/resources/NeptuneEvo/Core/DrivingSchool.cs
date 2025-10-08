using System;
using GTANetworkAPI;
using Localization;
using NeptuneEvo.Handles;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Functions;
using NeptuneEvo.GUI;
using NeptuneEvo.Players.Popup.List.Models;
using NeptuneEvo.Quests;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using Calamity.SDK;
using System.Collections.Generic;
using GTANetworkMethods;
using NeptuneEvo.Fractions.Models;
using Database;
using NeptuneEvo.BattlePass.Models;

namespace NeptuneEvo.Core
{
    class DrivingSchool : Script
    {
        private static readonly nLog Log = new nLog("Core.DrivingSchool");

        private static Vector3 enterSchool = new Vector3(-1290.592, -571.2492, 30.572859);
        private static Vector3 exitSchool = new Vector3(-1279.392, -569.7492, 31.712859);

        private static Vector3 teoria_bot = new Vector3(-1299.2125, -574.36536, 34.37491);

        private static List<Vector3> startCourseCoord = new List<Vector3>()
        {
            new Vector3(-714.47266, -2218.8108, 5.7312117),
        };
        private static List<Vector3> startCourseRot = new List<Vector3>()
        {
            new Vector3(-0.15875733, 1.6210672, -91.502594),
        };
        private static List<Vector3> drivingCoords = new List<Vector3>()
        {
            new Vector3(-698.6846, -2218.9638, 5.4438),
            new Vector3(-594.0919, -2252.0454, 5.5948),
            new Vector3(-518.4127, -2163.8156, 7.1273),
            new Vector3(-430.4526, -2159.5283, 9.7572),
            new Vector3(-267.6979, -2194.1989, 9.8079),
            new Vector3(-90.7409, -2156.7377, 9.7731),
            new Vector3(6.508, -2053.5217, 9.7518),
            new Vector3(-224.2945, -1862.1308, 28.4248),
            new Vector3(-273.7565, -1826.3107, 27.0347),
            new Vector3(-446.3153, -1862.953, 18.1328),
            new Vector3(-613.7388, -2018.7169, 16.8334),
            new Vector3(-780.275, -2199.3242, 15.8608),
            new Vector3(-919.061, -2386.2717, 13.4534),
            new Vector3(-1039.119, -2550.3803, 13.2865),
            new Vector3(-1029.3673, -2704.4636, 13.2363),
            new Vector3(-892.6002, -2663.1083, 13.2855),
            new Vector3(-822.5467, -2562.4611, 13.2869),
            new Vector3(-769.8825, -2472.2927, 13.6505),
            new Vector3(-649.0633, -2315.8034, 7.1107),
            new Vector3(-718.6427, -2211.4453, 5.4773),
    };

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                CustomColShape.CreateCylinderColShape(enterSchool, 1, 2, 0, ColShapeEnums.DriveSchool);
                CustomColShape.CreateCylinderColShape(teoria_bot, 1, 2, 0, ColShapeEnums.TeoriaBot);

                //NAPI.Marker.CreateMarker(1, enterSchool - new Vector3(0, 0, 0.7f), new Vector3(), new Vector3(), 1, new Color(255, 255, 255, 220)); //
                //NAPI.TextLabel.CreateTextLabel(Main.StringToU16("~w~Автошкола"), enterSchool + new Vector3(0, 0, 1f), 5f, 0.3f, 0, new Color(255, 255, 255)); //

                Main.CreateBlip(new Main.BlipData(498, "Автошкола", enterSchool, 2, true));
                Main.CreateBlip(new Main.BlipData(525, "Сдача теории", teoria_bot, 2, true, 0.5f));

                PedSystem.Repository.CreateQuest("ig_bankman", enterSchool, -60.65183f, title: "Лицензёр Бенсон\nВыдача лицензий", colShapeEnums: ColShapeEnums.DriveSchool);
                PedSystem.Repository.CreateQuest("u_m_o_finguru_01", teoria_bot, 40.519985f, title: "Рэймонд Брукс\nСдача теории", colShapeEnums: ColShapeEnums.TeoriaBot);
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        [ServerEvent(Event.PlayerEnterVehicle)]
        public void onPlayerEnterVehicleHandler(ExtPlayer player, ExtVehicle vehicle, sbyte seatid)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var vehicleLocalData = vehicle.GetVehicleLocalData();
                if (vehicleLocalData != null)
                {
                    if (vehicleLocalData.Access != VehicleAccess.School) return;
                    if (vehicleLocalData.WorkDriver != characterData.UUID)
                    {
                        VehicleManager.WarpPlayerOutOfVehicle(player);
                        Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, $"Эта учебная машина не предназначается для Вас.", 3000);
                        return;
                    }
                    if (sessionData.TimersData.SchoolTimer != null)
                    {
                        Timers.Stop(sessionData.TimersData.SchoolTimer);
                        sessionData.TimersData.SchoolTimer = null;
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerEnterVehicleHandler Exception: {e.ToString()}");
            }
        }

        [ServerEvent(Event.PlayerExitVehicle)]
        public void Event_OnPlayerExitVehicle(ExtPlayer player, ExtVehicle vehicle)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (!player.IsCharacterData()) return;
                if (sessionData.DSchoolData.Vehicle == vehicle)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы покинули транспорт.", 3000);
                    player.Dimension = 0;
                    player.Position = exitSchool;
                    return;
                }
            }
            catch (Exception e)
            {
                Log.Write($"Event_OnPlayerExitVehicle Exception: {e.ToString()}");
            }
        }
        public static void onPlayerDisconnected(ExtPlayer player, DisconnectionType type, string reason)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                if (sessionData.DSchoolData.Vehicle != null)
                {
                    VehicleStreaming.DeleteVehicle(sessionData.DSchoolData.Vehicle);
                    sessionData.DSchoolData.Vehicle = null;
                    if (sessionData.TimersData.SchoolTimer != null)
                    {
                        Timers.Stop(sessionData.TimersData.SchoolTimer);
                        sessionData.TimersData.SchoolTimer = null;
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDisconnected Exception: {e.ToString()}");
            }
        }
        public static void startDrivingCourse(ExtPlayer player, int index)
        {
            try
            {
                if (!FunctionsAccess.IsWorking("startDrivingCourse"))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.FunctionOffByAdmins), 3000);
                    return;
                }
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (sessionData.DSchoolData.IsDriving || sessionData.WorkData.OnWork)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantDoThisNow), 3000);
                    return;
                }
                if (characterData.Licenses[index])
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.YouAlreadyHaveLic), 3000);
                    return;
                }
                var fractionData = Fractions.Manager.GetFractionData((int) Fractions.Models.Fractions.CITY);
                if (fractionData == null)
                    return;
                switch (index)
                {
                    case 0:
                        if (Chars.UpdateData.CanIChange(player, Main.LicPrices[0], true) != 255) return;
                        characterData.Licenses[0] = true;
                        MoneySystem.Wallet.Change(player, -Main.LicPrices[0]);
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"- {Main.LicPrices[0]}$", 3000);
                        //fractionData.Money += Main.LicPrices[3];
                        //GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[3], $"buyLic");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucBuyMotoLic), 3000);
                        //Repository.PlayerStats(player);
                        break;
                    case 1:
                        /*if (Chars.UpdateData.CanIChange(player, Main.LicPrices[1], true) != 255) return;
                        characterData.Licenses[1] = true;
                        qMain.UpdateQuestsStage(player, Zdobich.QuestName, (int)zdobich_quests.Stage7, 2, isUpdateHud: true);
                        qMain.UpdateQuestsComplete(player, Zdobich.QuestName, (int)zdobich_quests.Stage7, true);
                        MoneySystem.Wallet.Change(player, -Main.LicPrices[1]);
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"- {Main.LicPrices[1]}$", 3000);
                        //fractionData.Money += Main.LicPrices[3];
                        //GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[3], $"buyLic");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucBuyVehLic), 3000);
                        //Repository.PlayerStats(player);*/
                        //Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Вы можете сдать на права у Рэймонда Брукса, его кабинет справа от стойки регистрации.", 5555);
                        //return;
                        try
                        {
                            if (Chars.UpdateData.CanIChange(player, Main.LicPrices[0], true) != 255) return;
                            if (!sessionData.DSchoolData.TeoriaCarDone)
                            {
                                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Для начало вам надо сдать теорию, вы можете сдать её у Рэймонда Брукса, его кабинет на 2 этаже.", 5000);
                                return;
                            }
                            else if (sessionData.DSchoolData.TeoriaCarDone)
                            {
                                player.Dimension = (uint)characterData.UUID + 13340;
                                player.Position = startCourseCoord[0];
                                var vehicle = VehicleStreaming.CreateVehicle(NAPI.Util.GetHashKey("jackal"), startCourseCoord[0], -91f, 30, 30, $"SCHOOL", acc: VehicleAccess.School, workdriv: characterData.UUID, dimension: player.Dimension, petrol: 25);
                                sessionData.DSchoolData.Vehicle = vehicle;
                                sessionData.DSchoolData.IsDriving = true;
                                sessionData.DSchoolData.License = 0;
                                sessionData.DSchoolData.Check = 0;
                                sessionData.DSchoolData.TeoriaCarDone = false;
                                Trigger.ClientEvent(player, "setIntoVehicle", vehicle, VehicleSeat.Driver - 1);
                                Trigger.ClientEvent(player, "createCheckpoint", 12, 1, drivingCoords[0] - new Vector3(0, 0, 2), 4, (uint)characterData.UUID + 13340, 242, 182, 17);
                                Trigger.ClientEvent(player, "createWaypoint", drivingCoords[0].X, drivingCoords[0].Y);
                                for (int i = 0; i < drivingCoords.Count; i++)
                                {
                                    var colshape = CustomColShape.CreateCylinderColShape(drivingCoords[i], 5, 5, (uint)characterData.UUID + 13340, ColShapeEnums.DriveSchoolCoord, i);
                                    colshape.OnEntityEnterColShape += (s, p) =>
                                    {
                                        onPlayerEnterDrive(colshape, player);
                                        CustomColShape.DeleteColShape(colshape);
                                    };
                                }
                                MoneySystem.Wallet.Change(player, -Main.LicPrices[0]);
                                fractionData.Money += Main.LicPrices[0];
                                GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[0], $"buyLic");
                                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы начали сдачу экзамена, чтобы завести транспорт, нажмите B.", 3000);
                            }
                        }
                        catch (Exception e)
                        {
                            Log.Write($"startDrivingCourse case 0 Exception: {e.ToString()}");
                        }
                        break;
                    case 2:
                        if (Chars.UpdateData.CanIChange(player, Main.LicPrices[2], true) != 255) return;
                        characterData.Licenses[2] = true;
                        MoneySystem.Wallet.Change(player, -Main.LicPrices[2]);
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"- {Main.LicPrices[2]}$", 3000);
                        //fractionData.Money += Main.LicPrices[3];
                        //GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[3], $"buyLic");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucBuyGruzLic), 3000);
                        //Repository.PlayerStats(player);
                        break;
                    /*case 0:
                        try
                        {
                            if (Chars.UpdateData.CanIChange(player, Main.LicPrices[0], true) != 255) return;
                            Vehicle vehicle = VehicleStreaming.CreateVehicle(VehicleHash.Bagger, startCourseCoord[Step], startCourseRot[Step], 30, 30, $"LICA{player.Value}", acc: "SCHOOL", workdriv: player, petrol: 9999);
                            if (Step++ >= 13) Step = 0;
                            sessionData.DSchoolData.Vehicle = vehicle;
                            sessionData.DSchoolData.IsDriving = true;
                            sessionData.DSchoolData.License = 0;
                            sessionData.DSchoolData.Check = 0;
                            //player.SetIntoVehicle(vehicle, (int)VehicleSeat.Driver);
                            Trigger.ClientEvent(player, "setIntoVehicle", vehicle, VehicleSeat.Driver - 1);
                            Trigger.ClientEvent(player, "createCheckpoint", 12, 1, drivingCoords[0] - new Vector3(0, 0, 2), 4, 0, 255, 0, 0);
                            Trigger.ClientEvent(player, "createWaypoint", drivingCoords[0].X, drivingCoords[0].Y);
                            MoneySystem.Wallet.Change(player, -Main.LicPrices[0]);
                            fractionData.Money += Main.LicPrices[0];
                            GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[0], $"buyLic");
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Чтобы завести транспорт, нажмите B", 3000);
                        }
                        catch (Exception e)
                        {
                            Log.Write($"startDrivingCourse case 0 Exception: {e.ToString()}");
                        }
                        return;
                    case 1:
                        try
                        {
                            if (Chars.UpdateData.CanIChange(player, Main.LicPrices[1], true) != 255) return;
                            Vehicle vehicle = VehicleStreaming.CreateVehicle(VehicleHash.Dilettante, startCourseCoord[Step], startCourseRot[Step], 30, 30, $"LICB{player.Value}", acc: "SCHOOL", workdriv: player, petrol: 9999);
                            if (Step++ >= 13) Step = 0;
                            sessionData.DSchoolData.Vehicle = vehicle;
                            sessionData.DSchoolData.IsDriving = true;
                            sessionData.DSchoolData.License = 1;
                            sessionData.DSchoolData.Check = 0;
                            //player.SetIntoVehicle(vehicle, (int)VehicleSeat.Driver);
                            Trigger.ClientEvent(player, "setIntoVehicle", vehicle, VehicleSeat.Driver - 1);
                            Trigger.ClientEvent(player, "createCheckpoint", 12, 1, drivingCoords[0] - new Vector3(0, 0, 2), 4, 0, 255, 0, 0);
                            Trigger.ClientEvent(player, "createWaypoint", drivingCoords[0].X, drivingCoords[0].Y);
                            MoneySystem.Wallet.Change(player, -Main.LicPrices[1]);
                            fractionData.Money += Main.LicPrices[1];
                            GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[1], $"buyLic");
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Чтобы завести транспорт, нажмите B", 3000);
                        }
                        catch (Exception e)
                        {
                            Log.Write($"startDrivingCourse case 1 Exception: {e.ToString()}");
                        }
                        return;
                    case 2:
                        try
                        {
                            if (Chars.UpdateData.CanIChange(player, Main.LicPrices[2], true) != 255) return;
                            Vehicle vehicle = VehicleStreaming.CreateVehicle(VehicleHash.Flatbed, startCourseCoord[Step], startCourseRot[Step], 30, 30, $"LICC{player.Value}", acc: "SCHOOL", workdriv: player, petrol: 9999);
                            if (Step++ >= 13) Step = 0;
                            sessionData.DSchoolData.Vehicle = vehicle;
                            sessionData.DSchoolData.IsDriving = true;
                            sessionData.DSchoolData.License = 2;
                            sessionData.DSchoolData.Check = 0;
                            //player.SetIntoVehicle(vehicle, (int)VehicleSeat.Driver);
                            Trigger.ClientEvent(player, "setIntoVehicle", vehicle, VehicleSeat.Driver - 1);
                            Trigger.ClientEvent(player, "createCheckpoint", 12, 1, drivingCoords[0] - new Vector3(0, 0, 2), 4, 0, 255, 0, 0);
                            Trigger.ClientEvent(player, "createWaypoint", drivingCoords[0].X, drivingCoords[0].Y);
                            MoneySystem.Wallet.Change(player, -Main.LicPrices[2]);
                            fractionData.Money += Main.LicPrices[2];
                            GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[2], $"buyLic");
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Чтобы завести транспорт, нажмите B", 3000);
                        }
                        catch (Exception e)
                        {
                            Log.Write($"startDrivingCourse case 2 Exception: {e.ToString()}");
                        }
                        return;*/
                    case 3:
                        if (Chars.UpdateData.CanIChange(player, Main.LicPrices[3], true) != 255) return;
                        characterData.Licenses[3] = true;
                        MoneySystem.Wallet.Change(player, -Main.LicPrices[3]);
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"- {Main.LicPrices[3]}$", 3000);
                        fractionData.Money += Main.LicPrices[3];
                        GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[3], $"buyLic");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucBuySeaLic), 3000);
                        //Repository.PlayerStats(player);
                        break;
                    case 4:
                        if (Chars.UpdateData.CanIChange(player, Main.LicPrices[4], true) != 255) return;
                        if (characterData.LVL < 20)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LicMustBe20), 3000);
                            return;
                        }
                        characterData.Licenses[4] = true;
                        MoneySystem.Wallet.Change(player, -Main.LicPrices[4]);
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"- {Main.LicPrices[4]}$", 3000);
                        fractionData.Money += Main.LicPrices[4];
                        GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[4], $"buyLic");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucBuyHeliLic), 3000);
                        //Repository.PlayerStats(player);
                        break;
                    case 5:
                        if (Chars.UpdateData.CanIChange(player, Main.LicPrices[5], true) != 255) return;
                        if (characterData.LVL < 20)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.LicMustBe20), 3000);
                            return;
                        }
                        characterData.Licenses[5] = true;
                        MoneySystem.Wallet.Change(player, -Main.LicPrices[5]);
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"- {Main.LicPrices[5]}$", 3000);
                        fractionData.Money += Main.LicPrices[5];
                        GameLog.Money($"player({characterData.UUID})", $"frac(6)", Main.LicPrices[5], $"buyLic");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.SucBuyPlaneLic), 3000);
                        //Repository.PlayerStats(player);
                        break;
                    default:
                        // Not supposed to end up here. 
                        break;
                }
            }
            catch (Exception e)
            {
                Log.Write($"startDrivingCourse Exception: {e.ToString()}");
            }
        }
        private static void onPlayerEnterDrive(ExtColShape shape, ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (!player.IsInVehicle || player.VehicleSeat != 0) return;
                var check = player.GetData<int>("CHECK");
                if (check == drivingCoords.Count - 1)
                {
                    var vehHP = player.Vehicle.Health;
                    NAPI.Task.Run(() =>
                    {
                        try
                        {
                            NAPI.Entity.DeleteEntity(player.Vehicle);
                        }
                        catch { }
                    });
                    if (vehHP < 500)
                    {
                        sessionData.DSchoolData.Vehicle = null;
                        sessionData.DSchoolData.IsDriving = false;
                        sessionData.DSchoolData.License = 0;
                        sessionData.DSchoolData.Check = 0;
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы провалили экзамен.", 3000);
                        player.Position = exitSchool;
                        player.Dimension = 0;
                        return;
                    }
                    characterData.Licenses[1] = true;
                    sessionData.DSchoolData.Vehicle = null;
                    sessionData.DSchoolData.IsDriving = false;
                    sessionData.DSchoolData.License = 0;
                    sessionData.DSchoolData.Check = 0;
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы успешно сдали экзамен.", 3000);
                    Trigger.ClientEvent(player, "deleteCheckpoint", 12, 0);
                    CustomColShape.DeleteColShape(shape);
                    player.Position = exitSchool;
                    player.Dimension = 0;
                    return;
                }

                player.SetData("CHECK", check + 1);
                if (check + 2 < drivingCoords.Count)
                    Trigger.ClientEvent(player, "createCheckpoint", 12, 1, drivingCoords[check + 1] - new Vector3(0, 0, 2), 4, (uint)characterData.UUID + 13340, 242, 182, 17, drivingCoords[check + 2] - new Vector3(0, 0, 1.12));
                else
                    Trigger.ClientEvent(player, "createCheckpoint", 12, 1, drivingCoords[check + 1] - new Vector3(0, 0, 2), 4, (uint)characterData.UUID + 13340, 242, 182, 17);
                Trigger.ClientEvent(player, "createWaypoint", drivingCoords[check + 1].X, drivingCoords[check + 1].Y);
            }
            catch (Exception e)
            {
                Log.Write("ENTERDRIVE:\n" + e.ToString(), nLog.Type.Error);
            }
        }

        #region menu
        [Interaction(ColShapeEnums.DriveSchool)]
        public static void OnDriveSchool(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                var frameList = new FrameListData();

                frameList.Header = "Лицензии";
                frameList.Callback = callback_driveschool;
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.MotoLic, Main.LicPrices[0]), 0));
                
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.LegLic, Main.LicPrices[1]), 1));
                
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.GruzLic, Main.LicPrices[2]), 2));
                
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.VodLic, Main.LicPrices[3]), 3));
                
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.VertLic, Main.LicPrices[4]), 4));
                
                frameList.List.Add(new ListData(LangFunc.GetText(LangType.Ru, DataName.SamLic, Main.LicPrices[5]), 5));
                
                Players.Popup.List.Repository.Open(player, frameList); 
                BattlePass.Repository.UpdateReward(player, 149);
            }
            catch (Exception e)
            {
                Log.Write($"OnDriveSchool Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.TeoriaBot)]
        public static void TeoriaBotOpen(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (characterData.Licenses[1] == true)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У вас уже есть права на авто.", 3000);
                    return;
                }

                Trigger.ClientEvent(player, "client:teoria_autoschool:open");
            }
            catch (Exception ex)
            {
                Log.Write($"TeoriaBotOpen Exception: {ex.ToString()}");
            }
        }
        public static void TeoriaFailed(ExtPlayer player)
        {
            try
            {
                Trigger.ClientEvent(player, "client:teoria_autoschool:close");
                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы провалили теорию.", 3000);
                return;
            }
            catch (Exception ex)
            {
                Log.Write($"TeoriaFailed Exception: {ex.ToString()}");
            }
}
        [RemoteEvent("server:teoria_autoschool:buytest")]
        public static void serverTeoria_autoschoolBuyTest(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                Trigger.ClientEvent(player, "openDialog", "BuyTest", $"Вы уверены, что хотите купить тест за 50.000$?");
            }
            catch (Exception ex)
            {
                Log.Write($"serverTeoria_autoschoolSuccess Exception: {ex.ToString()}");
            }
        }
        [RemoteEvent("server:teoria_autoschool:result")]
        public static void serverTeoria_autoschoolResult(ExtPlayer player, int result)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (result == 1)
                {
                    Trigger.ClientEvent(player, "client:teoria_autoschool:close");
                    Timers.Stop(sessionData.TimersData.TeoriaTimer);
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы успешно сдали теорию, начать сдачу практики вы можете у стойке регистрации.", 3000);
                    sessionData.DSchoolData.TeoriaCarDone = true;
                }
                else
                {
                    Trigger.ClientEvent(player, "client:teoria_autoschool:close");
                    Timers.Stop(sessionData.TimersData.TeoriaTimer);
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Вы провалили теорию.", 3000);
                    return;
                }
            }
            catch (Exception ex)
            {
                Log.Write($"serverTeoria_autoschoolSuccess Exception: {ex.ToString()}");
            }
        }
        private static void callback_driveschool(ExtPlayer player, object listItem)
        {
            if (!(listItem is int)) 
                return;
            
            if (!player.IsCharacterData()) 
                return;
            
            startDrivingCourse(player, Convert.ToInt32(listItem));
        }
        #endregion
    }
}