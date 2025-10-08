using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Players;
using NeptuneEvo.Character;
using NeptuneEvo.Fractions;
using Calamity.SDK;
using System;
using NeptuneEvo.Fractions.Player;
using GTANetworkMethods;
using NeptuneEvo.Core;
using NeptuneEvo.VehicleData.LocalData.Models;
using Database;
using System.Linq;
using System.Reflection;
using NeptuneEvo.Players.Models;
using static NeptuneEvo.Core.SafeZones;
using NeptuneEvo.Functions;
using NeptuneEvo.Character.Models;
using MySqlX.XDevAPI.Relational;
using NeptuneEvo.Fractions.Models;

namespace NeptuneEvo.AleSystems
{
    class HammerWar : Script
    {
        public static readonly nLog Log = new nLog(nameof(HammerWar));

        public static byte HammerWarStatus = 0;
        public static byte HammerWarStatusProcess = 0;

        public static Vector3 HammerWarPos = new Vector3(2793.7769, 1566.839, 102.637276);

        public static Vector3[] HammerPosition = new Vector3[11]
        {
            new Vector3(2659.4746, 1667.6, 24.436655),
            new Vector3(2770.4646, 1710.6646, 24.57308),
            new Vector3(2756.4863, 1653.909, 24.48471),
            new Vector3(2862.537, 1576.9825, 24.515871),
            new Vector3(2863.7659, 1469.7356, 24.508183),
            new Vector3(2763.5212, 1604.1041, 24.451014),
            new Vector3(2790.3464, 1525.7072, 24.437386),
            new Vector3(2721.0823, 1532.8948, 24.449482),
            new Vector3(2727.755, 1443.3405, 24.445238),
            new Vector3(2743.4238, 1354.0691, 24.754194),
            new Vector3(2673.8657, 1403.8691, 24.814991)
        };
        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Log.Write("��� ��������� " + "\u001B[33m" + "[by w1zarys]" + "\u001B[0m");
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }
        public static void StartHammerWar()
        {
            try
            {
                if (HammerWarStatus == 1) return;
                    {
                    foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                    {
                        var fracId = foreachPlayer.GetFractionId();
                            if (fracId > (int)Fractions.Models.Fractions.None)
                            {
                                    var foreachMemberFractionData = foreachPlayer.GetFractionMemberData();
                                    if (foreachMemberFractionData == null)
                                        continue;

                                    if (fracId == (int)Fractions.Models.Fractions.BLOOD || fracId == (int)Fractions.Models.Fractions.VAGOS || fracId == (int)Fractions.Models.Fractions.BALLAS || fracId == (int)Fractions.Models.Fractions.FAMILY || fracId == (int)Fractions.Models.Fractions.MARABUNTA || fracId == (int)Fractions.Models.Fractions.RUSSIAN || fracId == (int)Fractions.Models.Fractions.ARMENIAN || fracId == (int)Fractions.Models.Fractions.LCN || fracId == (int)Fractions.Models.Fractions.YAKUZA || fracId == (int)Fractions.Models.Fractions.FIB || fracId == (int)Fractions.Models.Fractions.ARMY || fracId == (int)Fractions.Models.Fractions.POLICE || fracId == (int)Fractions.Models.Fractions.SHERIFF)
                                    {
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + "�������� ����� �� �������, ��� ���� ����� ���������� � ��������� �� ������� ����� �������! !{#ffffff}", true);
                                        Trigger.ClientEvent(foreachPlayer, "createHammerWarBlip", HammerWarPos);
                            }
                                }
                            }
                                    HammerWarStatus = 1;
                                    HammerWarStatusProcess = 1;
                                    Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] �������� ����� �� �������.");

                    
                                    NAPI.Task.Run(() =>
                                    {
                                        if (HammerWarStatusProcess != 1) return;
                                        else if (HammerWarStatus != 1) return;
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + "������ ������ ����� ��������� � 20:04 !{#ffffff}", true);
                                    }, 3000);

                                    NAPI.Task.Run(() =>
                                    {
                                        if (HammerWarStatusProcess != 1) return;
                                        else if (HammerWarStatus != 1) return;
                                        var war1 = VehicleStreaming.CreateVehicle(NAPI.Util.GetHashKey("patriot"), HammerPosition[Main.rnd.Next(11)], HammerPosition[Main.rnd.Next(11)].Z, 134, 134, "WAR_1", acc: VehicleAccess.Event, by: "Ale", petrol: 99, engine: false);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + "1 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:08! !{#ffffff}", true);
                                        Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] 1/5 �������� ���������.");

                                        NAPI.Task.Run(() =>
                                        {
                                            if (HammerWarStatusProcess != 1) return;
                                            else if (HammerWarStatus != 1) return;
                                            var war2 = VehicleStreaming.CreateVehicle(NAPI.Util.GetHashKey("patriot"), HammerPosition[Main.rnd.Next(11)], HammerPosition[Main.rnd.Next(11)].Z, 134, 134, "WAR_2", acc: VehicleAccess.Event, by: "Ale", petrol: 99, engine: false);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + "2 �� 5 �������� ���������, ������ ������ ����� ��������� � 20:12! !{#ffffff}", true);
                                            Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] 2/5 �������� ���������.");

