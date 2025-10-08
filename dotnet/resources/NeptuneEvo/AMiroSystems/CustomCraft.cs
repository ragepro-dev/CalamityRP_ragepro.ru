using System;
using System.Collections.Generic;
using System.Data;
using GTANetworkAPI;
using NeptuneEvo.Core;
using Calamity.SDK;
using NeptuneEvo.GUI;
using Newtonsoft.Json;
using MySqlConnector;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Chars;
using System.Linq;
using Database;
using LinqToDB;
using Localization;
using NeptuneEvo.Functions;
using NeptuneEvo.Quests;
using NeptuneEvo.Houses;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Handles;
using NeptuneEvo.Quests.Models;
using NeptuneEvo.Table.Models;
using NeptuneEvo.Table.Tasks.Models;
using NeptuneEvo.Table.Tasks.Player;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using Org.BouncyCastle.Asn1.X509;
using System.Xml.Linq;
using System.Reflection;

namespace NeptuneEvo.AleSystems
{
    class CustomCraft : Script
    {
        private static readonly nLog Log = new nLog(nameof(CustomCraft));

        private static Vector3 BloodsMenu = new Vector3(492.43542, -1540.7035, 25.872604);
        private static Vector3 BallasMenu = new Vector3(105.005806, -1961.9172, 20.88956);
        private static Vector3 VagosMenu = new Vector3(1445.674, -1488.6895, 63.628956);
        private static Vector3 MarabuntaMenu = new Vector3(954.789, -2155.9653, 31.269325);
        private static Vector3 FamiliesMenu = new Vector3(-203.38829, -1574.9308, 35.04673);
        public static Vector3 JokerMenu1 = new Vector3(-1519.2362, 125.616066, 48.454838);
        public static Vector3 VsyMenu1 = new Vector3(5015.9683, -5745.6074, 15.484429);
        public static Vector3 BloodsMenu1 = new Vector3(492.43542, -1540.7035, 25.872604);
        public static Vector3 BallasMenu1 = new Vector3(105.005806, -1961.9172, 20.88956);
        public static Vector3 VagosMenu1 = new Vector3(1445.674, -1488.6895, 63.628956);
        public static Vector3 MarabuntaMenu1 = new Vector3(954.789, -2155.9653, 31.269325);
        public static Vector3 FamiliesMenu1 = new Vector3(-203.38829, -1574.9308, 35.04673);
        public static Vector3 LCNMenu = new Vector3(1404.0684, 1157.672, 114.3336);
        public static Vector3 AMMenu = new Vector3(-1795.4559, 423.74048, 125.68689);
        public static Vector3 RMMenu = new Vector3(-102.617874, 1014.0976, 235.7531);
        public static Vector3 YAKMenu = new Vector3(-1486.7522, -31.238714, 54.607216);


        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Log.Write("Кастомный крафт загружен " + "\u001B[33m" + "[by w1zarys]" + "\u001B[0m");