                                            NAPI.Task.Run(() =>
                                            {
                                                if (HammerWarStatusProcess != 1) return;
                                                else if (HammerWarStatus != 1) return;
                                                var war3 = VehicleStreaming.CreateVehicle(NAPI.Util.GetHashKey("patriot"), HammerPosition[Main.rnd.Next(11)], HammerPosition[Main.rnd.Next(11)].Z, 134, 134, "WAR_3", acc: VehicleAccess.Event, by: "Ale", petrol: 99, engine: false);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + "3 �� 5 �������� ���������, �������� ������ ����� ��������� � 20:16! !{#ffffff}", true);
                                                Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] 3/5 �������� ���������.");

                                                NAPI.Task.Run(() =>
                                                {
                                                    if (HammerWarStatusProcess != 1) return;
                                                    else if (HammerWarStatus != 1) return;
                                                    var war4 = VehicleStreaming.CreateVehicle(NAPI.Util.GetHashKey("patriot"), HammerPosition[Main.rnd.Next(11)], HammerPosition[Main.rnd.Next(11)].Z, 134, 134, "WAR_4", acc: VehicleAccess.Event, by: "Ale", petrol: 99, engine: false);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + "4 �� 5 �������� ���������, ��������� ������ ����� ��������� � 20:20! !{#ffffff}", true);
                                                    Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] 4/5 �������� ���������.");

                                                    NAPI.Task.Run(() =>
                                                    {
                                                        if (HammerWarStatusProcess != 1) return;
                                                        else if (HammerWarStatus != 1) return;
                                                        var war5 = VehicleStreaming.CreateVehicle(NAPI.Util.GetHashKey("patriot"), HammerPosition[Main.rnd.Next(11)], HammerPosition[Main.rnd.Next(11)].Z, 134, 134, "WAR_5", acc: VehicleAccess.Event, by: "Ale", petrol: 99, engine: false);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + "5 �� 5 �������� ���������! !{#ffffff}", true);
                                                        StopHammerWarProcess();
                                                     }, 240000);
                                                 }, 240000);
                                         }, 240000);
                             }, 240000);
                    }, 240000);
                }
            }
            catch (Exception e)
            {
                Log.Write($"StartHammerWar Exception: {e.ToString()}");
            }
        }
        public static void StopHammerWarProcess()
        {
            try
            {
                HammerWarStatusProcess = 0;
                Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] ��� ������� ����������, ������ �� ������ ��������� ������� /warwin");
            }
            catch (Exception e)
            {
                Log.Write($"StopHammerWarProcess Exception: {e.ToString()}");
            }
        }
        [Command("wartest")]
        public static void CMD_WarTest(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (characterData.AdminLVL <= 8)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "� ��� ��� �������.", 3000);
                    return;
                }
                if (HammerWarStatus != 0) return;
                if (HammerWarStatusProcess != 0) return;

                StartHammerWar();
            }
            catch (Exception e)
            {
                Log.Write($"CMD_WarTest Exception: {e.ToString()}");
            }
        }
        [Command("warforce")]
        public static void CMD_WarForce(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (characterData.AdminLVL <= 8)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "� ��� ��� �������.", 3000);
                    return;
                }
                if (HammerWarStatus != 1) return;
                if (HammerWarStatusProcess != 1) return;

                NAPI.Task.Run(() =>
                {

                    var vehiclesLocalData = RAGE.Entities.Vehicles.All.Cast<ExtVehicle>()
                    .Where(v => v.VehicleLocalData != null)
                    .Where(v => v.VehicleLocalData.Access == VehicleAccess.Event)
                    .ToList();

                    foreach (var vehicleEvent in vehiclesLocalData)
                        VehicleStreaming.DeleteVehicle(vehicleEvent);

                    foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                    {
                        Trigger.ClientEvent(foreachPlayer, "deleteHammerWarBlip");
                    }
                    HammerWarStatus = 0;
                    HammerWarStatusProcess = 0;
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "����������� ��� ������������� ���������!", 3000);
                }, 3000);

            }
            catch (Exception e)
            {
                Log.Write($"CMD_WarForce Exception: {e.ToString()}");
            }
        }
        [Command("warwin")]
        public static void CMD_WarWin(ExtPlayer player, string winner, string winner2, string winner3, string winner4, string winner5, string hammersCount, string hammersCount2, string hammersCount3, string hammersCount4, string hammersCount5)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (characterData.AdminLVL <= 4)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "� ��� ��� �������.", 3000);
                    return;
                }

                if (HammerWarStatus != 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "����������� ��� �� ��������!", 3000);
                    return;
                }
                if (HammerWarStatusProcess != 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "����������� ��� ��� �� �����������!", 3000);
                    return;
                }
                if (winner != "None" && winner != "Families" && winner != "Bloods" && winner != "Ballas" && winner != "Vagos" && winner != "Marabunta" && winner != "FIB" && winner != "LSPD" && winner != "SANG" && winner != "SHERIFF" && winner != "LCN" && winner != "Yakuza" && winner != "AM" && winner != "RM")
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"������������ ��� ������� - {winner}!", 3000);
                    return;
                }
                if (winner != "None" && winner != "Families" && winner != "Bloods" && winner != "Ballas" && winner != "Vagos" && winner != "Marabunta" && winner != "FIB" && winner != "LSPD" && winner != "SANG" && winner != "SHERIFF" && winner != "LCN" && winner != "Yakuza" && winner != "AM" && winner != "RM")
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"������������ ��� ������� - {winner}!", 3000);
                    return;
                }
                if (winner != "None" && winner != "Families" && winner != "Bloods" && winner != "Ballas" && winner != "Vagos" && winner != "Marabunta" && winner != "FIB" && winner != "LSPD" && winner != "SANG" && winner != "SHERIFF" && winner != "LCN" && winner != "Yakuza" && winner != "AM" && winner != "RM")
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"������������ ��� ������� - {winner}!", 3000);
                    return;
                }
                if (winner != "None" && winner != "Families" && winner != "Bloods" && winner != "Ballas" && winner != "Vagos" && winner != "Marabunta" && winner != "FIB" && winner != "LSPD" && winner != "SANG" && winner != "SHERIFF" && winner != "LCN" && winner != "Yakuza" && winner != "AM" && winner != "RM")
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"������������ ��� ������� - {winner}!", 3000);
                    return;
                }
                if (winner != "None" && winner != "Families" && winner != "Bloods" && winner != "Ballas" && winner != "Vagos" && winner != "Marabunta" && winner != "FIB" && winner != "LSPD" && winner != "SANG" && winner != "SHERIFF" && winner != "LCN" && winner != "Yakuza" && winner != "AM" && winner != "RM")
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"������������ ��� ������� - {winner}!", 3000);
                    return;
                }
                if (hammersCount != "1" && hammersCount != "2" && hammersCount != "3" && hammersCount != "4" && hammersCount != "5")
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"������������ ���-�� �������� - {hammersCount}!", 3000);
                    return;
                }
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + $"����� �� ������� �����������!", true);
                Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] ����� �� ������� �����������!");
                NAPI.Task.Run(() =>
                {
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.FAMILY, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.BALLAS, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.VAGOS, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.BLOOD, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.FIB, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.POLICE, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMY, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.SHERIFF, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.LCN, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.ARMENIAN, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.RUSSIAN, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.YAKUZA, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Manager.sendFractionMessage((int)Fractions.Models.Fractions.MARABUNTA, "!{#cc971b} [���] " + $"�������� ������� - {winner}, ������ {hammersCount}/5 ��������!", true);
                    Trigger.SendToAdmins(3, $"!{{#FF0000}}[A][���] �������� ������� - {winner}, ������ {hammersCount}/5 ��������!");
                    var vehiclesLocalData = RAGE.Entities.Vehicles.All.Cast<ExtVehicle>()
                    .Where(v => v.VehicleLocalData != null)
                    .Where(v => v.VehicleLocalData.Access == VehicleAccess.Event)
                    .ToList();

                    foreach (var vehicleEvent in vehiclesLocalData)
                        VehicleStreaming.DeleteVehicle(vehicleEvent);

                    foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                    {
                        Trigger.ClientEvent(foreachPlayer, "deleteHammerWarBlip");
                    }
                    HammerWarStatus = 0;

                    if (winner == "Families")
                    {
                        var fractionId = 1;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "Ballas")
                    {
                        var fractionId = 2;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "Vagos")
                    {
                        var fractionId = 3;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "Marabunta")
                    {
                        var fractionId = 4;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "Bloods")
                    {
                        var fractionId = 5;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "LSPD")
                    {
                        var fractionId = 7;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "FIB")
                    {
                        var fractionId = 9;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "LCN")
                    {
                        var fractionId = 10;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "RM")
                    {
                        var fractionId = 11;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "Yakuza")
                    {
                        var fractionId = 12;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "AM")
                    {
                        var fractionId = 13;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "SANG")
                    {
                        var fractionId = 14;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }
                    else if (winner == "SHERIFF")
                    {
                        var fractionId = 18;
                        if (hammersCount == "1")
                        {
                            var materials = 1000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "2")
                        {
                            var materials = 2000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "3")
                        {
                            var materials = 3000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "4")
                        {
                            var materials = 4000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                        else if (hammersCount == "5")
                        {
                            var materials = 5000;
                            var stockFractionData = Manager.GetFractionData(fractionId);
                            if (stockFractionData == null) return;
                            stockFractionData.Materials += materials;
                            Trigger.SendToAdmins(4, $"!{{#636363}}[A][���] ������� {winner} ������ {materials} ����������.");
                        }
                    }

                }, 2000);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_WarWin Exception: {e.ToString()}");
            }
        }
    }
}