                PedSystem.Repository.CreateQuest("ig_stevehains", new Vector3(2522.481, -337.97357, 101.893295), 45.180084f, title: "Агент Стив\nВыдача оружия", colShapeEnums: ColShapeEnums.FracFIB);
                PedSystem.Repository.CreateQuest("g_m_y_mexgoon_01", new Vector3(1445.674, -1488.6895, 63.628956), 47.180084f, title: "Джейк\nКрафт оружия", colShapeEnums: ColShapeEnums.FracVagos);
                PedSystem.Repository.CreateQuest("ig_claypain", new Vector3(492.43542, -1540.7035, 25.872604), -29.180084f, title: "Адам\nКрафт оружия", colShapeEnums: ColShapeEnums.FracBloods);
                PedSystem.Repository.CreateQuest("a_c_seagull", new Vector3(-1519.2362, 125.616066, 48.454838), -55.480084f, title: "Чайка\nКрафт оружия", colShapeEnums: ColShapeEnums.FracJOKER);
                PedSystem.Repository.CreateQuest("s_m_m_marine_01", new Vector3(5015.9683, -5745.6074, 15.484429), -173f, title: "Андрей\nКрафт оружия", colShapeEnums: ColShapeEnums.FracVSY);
                PedSystem.Repository.CreateQuest("g_m_y_salvagoon_01", new Vector3(954.789, -2155.9653, 31.269325), -175.180084f, title: "Сальво\nКрафт оружия", colShapeEnums: ColShapeEnums.FracMarabunta);
                PedSystem.Repository.CreateQuest("g_m_y_ballaeast_01", new Vector3(105.005806, -1961.9172, 20.88956), 128.180084f, title: "Джифер\nКрафт оружия", colShapeEnums: ColShapeEnums.FracBallas);
                PedSystem.Repository.CreateQuest("g_m_y_famdnf_01", new Vector3(-203.38829, -1574.9308, 35.04673), 99.180084f, title: "Пауло\nКрафт оружия", colShapeEnums: ColShapeEnums.FracFamilies);
                PedSystem.Repository.CreateQuest("g_m_m_armboss_01", new Vector3(-1795.4559, 423.74048, 125.68689), -117.180084f, title: "Армэн\nКрафт оружия", colShapeEnums: ColShapeEnums.FracAM);
                PedSystem.Repository.CreateQuest("ig_russiandrunk", new Vector3(-102.617874, 1014.0976, 235.7531), -121.180084f, title: "Василий\nКрафт оружия", colShapeEnums: ColShapeEnums.FracRM);
                PedSystem.Repository.CreateQuest("ig_chengsr", new Vector3(-1486.7522, -31.238714, 54.607216), -16.180084f, title: "Кимидзын\nКрафт оружия", colShapeEnums: ColShapeEnums.FracYAK);
                PedSystem.Repository.CreateQuest("g_m_m_mexboss_01", new Vector3(1404.0684, 1157.672, 114.3336), 124.180084f, title: "Дуччо\nКрафт оружия", colShapeEnums: ColShapeEnums.FracLCN);
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }
        [Interaction(ColShapeEnums.FracFIB)]
        public static void OpenFIB(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.FIB)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoGangs), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenFIBGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracVagos)]
        public static void OpenVagos(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.VAGOS)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoGangs), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenVagosGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracBallas)]
        public static void OpenBallas(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.BALLAS)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoGangs), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenBallasGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracMarabunta)]
        public static void OpenMarabunta(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.MARABUNTA)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoGangs), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenMarabuntaGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracBloods)]
        public static void OpenBloods(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.BLOOD)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoGangs), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenBloodsGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracJOKER)]
        public static void OpenChayka(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.JOKER)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoChayka), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenChaykaGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracVSY)]
        public static void OpenVSY(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.VSY)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoVSY), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenVSYGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracFamilies)]
        public static void OpenFamilies(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.FAMILY)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoGangs), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenFamiliesGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracAM)]
        public static void OpenAM(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.ARMENIAN)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoMafia), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenAMGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracRM)]
        public static void OpenRM(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.RUSSIAN)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoMafia), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenRMGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracYAK)]
        public static void OpenYAK(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.YAKUZA)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoMafia), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenYAKGunMenu(player);
                return;
            }
        }
        [Interaction(ColShapeEnums.FracLCN)]
        public static void OpenLCN(ExtPlayer player, int index)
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
            else
            {
                var fractionData = player.GetFractionData();
                if (fractionData == null || fractionData.Id != (int)Fractions.Models.Fractions.LCN)

                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.NoMafia), 3000);
                    return;
                }
                if (!fractionData.IsOpenStock)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.WarehouseClosed), 3000);
                    return;
                }
                OpenLCNGunMenu(player);
                return;
            }
        }

        public static bool is_warg = false;

        #region menus
        public static void OpenFIBGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "fib");
            }
            catch (Exception e)
            {
                Log.Write($"OpenFIBGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenFamiliesGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "families");
            }
            catch (Exception e)
            {
                Log.Write($"OpenFamiliesGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenBallasGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "ballas");
            }
            catch (Exception e)
            {
                Log.Write($"OpenBallasGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenVagosGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "vagos");
            }
            catch (Exception e)
            {
                Log.Write($"OpenVagosGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenMarabuntaGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "marabunta");
            }
            catch (Exception e)
            {
                Log.Write($"OpenMarabuntaGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenChaykaGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "joker");
            }
            catch (Exception e)
            {
                Log.Write($"OpenChaykaGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenVSYGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "vsy");
            }
            catch (Exception e)
            {
                Log.Write($"OpenVsyGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenBloodsGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "bloods");
            }
            catch (Exception e)
            {
                Log.Write($"OpenBloodsGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenAMGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "am");
            }
            catch (Exception e)
            {
                Log.Write($"OpenAMGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenRMGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "rm");
            }
            catch (Exception e)
            {
                Log.Write($"OpenRMGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenYAKGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "yak");
            }
            catch (Exception e)
            {
                Log.Write($"OpenYAKGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenLCNGunMenu(ExtPlayer player)
        {
            try
            {
                if (!player.IsCharacterData()) return;
                Fractions.Manager.OpenFractionSM(player, "lcn");
            }
            catch (Exception e)
            {
                Log.Write($"OpenLCNGunMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenSpecialBloodsMenu(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.Position.DistanceTo(BloodsMenu) >= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                if (player.GetFractionId() != (int)Fractions.Models.Fractions.BLOOD) return;
            }
            catch (Exception e)
            {
                Log.Write($"OpenSpecialBloodsMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenSpecialVagosMenu(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.Position.DistanceTo(VagosMenu) >= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                if (player.GetFractionId() != (int)Fractions.Models.Fractions.VAGOS) return;
            }
            catch (Exception e)
            {
                Log.Write($"OpenSpecialVagosMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenSpecialFamiliesMenu(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.Position.DistanceTo(FamiliesMenu) >= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                if (player.GetFractionId() != (int)Fractions.Models.Fractions.FAMILY) return;
            }
            catch (Exception e)
            {
                Log.Write($"OpenSpecialFamiliesMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenSpecialBallasMenu(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.Position.DistanceTo(BallasMenu) >= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                if (player.GetFractionId() != (int)Fractions.Models.Fractions.BALLAS) return;
            }
            catch (Exception e)
            {
                Log.Write($"OpenSpecialBallasMenu Exception: {e.ToString()}");
            }
        }
        public static void OpenSpecialMarabuntaMenu(ExtPlayer player)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;
                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                if (player.Position.DistanceTo(MarabuntaMenu) >= 5)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.TooFarFromVidacha), 3000);
                    return;
                }
                if (player.GetFractionId() != (int)Fractions.Models.Fractions.MARABUNTA) return;
            }
            catch (Exception e)
            {
                Log.Write($"OpenSpecialMarabuntaMenu Exception: {e.ToString()}");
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
                Fractions.Manager.Log.Debug(json);
               // Trigger.ClientEvent(player, "loadStupidInfo", resultItemsArray);
                sessionData.IsOrgStockActive = false;
            }
            catch (Exception e)
            {
                Fractions.Manager.Log.Write($"OpenFracStockMenu Exception: {e.ToString()}");
            }
        }
        #endregion
    }
}
