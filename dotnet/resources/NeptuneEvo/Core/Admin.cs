using GTANetworkAPI;
using NeptuneEvo.Handles;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Linq;
using System.Data;
using Calamity.SDK;
using MySqlConnector;
using System.Text.RegularExpressions;
using System.Threading;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Chars;
using System.Diagnostics;
using System.Runtime.InteropServices;
using NeptuneEvo.Fractions;
using NeptuneEvo.Functions;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.AleSystems;
using Database;
using LinqToDB;
using System.Threading.Tasks;
using Localization;
using NeptuneEvo.Fractions.Models;
using NeptuneEvo.Fractions.Player;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.VehicleData.Data;
using NeptuneEvo.VehicleData.LocalData;
using NeptuneEvo.VehicleData.LocalData.Models;
using Newtonsoft.Json;
using NeptuneEvo.BattlePass.Models;
using NeptuneEvo.Accounts.Models;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using System.Threading.Channels;
using System.Security.Policy;


namespace NeptuneEvo.Core
{
    class Admin : Script
    {
        public static readonly nLog Log = new nLog("Core.Admin");
        public static bool IsServerStoping = false;
        public static bool TimeChanged = false;
        public static short[] SetTime = new short[3] { 0, 0, 0 };

        public static Dictionary<string, (string, string, int)> ChangeNameQueue = new Dictionary<string, (string, string, int)>(); // CurName, (newName, admName, admLvl)
        public static Dictionary<ExtPlayer, (int, string, int)> SetLeaderQueue = new Dictionary<ExtPlayer, (int, string, int)>(); // targetId (fracid, admName, admLvl)
        public static Dictionary<ExtPlayer, (string, int)> SendCreatorQueue = new Dictionary<ExtPlayer, (string, int)>(); // targetId (admName, admLvl)
        public static Dictionary<int, (string, string, int, DateTime)> GlobalQueue = new Dictionary<int, (string, string, int, DateTime)>(); // QueueID (globaltext, admName, admLvl, globalexp)
        public static int GlobalID = 0;

        [RemoteEvent("server_openAdminPanel")]
        public static void Event_OpenAdminPanel(ExtPlayer player)
        {
            var characterData = player.GetCharacterData();
            if (characterData is null || characterData.AdminLVL <= 0) return;

            List<object> cmds = new List<object>();
            List<object> players = new List<object>();

            if (characterData.AdminLVL > 0)
            {
                foreach (var item in CommandsAccess.AdminAccess)
                {
                    if (item.Value <= characterData.AdminLVL)
                    {
                        cmds.Add(new
                        {
                            IsAdmin = true,
                            MinLVL = item.Value,
                            Command = item.Key
                        });
                    }
                }
                foreach (var p in RAGE.Entities.Players.All.Cast<ExtPlayer>().Where(x => x.IsCharacterData()).ToList())
                {
                    var cdata = p.CharacterData;
                    string[] data = { cdata.AdminLVL.ToString(), p.GetUUID().ToString(), p.Value.ToString(), p.GetName().ToString(), p.Ping.ToString() };
                    players.Add(data);
                }
                string json = Newtonsoft.Json.JsonConvert.SerializeObject(cmds);
                string json2 = Newtonsoft.Json.JsonConvert.SerializeObject(players);
                Trigger.ClientEvent(player, "client_openAdminPanel", json, json2);
            }

            cmds.Clear();
            players.Clear();
        }

        [RemoteEvent("server_getPlayerInfoToAdminPanel")]
        private static void LoadPlayerInfoToPanel(ExtPlayer player, int id)
        {
            ExtPlayer target = Main.GetPlayerByID(id);
            if (target == null) return;

            var characterData = target.GetCharacterData();
            if (characterData is null) return;

            var accountData = target.GetAccountData();
            if (accountData is null) return;

            Houses.House house = Houses.HouseManager.GetHouse(target);
            int houseID = -1;
            if (house != null) houseID = house.ID;
            List<object> data = new List<object>()
            {
                new Dictionary<string, object>()
                {
                    { "Character", characterData },
                    { "Account", accountData },
                    { "Props", new List<object>()
                        {
                            houseID,
                            MoneySystem.Bank.Accounts[characterData.Bank].Balance,
                        }
                    }
                }
            };
            string json = Newtonsoft.Json.JsonConvert.SerializeObject(data);
            Trigger.ClientEvent(player, "client_loadPlayerInfo", json);
        }
        public static void RemoveQueue(ExtPlayer player, string text = "выходом игрока")

        {

            if (SetLeaderQueue.ContainsKey(player))

            {

                SetLeaderQueue.Remove(player);

                Trigger.SendToAdmins(2, $"{ChatColors.StrongOrange}[A] Запрос на выдачу лидерки для {player.Name} ({player.Value}) удалён в связи с {text}.");

            }

            if (SendCreatorQueue.ContainsKey(player))

            {

                SendCreatorQueue.Remove(player);

                Trigger.SendToAdmins(2, $"{ChatColors.StrongOrange}[A] Запрос на смену внешности для {player.Name} ({player.Value}) удалён в связи с {text}.");

            }

        }
        public static void AdminLog(int myadm, string message)
        {
            try
            {
                AleSystems.Bot.SendLog("ADMIN_V2", message);
                message = "!{#636363}[A] " + message;
                int hisadm = -1;
                foreach (ExtPlayer foreachPlayer in Main.AllAdminsOnline)
                {

                    var foreachCharacterData = foreachPlayer.GetCharacterData();

                    if (foreachCharacterData == null) 
                        continue;

                    hisadm = foreachCharacterData.AdminLVL;

                    var foreachAdminConfig = foreachCharacterData.ConfigData.AdminOption;

                    if (foreachAdminConfig.ALog && hisadm >= 0 && hisadm >= myadm)
                        Trigger.SendChatMessage(foreachPlayer, message);
                }
            }
            catch (Exception e)
            {
                Log.Write($"AdminLog Exception: {e.ToString()}");
            }
        }

        public static void AdminsLog(int myadm, string message, byte levels_to = 2, string color = "#FFB833", bool highRankActionHides = true, byte hideAdminLevel = 8)
        {
            try
            {
                AleSystems.Bot.SendLog("ADMIN_V2", message);
                if (myadm >= hideAdminLevel && highRankActionHides == true) return; // Не логировать в чат действия от спец.администратора и выше
                message = "!{" + color + "}[A] " + message;// "!{#FFB833}[A] " + message;
                foreach (ExtPlayer foreachPlayer in Main.AllAdminsOnline)
                {

                    var foreachCharacterData = foreachPlayer.GetCharacterData();

                    if (foreachCharacterData == null) continue;
                    if (foreachCharacterData.AdminLVL >= levels_to) Trigger.SendChatMessage(foreachPlayer, message);
                }
            }
            catch (Exception e)
            {
                Log.Write($"AdminsLog Exception: {e.ToString()}");
            }
        }


        public static void ErrorLog(string message)
        {
            try
            {
                AleSystems.Bot.SendLog("ERROR", message);
                message = "!{#d35400}[A][ELOG] " + message;
                foreach (ExtPlayer foreachPlayer in Main.AllAdminsOnline)
                {                    

                    var foreachCharacterData = foreachPlayer.GetCharacterData();

                    if (foreachCharacterData == null) 

                        continue;

                    var foreachAdminConfig = foreachCharacterData.ConfigData.AdminOption;

                    if (foreachAdminConfig.ELog && foreachCharacterData.AdminLVL >= 6) 
                        Trigger.SendChatMessage(foreachPlayer, message);
                }
            }
            catch (Exception e)
            {
                Log.Write($"ErrorLog Exception: {e.ToString()}");
            }
        }

        public static void WinLog(string message)
        {
            try
            {
                message = "!{#EAEAB3}[A][WINLOG] " + message;
                foreach (ExtPlayer foreachPlayer in Main.AllAdminsOnline)
                {
                    var foreachCharacterData = foreachPlayer.GetCharacterData();
                    if (foreachCharacterData == null)
                        continue;
                    
                    var foreachAdminConfig = foreachCharacterData.ConfigData.AdminOption;
                    if (foreachAdminConfig.WinLog && foreachCharacterData.AdminLVL >= 5) 
                        Trigger.SendChatMessage(foreachPlayer, message);
                }
            }
            catch (Exception e)
            {
                Log.Write($"WinLog Exception: {e.ToString()}");
            }
        }
        public static void onPlayerDeathHandler(ExtPlayer player, ExtPlayer entityKiller, uint weapon, Vector3 pos)
        {
            try
            {
                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;

                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;
                
                characterData.Deaths++;

                var killerCharacterData = entityKiller.GetCharacterData();
                if (killerCharacterData != null)
                {
                    killerCharacterData.Kills++;
                    sessionData.DeathData.LastDeath = $"{DateTime.Now.ToString("s")} | {entityKiller.Name} ({entityKiller.Value}) убил {player.Name} с {weapon}";
                    GameLog.Kills($"player({killerCharacterData.UUID})", weapon.ToString(), $"player({characterData.UUID})", $"{pos.X} {pos.Y} {pos.Z}");

                    var a = entityKiller.Name;
                    var b = entityKiller.Value;
                    var c = player.Name;
                    var d = player.Value;
                    var e = weapon;

                    AdminConsole.KillLog(a, b, c, d, e);

                    var killerSessionData = entityKiller.GetSessionData();
                    if (killerSessionData != null && killerSessionData.KillData.DamageDisabled == true)
                    {
                        killerSessionData.KillData.Count++;
                        if (killerSessionData.KillData.Count == 1) Notify.Send(entityKiller, NotifyType.Info, NotifyPosition.BottomCenter, $"Если Вы убьёте еще 1 человека до получения 1 уровня, то будете кикнуты", 10000);
                        else if (killerSessionData.KillData.Count >= 2) entityKiller.Kick();
                    }
                }
                else
                {
                    GameLog.Kills($"system", "", $"player({characterData.UUID})", $"{pos.X} {pos.Y} {pos.Z}");
                    //message = $"~r~{player.Name}({player.Value}) ~s~умер";
                }
                
                foreach (ExtPlayer foreachPlayer in Main.AllAdminsOnline)
                {
                    var foreachCharacterData = foreachPlayer.GetCharacterData();
                    if (foreachCharacterData == null)
                        continue;

                    var foreachAdminConfig = foreachCharacterData.ConfigData.AdminOption;
                    if (foreachAdminConfig.KillList == 0) 
                        continue;
                    if (foreachAdminConfig.KillList == 2 && foreachPlayer.Position.DistanceTo2D(player.Position) > 300) 
                        continue;

                    SendKillLog(foreachPlayer, entityKiller, player, weapon);
                }
            }
            catch (Exception e)
            {
                Log.Write($"onPlayerDeathHandler Exception: {e.ToString()}");
            }
        }
        
        public static void SendKillLog(ExtPlayer player, ExtPlayer killer, ExtPlayer victim, uint weapon)
        {
            Trigger.ClientEvent(player, "hud.kill", killer != null ? killer.Id : -1, victim != null ? victim.Id : -1, weapon);
        }
        public static void sendRedbucks(ExtPlayer player, ExtPlayer target, int amount)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Givereds)) return;
                var targetAccountData = target.GetAccountData();
                if (targetAccountData == null) return;
                if (!target.IsCharacterData()) return;
                if (targetAccountData.RedBucks + amount < 0) amount = 0;
                UpdateData.RedBucks(target, amount, msg: "Отправка Calamity Coins");
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.RbOutcome, target.Name, amount), 3000);
                //Notify.Send(target, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.RbIncome, amount, player.Name), 3000);
                GameLog.Admin(player.Name, $"givereds({amount})", target.Name);
                Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Calamity, LangFunc.GetText(LangType.Ru, DataName.RbIncome, amount, player.Name), DateTime.Now);
            }
            catch (Exception e)
            {
                Log.Write($"sendRedbucks Exception: {e.ToString()}");
            }
        }
        public static void giveFreeCase(ExtPlayer player, ExtPlayer target, byte caseid)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Givecase)) return;

                var targetAccountData = target.GetAccountData();
                if (targetAccountData == null) return;
                if (caseid < 0 || caseid > 2) return;
                Chars.Repository.AddNewItemWarehouse(target, ItemId.Case0 + caseid, 1);
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы выдали {target.Name} ({target.Value}) открытие одного Free Case #{caseid}", 3000);
                Notify.Send(target, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы получили возможность от {player.Name} открыть один Free Case #{caseid} в меню Бесплатная-Рулетка!", 3000);
                GameLog.Admin(player.Name, $"givecase{caseid}", target.Name);
            }
            catch (Exception e)
            {
                Log.Write($"giveFreeCase Exception: {e.ToString()}");
            }
        }
        public static void S4cr3tSt0pS47v3rByA1e(ExtPlayer sender, string reason = "Происходит плановая перезагрузка сервера!")
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(sender, AdminCommands.Restart)) return;
                S4cr3tSt0pS47v3rByA1e($"{sender.Name}", reason);
            }
            catch (Exception e)
            {
                Log.Write($"S4cr3tSt0pS47v3rByA1e Exception: {e.ToString()}");
            }
        }
        public static void AutoNotifyAle()
        {
            try
            {
                NAPI.Chat.SendChatMessageToAll((LangFunc.GetText(LangType.Ru, DataName.AutoNotifyAle)));
            }
            catch (Exception e)
            {
                Log.Write($"AutoNotifyAle Exception: {e.ToString()}");
            }
        }
        public static void PayDayStairs()
        {
            try
            {    
                foreach (ExtPlayer foreachPlayer in NeptuneEvo.Character.Repository.GetPlayers())
                {
                    if (!foreachPlayer.IsCharacterData()) return;
                    
                    var foreachCharacterData = foreachPlayer.GetCharacterData();
                    if (foreachCharacterData == null) return;

              if (foreachCharacterData.WantedLVL == null) return;
                  foreachCharacterData.WantedLVL.Level--;
              if (foreachCharacterData.WantedLVL.Level == 0) foreachCharacterData.WantedLVL = null;
              Police.setPlayerWantedLevel(foreachPlayer, null);
              return;
                }
            }
             catch (Exception e)
            {
                Log.Write($"PayDayStairs Exception: {e.ToString()}");
            }
        }
        public static void AutoBizProd()
        {
            try
            {
                for (int id = 0; id <= 136; id++)
                {
                    if (!BusinessManager.BizList.ContainsKey(id)) continue;
                    Business biz = BusinessManager.BizList[id];
                    foreach (Product p in biz.Products) p.Lefts = BusinessManager.BusProductsData[p.Name].MaxCount;
                    }
                    Log.Write("Бизнесы с 1 по 136 айди пополнены!");
                    var color2 = "!{#009900}";
                    NAPI.Chat.SendChatMessageToAll(color2 + LangFunc.GetText(LangType.Ru, DataName.AutoBizProdNotify));
                    }
                    catch (Exception e)
                    {
                        Log.Write($"AutoBizProd Exception: {e.ToString()}");
                    }
        }
       
        public static async void SaveServer()   
        {
            try
            {
                foreach (var foreachPlayer in Character.Repository.GetPlayers())
                    foreachPlayer.SavePlayerPosition();

                var vehiclesLocalData = RAGE.Entities.Vehicles.All.Cast<ExtVehicle>()
                    .Where(v => v.VehicleLocalData != null)
                    .Where(v => v.VehicleLocalData.Access == VehicleAccess.Garage || v.VehicleLocalData.Access == VehicleAccess.Personal)
                    .ToList();

                foreach (var vehicle in vehiclesLocalData)
                    vehicle.SavePosition();

                await NAPI.Task.WaitForMainThread();

                Trigger.SetTask(async () =>
                { 
                    try
                    {
                        Log.Write("Сохранение базы данных...");
                        
                        await using var db = new ServerBD("MainDB");//В отдельном потоке
                        
                        foreach (ExtPlayer foreachPlayer in Character.Repository.GetPlayers())
                        {
                            try
                            {
                                var targetSessionData = foreachPlayer.GetSessionData();
                                if (targetSessionData == null) continue;
                                if (!targetSessionData.IsConnect)
                                    continue;
                                
                                var targetCharacterData = foreachPlayer.GetCharacterData();
                                if (targetCharacterData == null) 
                                    continue;
                                
                                await Character.Save.Repository.SaveSql(db, foreachPlayer);
                                await Accounts.Save.Repository.SaveSql(db, foreachPlayer);
                            }
                            catch (Exception e)
                            {
                                Log.Write($"saveDatabase Foreach #1 Exception: {e.ToString()}");
                            }
                        }
                        Log.Write("Игроки и аккаунты сохранены в базу данных");
                        /*foreach (int acc in MoneySystem.Bank.Accounts.Keys)
                        {
                            try
                            {
                                if (!MoneySystem.Bank.Accounts.ContainsKey(acc)) continue;
                                MoneySystem.Bank.Save(acc);
                            }
                            catch (Exception e)
                            {
                                Log.Write($"saveDatabase Foreach #2 Exception: {e.ToString()}");
                            }
                        }
                        Log.Write("Bank Saved");*/
                        foreach (var number in VehicleManager.Vehicles.Keys)
                        {
                            if (!VehicleData.LocalData.Repository.IsVehicleToNumber(VehicleAccess.Personal, number)) continue;
                            await VehicleManager.SaveSql(db, number);
                        }
                        Log.Write("Транспорт сохранён в базу данных");
                        BusinessManager.SavingBusiness();
                        await Organizations.Manager.SaveOrganizations(db);
                        Houses.HouseManager.SavingHouses();
                        await Stocks.SaveFractions(db);
                        WeaponRepository.SaveWeaponsDB();
                        AlcoFabrication.SaveAlco();
                        await Main.SaveDoorsControl(db);
                        await Players.Phone.Tinder.Repository.Saves(db);
                        EternalDev.MarketPlace.Manager.Save();
                        //
                        Ban.Delete();
			            Timers.StartOnceTask(0, BackupSql.Backup);

                        Log.Write("База данных сохранена");
                    }
                    catch (Exception e)
                    {
                        Log.Write($"saveDatabase Exception: {e.ToString()}");
                    }
                });
            }
            catch (Exception e)
            {
                Log.Write($"saveDatabase Exception: {e.ToString()}");
            }            
        }


        public static void S4cr3tSt0pS47v3rByA1e(string Admin = "server", string reason = "Происходит плановая перезагрузка сервера!")
        {
            try
            {
                Log.Write("Сохраняем базу данных...", nLog.Type.Warn);
                IsServerStoping = true;
                GameLog.Admin(Admin, $"S4cr3tSt0pS47v3rByA1e({reason})", "");

                Log.Write("Кикаем всех игроков...", nLog.Type.Warn);
                foreach (var foreachPlayer in RAGE.Entities.Players.All.Cast<ExtPlayer>())
                {
                    Ems.ReviveFunc(foreachPlayer, true);
                    Trigger.ClientEvent(foreachPlayer, "restart");
                    Trigger.Dimension(foreachPlayer, Dimensions.RequestPrivateDimension(foreachPlayer.Value));

                }


                foreach (var foreachPlayer in RAGE.Entities.Players.All.Cast<ExtPlayer>())
                    Players.Disconnect.Repository.OnPlayerDisconnect(foreachPlayer, DisconnectionType.Kicked, reason, isSave: false);

                Trigger.SetTask(async () =>
                {
                    var speedSave = DateTime.Now;
                    Log.Write($"[{DateTime.Now - speedSave}] Все игроки кикнуты!", nLog.Type.Success);

                    await using var db = new ServerBD("MainDB");//В отдельном потоке

                    foreach (var foreachPlayer in RAGE.Entities.Players.All.Cast<ExtPlayer>())
                    {
                        try
                        {
                            var targetSessionData = foreachPlayer.GetSessionData();
                            if (targetSessionData == null)
                                continue;

                            await Character.Save.Repository.SaveSql(db, foreachPlayer);
                            await Accounts.Save.Repository.SaveSql(db, foreachPlayer);
                        }
                        catch (Exception e)
                        {
                            Log.Write($"saveDatabase Foreach #1 Exception: {e.ToString()}");
                        }
                    }

                    Log.Write($"[{DateTime.Now - speedSave}] Все игроки сохранены!", nLog.Type.Success);

                    await Accounts.Email.Repository.VerificationsDelete();

                    BusinessManager.SavingBusiness();

                    await Organizations.Manager.SaveOrganizations(db);

                    Houses.HouseManager.SavingHouses(true);

                    await Stocks.SaveFractions(db);

                    WeaponRepository.SaveWeaponsDB();

                    await Main.SaveDoorsControl(db);

                    await Players.Phone.Tinder.Repository.Saves(db);
                    EternalDev.MarketPlace.Manager.Save();

                    //Log.Write($"[{DateTime.Now - speedSave}] Save property", nLog.Type.Success);

                    //await SaveAllPlayersServer();

		            Timers.StartOnceTask(0, BackupSql.Backup);

                    Log.Write($"[{DateTime.Now - speedSave}] Все данные о рестарте сохранены!", nLog.Type.Success);

                    Timers.StartOnce(0, () => { Environment.Exit(0); }, true);
                });


            }
            catch (Exception e)
            {
                Log.Write($"S4cr3tSt0pS47v3rByA1e Exception: {e.ToString()}");
            }
        }

        private static async Task SaveAllPlayersServer()
        {
            var isSave = true;
            Console.WriteLine("SaveAllPlayersServer 1");
            
            do
            {
                //Thread.Sleep(1000 * 10);
                
                isSave = RAGE.Entities.Players.All.Cast<ExtPlayer>()
                    .Any(p => !p.IsRestartSaveAccountData || !p.IsRestartSaveCharacterData);
                
                await Task.Delay(1000);
                
            } while (isSave);
            
            Console.WriteLine("SaveAllPlayersServer 2");
        }
        public static void saveCoords(ExtPlayer player, string msg)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Save)) return;
                Vector3 pos = NAPI.Entity.GetEntityPosition(player);
                //pos.Z -= 1.12f;
                Vector3 rot = NAPI.Entity.GetEntityRotation(player);
                if (NAPI.Player.IsPlayerInAnyVehicle(player))
                {
                    var vehicle = (ExtVehicle) player.Vehicle;
                    pos = NAPI.Entity.GetEntityPosition(vehicle) + new Vector3(0, 0, 0.5);
                    rot = NAPI.Entity.GetEntityRotation(vehicle);
                }
                using(StreamWriter saveCoords = new StreamWriter("coords.txt", true, Encoding.UTF8))
                {
                    saveCoords.Write($"{msg}: new Vector3({pos.X}, {pos.Y}, {pos.Z}), new Vector3({rot.X}, {rot.Y}, {rot.Z})\r\n");
                    saveCoords.Close();
                }
            }
            catch (Exception e)
            {
                Log.Write($"saveCoords Exception: {e.ToString()}");
            }
        }
        public static void setPlayerAdminGroup(ExtPlayer player, ExtPlayer target, int rank)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Setadmin)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) 

                    return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) 
                    return;
                
                if (targetCharacterData.AdminLVL >= 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека уже есть админ. прав", 3000);
                    return;
                }
                if (rank < 1 || rank >= characterData.AdminLVL)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Невозможно выдать такой ранг", 3000);
                    return;
                }
                Character.Save.Repository.SaveAdminLvl(targetCharacterData.UUID, rank);
                
                targetCharacterData.AdminLVL = rank;

                Character.BindConfig.Repository.InitAdmin(target);

                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы Выдали админ. права {rank} уровня игроку {target.Name}", 3000);
                Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{player.Name} Выдал Вам админ. права {rank} уровня", 3000);
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выдал {target.Name} админ. права {rank} уровня", 1, "#FFB833", false);
                GameLog.Admin($"{player.Name}", AdminCommands.Setadmin, $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"setPlayerAdminGroup Exception: {e.ToString()}");
            }
        }
        public static void OffdelPlayerAdminGroup(ExtPlayer player, string targetName)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Offdeladmin)) return;

                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;
                
                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;
                
                var target = (ExtPlayer) NAPI.Player.GetPlayerFromName(targetName);
                if (target.IsCharacterData())
                {
                    delPlayerAdminGroup(player, target);
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Игрок был онлайн, поэтому offdeladmin заменён на deladmin", 3000);
                    return;
                }
                if (!Main.PlayerUUIDs.ContainsKey(targetName))
                {
                    Notify.Send(target, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindMan), 3000);
                    return;
                }
                var targetuuid = Main.PlayerUUIDs[targetName];
                
                Trigger.SetTask(async () =>
                {	
                    try
                    {
                        await using var db = new ServerBD("MainDB");//В отдельном потоке

                        var character = await db.Characters
                            .Select(c => new
                            {
                                c.Uuid,
                                c.Firstname,
                                c.Lastname,
                                c.Adminlvl,
                            })
                            .Where(v => v.Uuid == targetuuid)
                            .FirstOrDefaultAsync();

                        if (character == null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не найден", 3000);
                            return;
                        }
                    
                        if (character.Adminlvl <= 0)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет админ. прав", 3000);
                            return;
                        }
                    
                        if (character.Adminlvl >= characterData.AdminLVL)
                        {
                            Trigger.SendToAdmins(3, "!{#FF0000}" + $"[A] {sessionData.Name} ({sessionData.Value}) попытался снять {targetName} (offline), который имеет выше уровень администратора.");
                            return;
                        }
                    
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы забрали права администратора у {targetName}", 3000);
                        AdminsLog(characterData.AdminLVL, $"{sessionData.Name} ({sessionData.Value}) снял с {targetName} админ. права", 1, "#FFB833", false);
                        GameLog.Admin($"{sessionData.Name}", $"OffDelAdmin", $"{targetName}");

                        await db.Characters
                            .Where(c => c.Uuid == character.Uuid)
                            .Set(c => c.Adminlvl, 0)
                            .Set(c => c.AdminPass, "null")
                            .UpdateAsync();
                    }
                    catch (Exception e)
                    {
                        Log.Write($"OffdelPlayerAdminGroup SetTask Exception: {e.ToString()}");
                    }
                });
            }
            catch (Exception e)
            {
                Log.Write($"OffdelPlayerAdminGroup Exception: {e.ToString()}");
            }
        }
        public static void delPlayerAdminGroup(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Deladmin)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) 
                    return;
                if (player == target)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете забрать админ. права у себя", 3000);
                    return;
                }

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) 
                    return;
                if (targetCharacterData.AdminLVL >= characterData.AdminLVL)
                {
                    Trigger.SendToAdmins(3, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался снять {target.Name} ({target.Value}), который имеет выше уровень администратора.");
                    return;
                }
                if (targetCharacterData.AdminLVL < 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет админ. прав", 3000);
                    return;
                }

                Character.BindConfig.Repository.DeleteAdmin(target);

                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы забрали права у администратора {target.Name}", 3000);
                Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{player.Name} забрал у Вас админ. права", 3000);
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) снял с {target.Name} админ. права", 1, "#FFB833", false);
                GameLog.Admin($"{player.Name}", $"delAdmin", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"delPlayerAdminGroup Exception: {e.ToString()}");
            }
        }
        public static void setPlayerAdminRank(ExtPlayer player, ExtPlayer target, int rank)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Arank)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (player == target)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете установить себе ранг", 3000);
                    return;
                }

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (targetCharacterData.AdminLVL < 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Человек не является администратором!", 3000);
                    return;
                }
                if (targetCharacterData.AdminLVL >= characterData.AdminLVL)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете изменить уровень прав у этого администратора", 3000);
                    return;
                }
                if (rank < 1 || rank >= characterData.AdminLVL)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Невозможно выдать такой ранг", 3000);
                    return;
                }
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выдали игроку {target.Name} {rank} уровень админ. прав", 3000);
                Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{player.Name} выдал Вам {rank} уровень админ. прав", 3000);
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выдал {target.Name} {rank} уровень админ. прав", 1, "#FFB833", false);
                targetCharacterData.AdminLVL = rank;
                target.SetSharedData("ALVL", rank);
                Character.Save.Repository.SaveAdminLvl(targetCharacterData.UUID, rank);
                GameLog.Admin($"{player.Name}", $"setAdminRank({rank})", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"setPlayerAdminRank Exception: {e.ToString()}");
            }
        }

        public static void offSetPlayerAdminRank(ExtPlayer player, string targetName, int rank)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Offarank)) return;

                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;
                
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (rank < 1 || rank >= characterData.AdminLVL)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Невозможно выдать такой ранг", 3000);
                    return;
                }

                ExtPlayer target = (ExtPlayer) NAPI.Player.GetPlayerFromName(targetName);

                if (target.IsCharacterData())
                {
                    setPlayerAdminRank(player, target, rank);
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Игрок был онлайн, поэтому offarank заменён на arank", 3000);
                    return;
                }

                if (!Main.PlayerUUIDs.ContainsKey(targetName))
                {
                    Notify.Send(target, NotifyType.Error, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.CantFindMan), 3000);
                    return;
                }
                var targetuuid = Main.PlayerUUIDs[targetName];

                Trigger.SetTask(async () =>
                {
                    try
                    {
                        await using var db = new ServerBD("MainDB");//В отдельном потоке

                        var character = await db.Characters
                            .Select(c => new
                            {
                                c.Uuid,
                                c.Firstname,
                                c.Lastname,
                                c.Adminlvl,
                            })
                            .Where(v => v.Uuid == targetuuid)
                            .FirstOrDefaultAsync();

                        if (character == null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не найден", 3000);
                            return;
                        }
                        if (character.Adminlvl <= 0)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не является администратором!", 3000);
                            return;
                        }
                
                        if (character.Adminlvl >= characterData.AdminLVL)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Вы не можете изменить уровень прав у этого администратора", 3000);
                            return;
                        }

                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выдали игроку {targetName} {rank} уровень админ. прав", 3000);
                        AdminsLog(characterData.AdminLVL, $"{sessionData.Name} ({sessionData.Value}) выдал {targetName} {rank} уровень админ. прав", 1, "#FFB833", false);
                        GameLog.Admin($"{sessionData.Name}", $"offSetAdminRank({rank})", $"{targetName}");

                        await db.Characters
                            .Where(c => c.Uuid == character.Uuid)
                            .Set(c => c.Adminlvl, rank)
                            .UpdateAsync();
                    }
                    catch (Exception e)
                    {
                        Log.Write($"offSetPlayerAdminRank SetTask Exception: {e.ToString()}");
                    }
                });
            }
            catch (Exception e)
            {
                Log.Write($"offSetPlayerAdminRank Exception: {e.ToString()}");
            }

        }
        public static void setPlayerVipLvl(ExtPlayer player, ExtPlayer target, int rank, ushort days)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Givevip)) return;



                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (rank > 5 || rank < 0)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Невозможно выдать такой уровень ВИП аккаунта", 3000);
                    return;
                }
                if(days > 1095)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Максимальный срок VIP для выдачи - 3 года (1095 дней)", 3000);
                    return;
                }

                var targetAccountData = target.GetAccountData();
                if (targetAccountData == null) return;
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выдали человеку {target.Name} {Group.GroupNames[rank]}", 3000);
                EventSys.SendCoolMsg(target,"Администрация", "Выдача VIP", $"Администратор {player.Name} выдал Вам {Group.GroupNames[rank]}", "", 7000);  
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выставил {target.Name} статус {Group.GroupNames[rank]} на {days} дней.");
                targetAccountData.VipLvl = rank;
                if (targetAccountData.VipDate > DateTime.Now) targetAccountData.VipDate = targetAccountData.VipDate.AddDays(days);
                else targetAccountData.VipDate = DateTime.Now.AddDays(days);
                GameLog.Admin($"{player.Name}", $"setVipLvl({rank},{days})", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"setPlayerVipLvl Exception: {e.ToString()}");
            }
        }

        public static void setFracLeader(ExtPlayer player, ExtPlayer target, int fractionId)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Setleader)) return;


                var sessionData = player.GetSessionData();
                var memberFractionData = player.GetFractionMemberData();
                var onDuty = sessionData.WorkData.OnDuty;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                
                var fractionData = Manager.GetFractionData(fractionId);
                if (fractionData != null)
                {
                    if (!target.IsCharacterData()) return;
                    
                    if (characterData.AdminLVL == 5 && player == target)
                    {
                        AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выдал лидерку({fractionId}) {target.Name} ({target.Value})");

                        GameLog.Admin($"{player.Name}", $"setFracLeader({fractionId})", $"{target.Name}");

                        if (SetLeaderQueue.ContainsKey(target))
                            SetLeaderQueue.Remove(target);
                        
                        target.RemoveFractionMemberData();
                        target.ClearAccessories();
                        target.AddFractionMemberData(fractionId, fractionData.LeaderRank());
                        Customization.ApplyCharacter(target);
                        
                        EventSys.SendCoolMsg(target,"Администрация", "Лидерка", $"Вы стали лидером фракции {Manager.GetName(fractionId)}", "", 7000);
                        //Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы стали лидером фракции {Manager.GetName(fractionId)}", 3000);
         
                        
                        if (Fractions.FractionClothingSets.FractionMainCloakrooms.ContainsKey(fractionId))
                        {
                            Notify.Send(target, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.StartWorkDay), 3000);
                            sessionData.WorkData.OnDuty = true;
                            Manager.SetSkin(target);
                        }
                    }
                    else if (characterData.AdminLVL >= 5 || (SetLeaderQueue.ContainsKey(target) && SetLeaderQueue[target].Item1 == fractionId))
                    {
                        if (characterData.AdminLVL <= 4)
                        {
                            if (!SetLeaderQueue.ContainsKey(target)) return;
                            if (SetLeaderQueue[target].Item2 == player.Name)
                            {
                                Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Подтвердить может только другой администратор!", 3000);
                                return;
                            }
                            AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) подтвердил запрос выдачи лидерки администратора {SetLeaderQueue[target].Item2}");
                            AdminsLog(SetLeaderQueue[target].Item3, $"{SetLeaderQueue[target].Item2} выдал лидерку({fractionId}) {target.Name} ({target.Value})");
                            GameLog.Admin($"{player.Name}", $"setFracLeaderAccept({fractionId})", $"{SetLeaderQueue[target].Item2}");
                            GameLog.Admin($"{Admin.SetLeaderQueue[target].Item2}", $"setFracLeader({fractionId})", $"{target.Name}");
                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы подтвердили запрос на выдачу лидерки!", 3000);
                        }
                        else
                        {
                            AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выдал лидерку({fractionId}) {target.Name} ({target.Value})");
                            GameLog.Admin($"{player.Name}", $"setFracLeader({fractionId})", $"{target.Name}");
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы поставили {target.Name} на лидерство {Manager.GetName(fractionId)}", 3000);
                        }
                        
                        if (SetLeaderQueue.ContainsKey(target)) 
                            SetLeaderQueue.Remove(target);

                        target.RemoveFractionMemberData();
                        target.ClearAccessories();
                        target.AddFractionMemberData(fractionId, fractionData.LeaderRank());
                        Customization.ApplyCharacter(target);

                        EventSys.SendCoolMsg(target,"Администрация", "Лидерка", $"Вы стали лидером фракции {Manager.GetName(fractionId)}", "", 7000);
                       // Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы стали лидером фракции {Manager.GetName(fractionId)}", 3000);

                        if (Fractions.FractionClothingSets.FractionMainCloakrooms.ContainsKey(fractionId))
                        {
                            Notify.Send(target, NotifyType.Success, NotifyPosition.BottomCenter, LangFunc.GetText(LangType.Ru, DataName.StartWorkDay), 3000);
                            sessionData.WorkData.OnDuty = true;
                            Manager.SetSkin(target);
                        }
                    }
                    else
                    {
                        if (SetLeaderQueue.ContainsKey(target) && SetLeaderQueue[target].Item1 != fractionId)
                        {
                            SetLeaderQueue.Remove(target);
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Старый запрос на выдачу лидерки для этого персонажа удалён", 3000);
                        }
                        SetLeaderQueue.Add(target, (fractionId, player.Name, characterData.AdminLVL));
                        Trigger.SendToAdmins(2, "!{#FFB833}" + $"[A] Запрос от {player.Name} ({player.Value}) на выдачу лидерки({fractionId}) для {target.Name} ({target.Value}). Чтобы подтвердить действие - введите: /setleader {target.Value} {fractionId}");
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"setFracLeader Exception: {e.ToString()}");
            }
        }
        public static void delFracLeader(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Delleader)) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;

                var targetMemberFractionData = target.GetFractionMemberData();
                if (targetMemberFractionData == null) 
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет фракции", 3000);
                    return;
                }
                
                var fractionData = Manager.GetFractionData(targetMemberFractionData.Id);
                if (fractionData == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет фракции", 3000);
                    return;
                }


                if (targetMemberFractionData.Rank < fractionData.LeaderRank())
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не является лидером", 3000);
                    return;
                }
                
                target.RemoveFractionMemberData();
                target.ClearAccessories();
                Customization.ApplyCharacter(target);
                
                EventSys.SendCoolMsg(target,"Администрация", "Лидерка", $"{player.Name.Replace('_', ' ')} снял Вас с поста лидера фракции", "", 7000); 
                //Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{player.Name.Replace('_', ' ')} снял Вас с поста лидера фракции", 3000);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы сняли {target.Name.Replace('_', ' ')} с поста лидера фракции", 3000);
                //Chars.Repository.PlayerStats(target);
                Admin.AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) снял лидерку {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"delFracLeader", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"delFracLeader Exception: {e.ToString()}");
            }
        }

        public static void offdelFracLeader(ExtPlayer player, string name)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Delleader)) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;
                ExtPlayer target = (ExtPlayer) NAPI.Player.GetPlayerFromName(name);
                var targetMemberFractionData = target.GetFractionMemberData();
                if (targetMemberFractionData == null) 
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет фракции", 3000);
                    return;
                }
                
                var fractionData = Manager.GetFractionData(targetMemberFractionData.Id);
                if (fractionData == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет фракции", 3000);
                    return;
                }


                if (targetMemberFractionData.Rank < fractionData.LeaderRank())
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не является лидером", 3000);
                    return;
                }
                
                target.RemoveFractionMemberData();
                target.ClearAccessories();
                Customization.ApplyCharacter(target);
                
                EventSys.SendCoolMsg(target,"Администрация", "Лидерка", $"{player.Name.Replace('_', ' ')} снял Вас с поста лидера фракции", "", 7000); 
                //Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{player.Name.Replace('_', ' ')} снял Вас с поста лидера фракции", 3000);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы сняли {target.Name.Replace('_', ' ')} с поста лидера фракции", 3000);
                //Chars.Repository.PlayerStats(target);
                Admin.AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) снял лидерку {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"offdelFracLeader", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"offdelFracLeader Exception: {e.ToString()}");
            }
        }
        public static void delJob(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Deljob)) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();
                if (targetSessionData == null) return;

                var targetCharacterData = target.GetCharacterData();
                if (targetCharacterData == null) return;
                
                if (targetCharacterData.WorkID != 0)
                {
                    if (targetSessionData.WorkData.OnWork)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек должен быть не в рабочей форме", 3000);
                        return;
                    }
                    UpdateData.Work(target, 0);
                    //Chars.Repository.PlayerStats(target);
                    Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{player.Name.Replace('_', ' ')} снял трудоустройство с Вашего персонажа", 3000);
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы сняли {target.Name.Replace('_', ' ')} с трудоустройства", 3000);
                    //Chars.Repository.PlayerStats(target);
                    Admin.AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) уволил с работы {target.Name} ({target.Value})");
                    GameLog.Admin($"{player.Name}", $"delJob", $"{target.Name}");
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет работы", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"delJob Exception: {e.ToString()}");
            }
        }
        public static void delFrac(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Delfrac)) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                var targetMemberFractionData = target.GetFractionMemberData();
                if (targetMemberFractionData == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет фракции", 3000);
                    return;
                }
                
                var fractionData = Manager.GetFractionData(targetMemberFractionData.Id);
                if (fractionData == null)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У человека нет фракции", 3000);
                    return;
                }

                if (targetMemberFractionData.Rank >= fractionData.LeaderRank())
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек является лидером фракции", 3000);
                    return;
                }

                target.RemoveFractionMemberData();
                target.ClearAccessories();
                Customization.ApplyCharacter(target);

                Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"Администратор {player.Name.Replace('_', ' ')} выгнал Вас из фракции", 3000);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выгнали {target.Name.Replace('_', ' ')} из фракции", 3000);
                //Chars.Repository.PlayerStats(target);
                Admin.AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выкинул из фракции {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"delFrac", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"delFrac Exception: {e.ToString()}");
            }
        }

        public static void giveBankMoney(ExtPlayer player, int bankid, long amount)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Givemoney)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!MoneySystem.Bank.Accounts.ContainsKey(bankid))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок с таким ID/номером банк.счёта не найден", 3000);
                    return;
                }
                MoneySystem.Bank.Data data = MoneySystem.Bank.Accounts[bankid];
                if (data.Type != 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Банковский счёт, который Вы пытаетесь вписать - не принадлежит человеку.", 3000);
                    return;
                }
                MoneySystem.Bank.Change(bankid, amount, false);
                GameLog.Money($"player({characterData.UUID})", $"bank({bankid})", amount, "admin");
                GameLog.Admin($"{player.Name}", $"giveBankMoney({amount})", $"{data.Holder}");
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы выдали человеку {data.Holder} {amount}$ на банковский счёт {bankid}", 3000);
                
                //if (amount >= 1000000)
                //    Admin.AdminsLog(1, $"[ВНИМАНИЕ] Игрок {data.Holder} получил {amount}$ единой операцией от {player.Name}({player.Value}) (giveBankMoney)", 1, "#FF0000");
                
                // var target = (ExtPlayer)NAPI.Player.GetPlayerFromName(data.Holder);
                // if (target.IsCharacterData())
                // {
                //     var targetSessionData = target.GetSessionData();
                //     if (targetSessionData == null) return;
                //     
                //     if (amount >= 10000 && targetSessionData.LastBankOperationSum == amount)
                //     {
                //         Admin.AdminsLog(1, $"[ВНИМАНИЕ] Игрок {target.Name}({target.Value}) два раза подряд получил по {amount}$ от {player.Name}({player.Value}) (giveBankMoney)", 1, "#FF0000");
                //         targetSessionData.LastBankOperationSum = 0;
                //     }
                //     else
                //     {
                //         targetSessionData.LastBankOperationSum = amount;
                //     }
                // }
            }
            catch (Exception e)
            {
                Log.Write($"giveBankMoney Exception: {e.ToString()}");
            }
        }
        public static void giveMoney(ExtPlayer player, ExtPlayer target, long amount)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Givemoney)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                MoneySystem.Wallet.Change(target, amount);
                GameLog.Money($"player({characterData.UUID})", $"player({targetCharacterData.UUID})", amount, "admin");
                GameLog.Admin($"{player.Name}", $"giveMoney({amount})", $"{target.Name}");
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы выдали человеку {target.Name} {amount}$", 3000);
                Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Bank, LangFunc.GetText(LangType.Ru, DataName.MoneyIncome, amount), DateTime.Now);
            }
            catch (Exception e)
            {
                Log.Write($"giveMoney Exception: {e.ToString()}");
            }
        }
        public static void OffGiveMoney(ExtPlayer player, string name, long amount)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Offgivemoney)) return;

                var sessionData = player.GetSessionData();
                if (sessionData == null) 
                    return;
                
                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;
                
                if (!Main.PlayerNames.Values.Contains(name) || !Main.PlayerUUIDs.ContainsKey(name))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Человек с таким именем не найден", 3000);
                    return;
                }
                ExtPlayer target = (ExtPlayer) NAPI.Player.GetPlayerFromName(name);
                if (target.IsCharacterData())
                {
                    giveMoney(player, target, amount);
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Игрок был онлайн, поэтому offgivemoney заменён на givemoney", 3000);
                    return;
                }
                int targetuuid = Main.PlayerUUIDs[name];
                Trigger.SetTask(async () =>
                {
                    try
                    {
                        await using var db = new ServerBD("MainDB");//В отдельном потоке

                        var character = await db.Characters
                            .Select(c => new
                            {
                                c.Uuid,
                                c.Money,
                            })
                            .Where(v => v.Uuid == targetuuid)
                            .FirstOrDefaultAsync();

                        if (character == null)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Человек не найден", 3000);
                            return;
                        }

                        var money = Convert.ToInt64(character.Money) + amount;
                        if (money < 0)
                            money = 0;

                        GameLog.Money($"player({characterData.UUID})", $"player({character.Uuid})", amount, "admin");
                        GameLog.Admin($"{sessionData.Name}", $"offGiveMoney({amount})", $"{name}");
                        //Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Bank, LangFunc.GetText(LangType.Ru, DataName.MoneyIncome, amount), DateTime.Now); //НЕ РАБОТАЕТ
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы установили {name} {money}$ (+{amount}$)", 3000);

                        await db.Characters
                            .Where(c => c.Uuid == character.Uuid)
                            .Set(c => c.Money, money)
                            .UpdateAsync();
                    }
                    catch (Exception e)
                    {
                        Log.Write($"OffGiveMoney SetTask Exception: {e.ToString()}");
                    }
                });
            }
            catch (Exception e)
            {
                Log.Write($"OffGiveMoney Exception: {e.ToString()}");
            }
        }
        public static void mutePlayer(ExtPlayer player, ExtPlayer target, int time, string reason)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Mute)) return;
                if (!player.IsCharacterData()) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (player == target) return;
                if (Main.stringGlobalBlock.Any(c => reason.Contains(c)))
                {
                    var characterData = player.GetCharacterData();
                    if (characterData.AdminLVL < 8)
                   {
                    Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в наказании: {reason}");
                    Character.BindConfig.Repository.DeleteAdmin(player);
                    return;
                   }
                }
                if (!CheckMe(player, 0)) return;
                int firstTime = time * 60;
                string deTimeMsg = " минут";
                targetCharacterData.Unmute = firstTime;
                targetCharacterData.VoiceMuted = true;
                if (targetSessionData.TimersData.MuteTimer != null) Timers.Stop(targetSessionData.TimersData.MuteTimer);
                targetSessionData.TimersData.MuteTimer = Timers.Start(1000, () => timer_mute(target));
                target.SetSharedData("vmuted", true);
                NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выдал мут игроку {target.Name}({target.Value}) на {time} {deTimeMsg}. Причина: {reason}");
                GameLog.Admin($"{player.Name}", $"mutePlayer({time}{deTimeMsg}, {reason})", $"{target.Name}");
                Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Calamity,$"{player.Name} выдал Вам мут на {time} {deTimeMsg}. Причина: {reason}", DateTime.Now); 
            }
            catch (Exception e)
            {
                Log.Write($"mutePlayer Exception: {e.ToString()}");
            }
        }
        public static void unmutePlayer(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!player.IsCharacterData()) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (targetCharacterData.Unmute >= 0)
                {
                    targetCharacterData.Unmute = 1;
                    NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} снял мут с игрока {target.Name}({target.Value})");
                    GameLog.Admin($"{player.Name}", $"unmutePlayer", $"{target.Name}");
                    Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Calamity,$"{player.Name} снял с Вас мут.", DateTime.Now);
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "У игрока нет мута", 1500);
            }
            catch (Exception e)
            {
                Log.Write($"unmutePlayer Exception: {e.ToString()}");
            }
        }

        public static void OffMutePlayer(ExtPlayer player, string targetName, int time, string reason)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Offmute)) return;
                ExtPlayer target = (ExtPlayer) NAPI.Player.GetPlayerFromName(targetName);
                var characterData = player.GetCharacterData();
                if (target.IsCharacterData())
                {
                    mutePlayer(player, target, time, reason);
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Игрок был онлайн, поэтому offmute заменён на mute", 3000);
                    return;
                }
                if (!Main.PlayerNames.Values.Contains(targetName) || !Main.PlayerUUIDs.ContainsKey(targetName))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Человек с таким именем не найден", 3000);
                    return;
                }
                if (Main.stringGlobalBlock.Any(c => reason.Contains(c)))
                {
                  if (characterData.AdminLVL < 8)
                   {
                    Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в наказании: {reason}");
                    Character.BindConfig.Repository.DeleteAdmin(player);
                    return;
                   }
                }
                if (player.Name.Equals(targetName)) return;
                if (!CheckMe(player, 0)) return;
                int firstTime = time * 60;
                string deTimeMsg = " минут";
                int targetuuid = Main.PlayerUUIDs[targetName];
                string[] split = targetName.Split('_');

                Character.Save.Repository.SaveUnMute(targetuuid, firstTime);

                NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выдал мут игроку {targetName} в оффлайне на {time} {deTimeMsg}. Причина: {reason}");
                GameLog.Admin($"{player.Name}", $"mutePlayer({time}{deTimeMsg}, {reason})", $"{targetName}");
            }
            catch (Exception e)
            {
                Log.Write($"OffMutePlayer Exception: {e.ToString()}");
            }

        }
        public static void OffUnMutePlayer(ExtPlayer player, string targetName)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Offunmute)) return;
                ExtPlayer target = (ExtPlayer) NAPI.Player.GetPlayerFromName(targetName);
                if (target.IsCharacterData())
                {
                    unmutePlayer(player, target);
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Игрок был онлайн, поэтому offunmute заменён на unmute", 3000);
                    return;
                }
                if (!Main.PlayerNames.Values.Contains(targetName) || !Main.PlayerUUIDs.ContainsKey(targetName))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Человек с таким именем не найден", 3000);
                    return;
                }
                if (player.Name.Equals(targetName)) return;
                int targetuuid = Main.PlayerUUIDs[targetName];
                string[] split = targetName.Split('_');

                Character.Save.Repository.SaveUnMute(targetuuid, 0);
                
                NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} снял мут с игрока {targetName} в оффлайне.");
                GameLog.Admin($"{player.Name}", $"unmutePlayer", $"{targetName}");
            }
            catch (Exception e)
            {
                Log.Write($"OffUnMutePlayer Exception: {e.ToString()}");
            }
        }



        public static void getRb(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Getlogin)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetAccountData = target.GetAccountData();

                if (targetAccountData == null) return;
                int targetRb = targetAccountData.RedBucks;
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"У игрока {target.Name} ({target.Value}) - {targetRb} RedBucks", 5000);
                AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) узнал количество RB у {target.Name} ({target.Value}) - {targetRb}");
            }
            catch (Exception e)
            {
                Log.Write($"getRb Exception: {e.ToString()}");
            }
        }

        public static void getVip(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.GetVip)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetAccountData = target.GetAccountData();

                if (targetAccountData == null) return;
                int targetVip = targetAccountData.VipLvl;
                DateTime targetVipDate = targetAccountData.VipDate;
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"У игрока {target.Name} ({target.Value}) - VIP {targetVip} уровня до {targetVipDate} ", 5000);
                AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) узнал VIP-статус {target.Name} ({target.Value}) - {targetVip}");
            }
            catch (Exception e)
            {
                Log.Write($"getRb Exception: {e.ToString()}");
            }
        }

        public static void getLogin(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Getlogin)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (player == target) return;
                string targetlogin = target.GetLogin();
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Логин игрока {target.Name} ({target.Value}) - {targetlogin}", 5000);
                AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) проверил логин {target.Name} ({target.Value}) - {targetlogin}");
            }
            catch (Exception e)
            {
                Log.Write($"getLogin Exception: {e.ToString()}");
            }
        }
        public static bool CheckMe(ExtPlayer player, byte type)
        {
            try
            {

                var sessionData = player.GetSessionData();

                if (sessionData == null) return false;

                var characterData = player.GetCharacterData();

                if (characterData == null) return false;
                if (characterData.AdminLVL == 0) return false;
                if (Main.ServerNumber == 0 || characterData.AdminLVL == 9) return true;
                int alvl = characterData.AdminLVL;
                int limit = (alvl >= 1 && alvl <= 5) ? 5 : 10;
                switch(type)
                {
                    case 0:
                        if(sessionData.AdminData.MuteCount == limit)
                        {
                            Trigger.SendToAdmins(3, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой безопасности за превышение лимита наказаний");
                            BanMe(player, 1);
                            return false;
                        }
                        sessionData.AdminData.MuteCount++;
                        break;
                    case 1:
                        if (sessionData.AdminData.KickCount == limit)
                        {
                            Trigger.SendToAdmins(3, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой безопасности за превышение лимита наказаний");
                            BanMe(player, 1);
                            return false;
                        }
                        sessionData.AdminData.KickCount++;
                        break;
                    case 2:
                        if (sessionData.AdminData.JailCount == limit)
                        {
                            Trigger.SendToAdmins(3, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой безопасности за превышение лимита наказаний");
                            BanMe(player, 1);
                            return false;
                        }
                        sessionData.AdminData.JailCount++;
                        break;
                    case 3:
                        if (sessionData.AdminData.WarnCount == limit)
                        {
                            Trigger.SendToAdmins(3, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой безопасности за превышение лимита наказаний");
                            BanMe(player, 1);
                            return false;
                        }
                        sessionData.AdminData.WarnCount++;
                        break;
                    case 4:
                        if (sessionData.AdminData.BansCount == limit)
                        {
                            Trigger.SendToAdmins(3, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой безопасности за превышение лимита наказаний");
                            BanMe(player, 1);
                            return false;
                        }
                        sessionData.AdminData.BansCount++;
                        break;
                    case 5:
                        if (sessionData.AdminData.AclearCount == 5)
                        {
                            Trigger.SendToAdmins(3, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой безопасности за превышение лимита наказаний");
                            BanMe(player, 1);
                            return false;
                        }
                        sessionData.AdminData.AclearCount++;
                        break;
                    default:
                        break;
                }
                return true;
            }
            catch (Exception e)
            {
                Log.Write($"CheckMe Exception: {e.ToString()}");
                return false;
            }
        }
        public static void BanMe(ExtPlayer player, byte type)
        {
            try
            {

                var accountData = player.GetAccountData();
                if (accountData == null) return;



                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                string msg = "Забанен системой ";
                switch(type)
                {
                    case 0:
                        msg += "за попытку бана неблокируемых персонажей";
                        break;
                    case 1:
                        msg += "за превышение лимита наказаний в минуту";
                        break;
                    default:
                        break;
                }
                Character.BindConfig.Repository.DeleteAdmin(player);
                Ban.Online(player, DateTime.MaxValue, true, msg, "server");
                GameLog.Ban(-2, characterData.UUID, accountData.Login, DateTime.MaxValue, msg, true);
                player.Kick(msg);
            }
            catch (Exception e)
            {
                Log.Write($"BanMe Exception: {e.ToString()}");
            }
        }

        public static void banPlayer(ExtPlayer player, ExtPlayer target, int time, string reason, bool isSBan = false)
        {
            try
            {

                var accountData = player.GetAccountData();
                if (accountData == null) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (isSBan == true && !CommandsAccess.CanUseCmd(player, AdminCommands.Sban)) return;

                if (!isSBan && !CommandsAccess.CanUseCmd(player, AdminCommands.Ban)) return;
                if (player == target) return;
                int tadmlvl = targetCharacterData.AdminLVL;
                if (tadmlvl == 9)
                {
                    Trigger.SendToAdmins(1, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался забанить {target.Name} ({target.Value}).");
                    BanMe(player, 0);
                    return;
                }
                else if(tadmlvl != 0 && tadmlvl >= characterData.AdminLVL)
                {
                    Trigger.SendToAdmins(3, $"{ChatColors.StrongOrange}[A] {player.Name} ({player.Value}) забанил {target.Name} ({target.Value}) и был забанен системой.");

                    Character.BindConfig.Repository.DeleteAdmin(target);
                    Character.BindConfig.Repository.DeleteAdmin(player);

                    Ban.Online(target, DateTime.MaxValue, false, reason, player.Name);
                    Ban.Online(player, DateTime.MaxValue, false, $"Забанен системой за бан администратора {target.Name}", "server");

                    Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Вы заблокированы навсегда администратором {player.Name}.", 30000);
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Вы заблокированы навсегда системой за бан администратора {target.Name}.", 30000);

                    GameLog.Ban(characterData.UUID, targetCharacterData.UUID, target.GetLogin(), DateTime.MaxValue, reason, false);
                    GameLog.Ban(-2, characterData.UUID, accountData.Login, DateTime.MaxValue, $"Забанен системой за бан администратора {target.Name}", false);
                    
                    target.Kick(reason);
                    player.Kick("Забанен системой за бан администратора");
                }
                else
                {
                    if (Main.stringGlobalBlock.Any(c => reason.Contains(c)))
                    {
                      if (characterData.AdminLVL < 8)
                       {
                        Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в наказании: {reason}");
                        Character.BindConfig.Repository.DeleteAdmin(player);
                        return;
                       }
                    }
                    if (!CheckMe(player, 4)) return;
                    DateTime unbanTime = (time >= 3650) ? DateTime.MaxValue : DateTime.Now.AddDays(time);

                    

                    if (time >= 3650)

                    {

                        if (isSBan == true) AdminsLog(characterData.AdminLVL, $"{player.Name} забанил игрока {target.Name}({target.Value}) без лишнего шума навсегда. Причина: {reason}", 1, "#FFB833", false);

                        else NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} заблокировал персонажа {target.Name}({target.Value}) навсегда. Причина: {reason}");

                    }

                    else

                    {

                        if (isSBan == true) AdminsLog(characterData.AdminLVL, $"{player.Name} забанил игрока {target.Name}({target.Value}) без лишнего шума на {time} дней. Причина: {reason}", 1, "#FFB833", false);

                        else NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} заблокировал персонажа {target.Name}({target.Value}) на {time} дней. Причина: {reason}.");

                    }



                    Ban.Online(target, unbanTime, false, reason, player.Name);

                    Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Вы заблокированы до {unbanTime.Day} {unbanTime.ToString("MMMM")} {unbanTime.Year}г. {unbanTime.Hour}:{unbanTime.Minute}:{unbanTime.Second} (UTC+3).", 30000);
                    Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Причина: {reason}", 30000);

                    GameLog.Ban(characterData.UUID, targetCharacterData.UUID, target.GetLogin(), unbanTime, reason, false);
                    target.Kick(reason);
                }
            }
            catch (Exception e)
            {
                Log.Write($"banPlayer Exception: {e.ToString()}");
            }
        }
        public static void banLoginPlayer(ExtPlayer player, string login, int time, string reason)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Banlogin)) return;



                var characterData = player.GetCharacterData();

                if (characterData == null) 
                    return;

                Trigger.SetTask(async () =>
                {
                    try
                    {
                        var ban = await Ban.GetBanToLogin(login);
                        
                        if (ban != null)
                        {
                            var hard = (ban.Ishard > 0) ? "хард " : "";
                            Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Игрок уже в {hard}бане.", 3000);
                            return;
                        }

                        NAPI.Task.Run(() =>
                        {
                            try
                            {

                                Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Вы забанили логин {login} в оффлайне с причиной {reason}.", 3000);

                                DateTime unbanTime = DateTime.Now.AddDays(time);

                                Ban.OfflineBanToLogin(login, unbanTime, true, reason, "System");

                                GameLog.Ban(-1, -1, login, unbanTime, reason, true);

                                var target = Accounts.Repository.GetPlayerToLogin(login);

                                if (target.IsAccountData())

                                {

                                    AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) в оффлайне забанил логин({login}) {target.Name} ({target.Value}) по причине {reason}");

                                    Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Вы заблокированы до {unbanTime.Day} {unbanTime.ToString("MMMM")} {unbanTime.Year}г. {unbanTime.Hour}:{unbanTime.Minute}:{unbanTime.Second} (UTC+3).", 30000);

                                    Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Причина: {reason}", 30000);

                                    target.Kick(reason);

                                }

                                else AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) в оффлайне забанил логин({login}) по причине {reason}");

                            }

                            catch (Exception e)

                            {

                                Log.Write($"banLoginPlayer NAPI.Task Exception: {e.ToString()}");

                            }



                        });

                    }

                    catch (Exception e)

                    {

                        Log.Write($"banLoginPlayer Task Exception: {e.ToString()}");

                    }

                });
            }
            catch (Exception e)
            {
                Log.Write($"banLoginPlayer Exception: {e.ToString()}");
            }
        }

        public static void unbanLoginPlayer(ExtPlayer player, string login)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Unbanlogin)) return;



                var characterData = player.GetCharacterData();

                if (characterData == null) 
                    return;

                if (!Main.Usernames.ContainsKey(login))
                {
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Такого логина не найдено в системе.", 3000);
                    return;
                }
                Trigger.SetTask(async () =>
                {
                    try
                    {
                        var isBan = await Ban.PardonLogin(login);

                        if (!isBan)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"{login} не находится в бане!", 3000);
                            return;
                        }
                        
                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) разбанил логин({login})");

                                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Логин разблокирован!", 3000);
                            }
                            catch (Exception e)
                            {
                                Log.Write($"unbanLoginPlayer Task.Run Exception: {e.ToString()}");
                            }
                        });
                    }
                    catch (Exception e)
                    {
                        Log.Write($"unbanLoginPlayer Task.Run Exception: {e.ToString()}");
                    }
                });
            }
            catch (Exception e)
            {
                Log.Write($"unbanLoginPlayer Exception: {e.ToString()}");
            }
        }
        public static void hardbanPlayer(ExtPlayer player, ExtPlayer target, int time, string reason)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Hardban)) return;

                var accountData = player.GetAccountData();
                if (accountData == null) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (player == target) return;
                int tadmlvl = targetCharacterData.AdminLVL;
                string targetLogin = target.GetLogin();
                if (tadmlvl == 9)
                {
                    Trigger.SendToAdmins(1, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался забанить хардом {target.Name} ({target.Value}).");
                    BanMe(player, 0);
                    return;
                }
                else if (tadmlvl != 0 && tadmlvl >= characterData.AdminLVL)
                {
                    Trigger.SendToAdmins(3, $"{ChatColors.StrongOrange}[A] {player.Name} ({player.Value}) забанил хардом {target.Name} ({target.Value}) и был забанен системой.");

                    Character.BindConfig.Repository.DeleteAdmin(target);
                    Character.BindConfig.Repository.DeleteAdmin(player);

                    Ban.Online(target, DateTime.MaxValue, true, reason, player.Name);
                    Ban.Online(player, DateTime.MaxValue, true, $"Забанен системой за бан администратора {target.Name}", "server");
                    
                    Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Вы получили хардбан навсегда администратором {player.Name}.", 30000);
                    Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Вы получили хардбан навсегда системой за бан администратора {target.Name}.", 30000);
                    
                    int AUUID = characterData.UUID;
                    GameLog.Ban(AUUID, targetCharacterData.UUID, targetLogin, DateTime.MaxValue, reason, true);
                    GameLog.Ban(-2, AUUID, accountData.Login, DateTime.MaxValue, $"Забанен системой за хардбан администратора {target.Name}", true);
                    
                    target.Kick(reason);
                    player.Kick("Забанен системой за хардбан администратора");
                }
                else
                {
                    if (Main.stringGlobalBlock.Any(c => reason.Contains(c)))
                    {
                  if (characterData.AdminLVL < 8)
                   {
                        Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в наказании: {reason}");
                        Character.BindConfig.Repository.DeleteAdmin(player);
                        return;
                      }
                    }
                    if (Character.Repository.LoginsBlck.Contains(targetLogin))
                    {
                        Trigger.SendToAdmins(3, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался забанить хардом {target.Name} ({target.Value}).");
                        BanMe(player, 0);
                        return;
                    }
                    if (!CheckMe(player, 4)) return;
                    DateTime unbanTime = (time >= 3650) ? DateTime.MaxValue : DateTime.Now.AddDays(time);
                    if (time >= 3650) NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выдал пожизненный хардбан игроку {target.Name}({target.Value}). Причина: {reason}");
                    else NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выдал хардбан игроку {target.Name}({target.Value}) на {time} дней. Причина: {reason}");
                    Ban.Online(target, unbanTime, true, reason, player.Name);
                    EventSys.SendCoolMsg(target,"Администрация", $"ХАРДБАН", $"Вы получили хардбан до {unbanTime.ToString()}. Причина: {reason}. До новых встреч!", "", 15000);  
                    //Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Вы получили хардбан до {unbanTime.ToString()}", 30000);
                    //Notify.Send(target, NotifyType.Warning, NotifyPosition.Center, $"Причина: {reason}", 30000);
                    int AUUID = characterData.UUID;
                    int TUUID = targetCharacterData.UUID;
                    GameLog.Ban(AUUID, TUUID, targetLogin, unbanTime, reason, true);
                    target.Kick(reason);
                }
            }
            catch (Exception e)
            {
                Log.Write($"hardbanPlayer Exception: {e.ToString()}");
            }
        }
        public static void isHardPlayer(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Ishard)) return;
                if (player == target) return;

                if (!target.IsCharacterData()) return;
                Trigger.SetTask(async () =>
                {
                    try
                    {
                        var targetSessionData = target.GetSessionData();

                        if (targetSessionData == null) return;

                        var ban = await Ban.GetIsHard(targetSessionData.RealHWID);

                        if (ban != null)
                        {
                            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"HWID персонажа совпадает с забаненным аккаунтом {ban.Account}", 3000);
                            return;
                        }

                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "HWID персонажа не найден в бане", 3000);

                    }
                    catch (Exception e)
                    {
                        Log.Write($"isHardPlayer Task.Run Exception: {e.ToString()}");
                    }
                });
            }
            catch (Exception e)
            {
                Log.Write($"isHardPlayer Exception: {e.ToString()}");
            }
        }
        [RemoteEvent("DriftModeOn")]
        public void DriftModeOn(ExtPlayer player)
        {
            foreach (Player p in NAPI.Pools.GetAllPlayers())
            {
              Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Дрифт мод включён", 3000);
            }
        }
        [RemoteEvent("DriftModeOff")]
        public void DriftModeOff(ExtPlayer player)
        {
            foreach (Player p in NAPI.Pools.GetAllPlayers())
            {
              Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Дрифт мод выключен", 3000);
            }
        }
        [RemoteEvent("91t4cTcHgaTsG0DM043")]
        public void AcDetectGodMod(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                AdminConsole.AntiCheatLog(player, $"подозревается в использовании чита на бессмертие.");

                using (StreamWriter AcDetectGodMod = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectGodMod.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} возможно использует читы = GodMod\r\n");
                    AcDetectGodMod.Close();
                }
        }
        [RemoteEvent("server:CheatDetection")]
        public void serverCheatDetection(ExtPlayer player, string flag)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (flag == "No Reload") return;
                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"подозревается в использовании чита на {flag}");

                using (StreamWriter AcDetectGodMod = new StreamWriter("IAC-Logs/AntiCheat-RedAge.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectGodMod.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} возможно использует читы = {flag}\r\n");
                    AcDetectGodMod.Close();
                }
        }
        [RemoteEvent("83t4cTcH3aTsS3l3C7W3aP0N")]
        public void AcDetectSelectWeapon(ExtPlayer player)
        {

                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                if (player.Dimension != 0) return;

                AdminConsole.AntiCheatLog(player, $"подозревается в использовании чита на оружие.");

                using (StreamWriter AcDetectSelectWeapon = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectSelectWeapon.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании чита на оружие.\r\n");
                    AcDetectSelectWeapon.Close();
                }
        }
        [RemoteEvent("DetectUnderground")]
        public void DetectUnderground(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"находится под картой.");

                using (StreamWriter AcDetectUnderground = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectUnderground.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} находится под картой.\r\n");
                    AcDetectUnderground.Close();
                }
        }
        [RemoteEvent("iac:noreload")]
        public void iacnoreload(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"подозревается в стрельбе без перезарядки.");

                using (StreamWriter AcDetectiacnoreload = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectiacnoreload.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в стрельбе без перезарядки.\r\n");
                    AcDetectiacnoreload.Close();
                }
        }
        [RemoteEvent("iac:fastshot")]
        public void iacfastshot(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"подозревается в использовании дамагера.");

                using (StreamWriter AcDetectiacfastshot = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectiacfastshot.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании дамагера.\r\n");
                    AcDetectiacfastshot.Close();
                }
        }
        [RemoteEvent("iac:superdamage")]
        public void iacsuperdamage(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"подозревается в использовании дамагера v2.");

                using (StreamWriter AcDetectiacsuperdamage = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectiacsuperdamage.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании дамагера v2.\r\n");
                    AcDetectiacsuperdamage.Close();
                }
        }
        [RemoteEvent("iac:underground")]
        public void iacunderground(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"находится под картой.");

                using (StreamWriter AcDetectiacunderground = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectiacunderground.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} находится под картой.\r\n");
                    AcDetectiacunderground.Close();
                }
        }
        [RemoteEvent("iac:aboveground")]
        public void iacaboveground(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"находится над картой.");

                using (StreamWriter AcDetectiacaboveground = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectiacaboveground.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} находится над картой.\r\n");
                    AcDetectiacaboveground.Close();
                }
        }
        [RemoteEvent("iac:speedhack")]
        public void iacspeedhack(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"подозревается в использовании спидхака.");

                using (StreamWriter AcDetectSpeedHack = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectSpeedHack.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании спидхака.\r\n");
                    AcDetectSpeedHack.Close();
                }
        }
        [RemoteEvent("iac:antiragdoll")]
        public void iacantiragdoll(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, $"подозревается в использовании чита на анти рагдолл.");

                using (StreamWriter AcDetectSelectWeapon = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectSelectWeapon.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании чита на рагдолл.\r\n");
                    AcDetectSelectWeapon.Close();
                }
        }
        [RemoteEvent("iac:highjump")]
        public void iachighjump(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;

                AdminConsole.AntiCheatLog(player, $"подозревается в использовании чита на высокий прыжок.");

                using (StreamWriter AcDetectSelectWeapon = new StreamWriter("IAC-Logs/Anticheat.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectSelectWeapon.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании чита на высокий прыжок.\r\n");
                    AcDetectSelectWeapon.Close();
                }
        }
        [RemoteEvent("D3t3c7cH3aTsA66hP")]
        public void AcDetectAddHP(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                //AdminConsole.AntiCheatLog(player, "подозревается в использовании чита на добавление здоровья.");

                using (StreamWriter AcDetectAddHP = new StreamWriter("IAC-Logs/AnticheatGovno.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectAddHP.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании чита на добавление здоровья.\r\n");
                    AcDetectAddHP.Close();
                }
        }
        [RemoteEvent("D3tTcHaTsN0Cl1Pveh")]
        public void AcDetectNoClipVeh(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, "подозревается в телепорте в автомобиле.");

                using (StreamWriter AcDetectNoClipVeh = new StreamWriter("IAC-Logs/AnticheatGovno.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectNoClipVeh.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в телепорте в автомобиле.\r\n");
                    AcDetectNoClipVeh.Close();
                }
        }
        [RemoteEvent("D3cTcH3sN0Cl1Pcc")]
        public void AcDetectNoClipCC(ExtPlayer player)
        {

                var characterData = player.GetCharacterData();
                if (characterData == null) return;
                var sessionData = player.GetSessionData();
                if (sessionData == null) return;

                if (player.Dimension != 0) return;
                if (!characterData.IsSpawned) return;

                AdminConsole.AntiCheatLog(player, $"подозревается в использовании ноуклипа.");

                using (StreamWriter AcDetectNoClipCC = new StreamWriter("IAC-Logs/AnticheatGovno.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectNoClipCC.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании ноуклипа.\r\n");
                    AcDetectNoClipCC.Close();
                }
        }
        [RemoteEvent("N3wTe4tAcD3ttyft65")]
        public void AcnnhZmH2024ttSS(ExtPlayer player)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;
            var sessionData = player.GetSessionData();
            if (sessionData == null) return;

            if (player.Dimension != 0) return;
            if (!characterData.IsSpawned) return;

            AdminConsole.AntiCheatLog(player, $"подозревается в использовании ноуклипа v2.");

            using (StreamWriter AcnnhZmH2024ttSS = new StreamWriter("IAC-Logs/AnticheatGovno.txt", true, Encoding.UTF8))
            {
                DateTime Time2 = DateTime.Now;
                AcnnhZmH2024ttSS.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании ноуклипа v2.\r\n");
                AcnnhZmH2024ttSS.Close();
            }
        }
        [RemoteEvent("s_ac_noclip")]
        public void s_ac_noclip(ExtPlayer player)
        {


            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, "подозревается в использовании ноуклипа v3.");

                using (StreamWriter AcDetectNoClipCC = new StreamWriter("IAC-Logs/AnticheatGovno.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectNoClipCC.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании ноуклипа v3.\r\n");
                    AcDetectNoClipCC.Close();
                }
        }
        [RemoteEvent("s_ac_teleport")]
        public void s_ac_teleport(ExtPlayer player)
        {


            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, "подозревается в использовании ноуклипа v4.");

                using (StreamWriter AcDetectNoClipCC = new StreamWriter("IAC-Logs/AnticheatGovno.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectNoClipCC.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в использовании ноуклипа v4.\r\n");
                    AcDetectNoClipCC.Close();
                }
        }
        [RemoteEvent("011zzACadetXectadmagentSV_1")]
        public void AcDetect(ExtPlayer player, int count)
        {


            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                AdminConsole.AntiCheatLog(player, $"нажал кнопку открытия чита INSERT, возможно является читером.");

                using (StreamWriter AcDetect = new StreamWriter("IAC-Logs/AnticheatKnopki.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetect.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} нажал кнопку открытия чита 'Insert' | Всего нажатий: {count}\r\n");
                    AcDetect.Close();
                }
        }

	    [RemoteEvent("83t4cTcHHaufJ7834hghjN")]
        public void AcDetectNoClipGGw(ExtPlayer player)
        {


            var characterData = player.GetCharacterData();
            if (characterData == null) return;

                if (player.Dimension != 0) return;
                AdminConsole.AntiCheatLog(player, "подозревается в телепорте на ногах.");

                using (StreamWriter AcDetectNoClipVeh = new StreamWriter("IAC-Logs/AnticheatGovno.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetectNoClipVeh.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в телепорте на ногах.\r\n");
                    AcDetectNoClipVeh.Close();
                }
        }
        [RemoteEvent("011zzACadetXectadmagentSV_")]
        public void AcDetect33(ExtPlayer player, int count)
        {

    
                var characterData = player.GetCharacterData();
                if (characterData == null) return;

                AdminConsole.AntiCheatLog(player, $"нажал кнопку открытия чита 'Del' | Всего нажатий: {count}");

                using (StreamWriter AcDetect1 = new StreamWriter("IAC-Logs/AnticheatKnopki.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetect1.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} нажал кнопку открытия чита 'Del' | Всего нажатий: {count}\r\n");
                    AcDetect1.Close();
                }
        }
        /*[RemoteEvent("011zzACadetXectadmagentSV_0")]
        public void AcDetect1(Player player, int count)
        {

            foreach (Player p in NAPI.Pools.GetAllPlayers())
            {
                //if (p == null || !Main.Players.ContainsKey(p)) return;
                // if (Main.Players[p].AdminLVL >= 1)
                Trigger.SendToAdmins(5, "!{#ff0b06}" + $"[IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value}: нажал кнопку открытия чита 'End' | Всего нажатий: {count}");

                using (StreamWriter AcDetect1 = new StreamWriter("AnticheatKnopki.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    AcDetect1.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value}: нажал кнопку открытия чита 'End' | Всего нажатий: {count}\r\n");
                    AcDetect1.Close();
                }
            }
        }*/
        [RemoteEvent("iac:teleport")]
        public void OnTeleportCheat(ExtPlayer player, string positionPrev, string positionNew, int speed, int dist)
        {

            var characterData = player.GetCharacterData();
            if (characterData == null) return;

            if (player.Dimension != 0) return;
            AdminConsole.AntiCheatLog(player, $"подозревается в телепорте с {positionPrev} на {positionNew}, {speed}, {dist}.");

            using (StreamWriter OnTeleportCheat = new StreamWriter("IAC-Logs/AnticheatKnopki.txt", true, Encoding.UTF8))
            {
                DateTime Time2 = DateTime.Now;
                OnTeleportCheat.Write(Time2 + $" [IAC] {player.Name}[{characterData.UUID}] | ID: {player.Value} подозревается в телепорте с {positionPrev} на {positionNew}, {speed}, {dist}.\r\n");
                OnTeleportCheat.Close();
            }
        }
        [RemoteEvent("CHsysAcBnZvUk11sosi")]
        public static void HardBanWhenExecut(ExtPlayer player)
        {
            var characterData = player.GetCharacterData();
            if (characterData == null) return;

            if (characterData.AdminLVL >= 1)
            {
                AdminConsole.AntiCheatLog(player, "чуть не забанила система.");


                using (StreamWriter HardBanWhenExecutAdmin = new StreamWriter("IAC-Logs/AnticheatAdmin.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    HardBanWhenExecutAdmin.Write(Time2 + $" [IAC] Администратора {player.Name}[{characterData.UUID}] с айди {player.Value} чуть не забанила система\r\n");
                    HardBanWhenExecutAdmin.Close();
                }
                return;
            }
            DateTime unbanTime = DateTime.Now.AddMinutes(9999999);
            string banTimeMsg = "минут";
            string reason = "IAC #00002";
            int time = 9999999;
            if (time > 60)
            {
                banTimeMsg = "часов";
                time /= 60;
                if (time > 24)
                {
                    banTimeMsg = "дней";
                    time /= 24;
                }
            }

            AdminConsole.AntiCheatLog(player, "был заблокирован античитом навсегда за использование запрещенного софта.");

            using (StreamWriter HardBanWhenExecut = new StreamWriter("IAC-Logs/AnticheatBan.txt", true, Encoding.UTF8))
            {
                DateTime Time2 = DateTime.Now;
                HardBanWhenExecut.Write(Time2 + $" [IAC] Античит нашел угрозу для сервера и устранил её , нарушитель - {player.Name}[{characterData.UUID}] был забанен на {time}{banTimeMsg}\r\n");
                HardBanWhenExecut.Close();
            }

            //Ban.OfflineBanToLogin(login, unbanTime, true, reason, "system");
            Trigger.ClientEvent(player, "banpanel");
            Ban.Online(player, unbanTime, true, reason, "system");
            player.Ban(reason);
            Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Вы получили хардбан от античита за использование читов.", 30000);
            Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Причина: IAC #00002", 30000);
            player.Kick(reason);
    }
        public static void offBanPlayer(ExtPlayer player, string name, int time, string reason, bool isHard = false)
        {
            try
            {
                if (!isHard && !CommandsAccess.CanUseCmd(player, AdminCommands.Offban)) return;
                else if (isHard && !CommandsAccess.CanUseCmd(player, AdminCommands.Offhardban)) return;



                var accountData = player.GetAccountData();
                if (accountData == null) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (player.Name == name) return;



                ExtPlayer target = (ExtPlayer) NAPI.Player.GetPlayerFromName(name);

                if (target.IsCharacterData())
                {
                    if (isHard)

                    {

                        hardbanPlayer(player, target, time, reason);

                        Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Игрок был онлайн, поэтому offhardban был заменён на hardban", 3000);

                    }
                    else

                    {

                        hardbanPlayer(player, target, time, reason);

                        Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Игрок был онлайн, поэтому offhardban был заменён на hardban", 3000);

                    }
                    return;
                }


                string prefix = "";
                if (isHard) 
                    prefix = "хард";

                string[] split = name.Split("_");



                Trigger.SetTask(async () =>
                {
                    try
                    {
                        await using var db = new ServerBD("MainDB");//В отдельном потоке

                        var targetCharacter = await db.Characters
                            .Select(v => new
                            {
                                v.Uuid,
                                v.Firstname,
                                v.Lastname,
                                v.Adminlvl,
                            })
                            .Where(c => c.Firstname == split[0] && c.Lastname == split[1])
                            .FirstOrDefaultAsync();
                        
                        Banneds ban = null;

                        if (targetCharacter != null)
                            ban = await Ban.GetBanToUUID(db, targetCharacter.Uuid);

                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                if (targetCharacter == null)
                                {
                                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Игрок не найден", 3000);
                                    return;
                                }
                                if (targetCharacter.Adminlvl == 9)
                                {
                                    Trigger.SendToAdmins(1, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался забанить {prefix} {name} (offline).");
                                    BanMe(player, 0);
                                    return;
                                }
                                if (targetCharacter.Adminlvl != 0 && targetCharacter.Adminlvl >= characterData.AdminLVL)
                                {

                                    string login = Main.GetLoginFromUUID(targetCharacter.Uuid);

                                    if (login != null && Character.Repository.LoginsBlck.Contains(login))
                                    {

                                        Trigger.SendToAdmins(3, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался забанить {prefix} {name} (offline).");

                                        BanMe(player, 0);

                                        return;
                                    }

                                    Trigger.SendToAdmins(3, $"{ChatColors.StrongOrange}[A] {player.Name} ({player.Value}) забанил {name} в оффлайне и был забанен системой.");



                                    Character.BindConfig.Repository.DeleteAdmin(player);



                                    Ban.OfflineBanToNickName(name, DateTime.MaxValue, isHard, reason, player.Name);

                                    Ban.Online(player, DateTime.MaxValue, isHard, $"Забанен системой за бан администратора {name}", "server");



                                    Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Вы заблокированы навсегда системой за офф{prefix}бан администратора {name}.", 30000);



                                    if (login != null) GameLog.Ban(characterData.UUID, targetCharacter.Uuid, login, DateTime.MaxValue, reason, isHard);

                                    else GameLog.Ban(characterData.UUID, targetCharacter.Uuid, "-", DateTime.MaxValue, reason, isHard);



                                    GameLog.Ban(-2, characterData.UUID, accountData.Login, DateTime.MaxValue, $"Забанен системой за офф{prefix}бан администратора {name}", isHard);



                                    player.Kick("Забанен системой за бан администратора");

                                    return;

                                }



                                if (ban != null)

                                {

                                    string hard = (ban.Ishard > 0) ? "хард " : "";

                                    Notify.Send(player, NotifyType.Warning, NotifyPosition.Center, $"Игрок уже в {hard}бане", 3000);

                                    return;

                                }



                                if (Main.stringGlobalBlock.Any(c => reason.Contains(c)))

                                {
                  if (characterData.AdminLVL < 8)
                   {
                                    Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в наказании: {reason}");

                                    Character.BindConfig.Repository.DeleteAdmin(player);

                                    return;
                                 }

                                }



                                if (!CheckMe(player, 4)) return;

                                DateTime unbanTime = (time >= 3650) ? DateTime.MaxValue : DateTime.Now.AddDays(time);

                                if (isHard)
                                {
                                    if (time >= 3650) NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выдал пожизненный хардбан игроку {name} в оффлайне. Причина: {reason}");
                                    else NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выдал хардбан игроку {name} в оффлайне на {time} дней. Причина: {reason}");
                                }
                                else
                                {
                                    if (time >= 3650) NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} заблокировал персонажа {name} в оффлайне навсегда. Причина: {reason}");
                                    else NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} заблокировал персонажа {name} в оффлайне на {time} дней. Причина: {reason}");
                                }



                                Ban.OfflineBanToNickName(name, unbanTime, isHard, reason, player.Name);

                                string login1 = Main.GetLoginFromUUID(targetCharacter.Uuid);

                                if (login1 != null) 
                                    GameLog.Ban(characterData.UUID, targetCharacter.Uuid, login1, unbanTime, reason, isHard);
                                else 
                                    GameLog.Ban(characterData.UUID, targetCharacter.Uuid, "-", unbanTime, reason, isHard);

                            }
                            catch (Exception e)
                            {
                                Log.Write($"offBanPlayer NAPI.Task.Run Exception: {e.ToString()}");

                            }

                        });
                    }
                    catch (Exception e)
                    {
                        Log.Write($"offBanPlayer NAPI.Task.Run 1 Exception: {e.ToString()}");

                    }
                    



                });               
            }
            catch (Exception e)
            {
                Log.Write($"offBanPlayer Exception: {e.ToString()}");
            }
        }
        public static void unbanPlayer(ExtPlayer player, string name)
        {
            try
            {
                if (!Main.PlayerNames.Values.Contains(name))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Такого имени нет!", 3000);
                    return;
                }
                Trigger.SetTask(async () => {
                    try
                    {
                        var isBan = await Ban.Pardon(name);
                        if (!isBan)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"{name} не находится в бане!", 3000);
                            return;
                        }

                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                Trigger.SendToAdmins(1, $"~r~[A] {player.Name} ({player.Value}) снял бан {name}");

                                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Игрок разблокирован!", 3000);

                                GameLog.Admin($"{player.Name}", $"unban", $"{name}");
                            }
                            catch (Exception e)
                            {
                                Log.Write($"unbanPlayer NAPI.Task.Run Exception: {e.ToString()}");
                            }
                        });
                    }
                    catch (Exception e)
                    {
                        Log.Write($"unbanPlayer Task.Run Exception: {e.ToString()}");
                    }

                });
            }
            catch (Exception e)
            {
                Log.Write($"unbanPlayer Exception: {e.ToString()}");
            }
        }
        public static void unhardbanPlayer(ExtPlayer player, string name)
        {
            try
            {
                if (!Main.PlayerNames.Values.Contains(name))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Такого имени нет!", 3000);
                    return;
                }

                Trigger.SetTask(async () =>
                {
                    try
                    {
                        var isBan = await Ban.PardonHard(name);
                        if (!isBan)
                        {
                            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"{name} не находится в бане!", 3000);
                            return;
                        }

                        NAPI.Task.Run(() =>
                        {
                            try
                            {
                                Trigger.SendToAdmins(1, $"~r~[A] {player.Name} ({player.Value}) снял хардбан {name}");

                                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "С игрока снят хардбан!", 3000);
                            }
                            catch (Exception e)
                            {
                                Log.Write($"unhardbanPlayer NAPI.Task.Run Exception: {e.ToString()}");
                            }
                        });

                    }
                    catch (Exception e)
                    {
                        Log.Write($"unhardbanPlayer Task.Run Exception: {e.ToString()}");
                    }
                });
            }
            catch (Exception e)
            {
                Log.Write($"unhardbanPlayer Exception: {e.ToString()}");
            }
        }
        public static async void unbanIp(ExtPlayer player, string ip)
        {
            try
            {
                await using var db = new ServerBD("MainDB");//В отдельном потоке

                var ban = await db.Banned
                    .Where(v => v.Ip == ip)
                    .FirstOrDefaultAsync();
                
                if (ban != null)
                {
                    await db.Banned
                        .Where(b => b.Ip == ip)
                        .Set(b => b.Ip, "-")
                        .UpdateAsync();

                    NAPI.Task.Run(() =>
                    {
                        Trigger.SendToAdmins(1, $"~r~[A] {player.Name} ({player.Value}) разблокировал IP адрес: {ip}");
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "Вы разблокировал IP адрес.", 3000);
                    });
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Этот IP не заблокирован.", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"unbanIp Exception: {e.ToString()}");
            }
        }
        public static void kickPlayer(ExtPlayer player, ExtPlayer target, string reason, bool isSilence)
        {
            try
            {

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (target == player) return;
                if (target.IsCharacterData())
                {
                    if (targetCharacterData.AdminLVL >= characterData.AdminLVL)
                    {
                        Trigger.SendToAdmins(3, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался кикнуть {target.Name} ({target.Value}), который имеет выше уровень администратора.");
                        return;
                    }
                }

                if (isSilence == true && Main.stringGlobalBlock.Any(c => reason.Contains(c)))
                {
                  if (characterData.AdminLVL < 8)
                   {
                    Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в наказании: {reason}");
                    Character.BindConfig.Repository.DeleteAdmin(player);
                    return;
}
                }

                if (!CheckMe(player, 1)) return;
                if (!isSilence)
                {
                    NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} кикнул игрока {target.Name}({target.Value}). Причина: {reason}");
                    GameLog.Admin($"{player.Name}", $"kickPlayer({reason})", $"{target.Name}");
                }
                else
                {
                    Trigger.SendToAdmins(1, "!{#FFB833}" + $"[A] {player.Name} кикнул игрока {target.Name}({target.Value}) без лишнего шума.");

                    GameLog.Admin($"{player.Name}", $"skickPlayer", $"{target.Name}");
                }
                NAPI.Player.KickPlayer(target, reason);
            }
            catch (Exception e)
            {
                Log.Write($"kickPlayer Exception: {e.ToString()}");
            }
        }
        public static void warnPlayer(ExtPlayer player, ExtPlayer target, string reason)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Warn)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (player == target) return;
                if (targetCharacterData.AdminLVL >= characterData.AdminLVL)
                {
                    Trigger.SendToAdmins(3, "!{#FF0000}" + $"[A] {player.Name} ({player.Value}) попытался предупредить {target.Name} ({target.Value}), который имеет выше уровень администратора.");
                    return;
                }
                if (Main.stringGlobalBlock.Any(c => reason.Contains(c)))
                {
                  if (characterData.AdminLVL < 8)
                   {
                    Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в наказании: {reason}");
                    Character.BindConfig.Repository.DeleteAdmin(player);
                    return;
}
                }
                if (!CheckMe(player, 3)) return;
                targetCharacterData.WarnInfo.Admin[targetCharacterData.Warns] = player.Name;
                targetCharacterData.WarnInfo.Reason[targetCharacterData.Warns] = reason;

                targetCharacterData.Warns++;
                targetCharacterData.Unwarn = DateTime.Now.AddDays(14);

                if (target.GetFractionId() > 0)
                    Fractions.Table.Logs.Repository.AddLogs(target, FractionLogsType.UnInvite, "Получил предупреждение");
                
                target.RemoveFractionMemberData();
                target.ClearAccessories();
                Customization.ApplyCharacter(target);

                NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выдал предупреждение игроку {target.Name}({target.Value}). | {targetCharacterData.Warns}/3. Причина: {reason}");

                if (targetCharacterData.Warns >= 3)
                {
                    DateTime unbanTime = DateTime.Now.AddMinutes(43200);
                    targetCharacterData.Warns = 0;
                    targetCharacterData.WarnInfo = new WarnInfo();
                    Ban.Online(target, unbanTime, false, "Warns 3/3", "Server");
                }
                GameLog.Admin($"{player.Name}", $"warnPlayer({reason})", $"{target.Name}");
                Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Calamity,$"{player.Name} выдал Вам WARN | {targetCharacterData.Warns}/3. Причина: {reason}", DateTime.Now); 
                target.Kick("Предупреждение");
            }
            catch (Exception e)
            {
                Log.Write($"warnPlayer Exception: {e.ToString()}");
            }
        }

        public static void killTarget(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Kill)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!target.IsCharacterData()) return;
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) убил игрока {target.Name} ({target.Value})", 1, "#636363", hideAdminLevel: 9);
                if (!targetSessionData.DeathData.IsDying) NAPI.Player.SetPlayerHealth(target, 0);
                else Ems.ReviveFunc(target);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы убили игрока {target.Name}({target.Value})", 3000);
                GameLog.Admin($"{player.Name}", $"killPlayer", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"killTarget Exception: {e.ToString()}");
            }
        }
        public static void ReviveMe(ExtPlayer player)
        {
            try
            {

                var sessionData = player.GetSessionData();

                if (sessionData == null) return;
                if (!sessionData.DeathData.IsDying) return;
                sessionData.DeathData.IsReviving = false;
                Ems.ReviveFunc(player, true);
            }
            catch (Exception e)
            {
                Log.Write($"ReviveMe Exception: {e.ToString()}");
            }
        }

        public static void reviveTarget(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Revive)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!targetSessionData.DeathData.IsDying)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Игрок не мёртв.", 3000);
                    return;
                }
                int id = target.Value;
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) возродил игрока {target.Name} ({target.Value})", 2, "#636363");
                GameLog.Admin($"{player.Name}", $"revivePlayer", $"{target.Name}");
                EventSys.SendCoolMsg(target,"Администрация", "Реанимация", $"Администратор {player.Name} реанимировал Вас", "", 7000); 
                //Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"Администратор {player.Name} реанимировал Вас", 3000);
                ReviveMe(target);
                NAPI.Player.SetPlayerHealth(target, 100);
            }
            catch (Exception e)
            {
                Log.Write($"reviveTarget Exception: {e.ToString()}");
            }
        }
        public static void healTarget(ExtPlayer player, ExtPlayer target, int hp)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Sethp)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!target.IsCharacterData() || targetSessionData.DeathData.IsDying || hp < 0 || hp > 100) return;
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выставил HP({hp}) {target.Name} ({target.Value})", 1, "#636363", hideAdminLevel: 9);
                NAPI.Player.SetPlayerHealth(target, hp);
                Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"Администратор {player.Name} изменил Вам уровень здоровья на {hp}.", 3000);
                GameLog.Admin($"{player.Name}", $"healPlayer({hp})", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"healTarget Exception: {e.ToString()}");
            }
        }
        public static void armorTarget(ExtPlayer player, ExtPlayer target, int ar)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Setar)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (ar <= 0 || ar > 100) return;
                    Chars.Repository.AddNewItem(target, $"char_{targetCharacterData.UUID}", "inventory", ItemId.BodyArmor, 1, ar.ToString());
                    Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выдал Armor({ar}) {target.Name} ({target.Value})");
                    GameLog.Admin($"{player.Name}", $"armorPlayer({ar})", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"armorTarget Exception: {e.ToString()}");
            }
        }
        public static void checkGodmode(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Gm)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!target.IsCharacterData() || targetSessionData.DeathData.IsDying) return;
                int targetHealth = target.Health;
                AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) проверил на GM {target.Name} ({target.Value})");
                target.Eval($"global.localplayer.applyDamageTo({targetHealth - 1}, true);");
                NAPI.Task.Run(() =>
                {
                    try
                    {
                        if (!target.IsCharacterData()) return;
                        if (target.Health >= targetHealth) Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, $"У {target.Name} ({target.Value}) возможно есть GM", 3000);
                        else
                        {
                            Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, $"У {target.Name} ({target.Value}) нет GM", 3000);
                            target.Health = targetHealth;
                        }
                    }
                    catch (Exception e)
                    {
                        Log.Write($"checkGodmode Task Exception: {e.ToString()}");
                    }
                }, 500);
                GameLog.Admin($"{player.Name}", $"checkGm", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"checkGodmode Exception: {e.ToString()}");
            }
        }

        public static void slapPlayer(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Slap)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!target.IsCharacterData()) return;
                NAPI.Entity.SetEntityPosition(target, target.Position + new Vector3(0, 0, 5));
                Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) подкинул {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"Slap", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"slapPlayer Exception: {e.ToString()}");
            }
        }

        /*public static void slapHighPlayer(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.SlapHigh)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!target.IsCharacterData()) return;
                NAPI.Entity.SetEntityPosition(target, target.Position + new Vector3(0, 0, 55));
                GameLog.Admin($"{player.Name}", $"SlapHigh", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"SlapHighPlayer Exception: {e.ToString()}");
            }
        }

        public static void slapVeryHighPlayer(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.SlapVeryHigh)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!target.IsCharacterData()) return;
                NAPI.Entity.SetEntityPosition(target, target.Position + new Vector3(0, 0, 333));
                GameLog.Admin($"{player.Name}", $"SlapVeryHigh", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"slapVeryHighPlayer Exception: {e.ToString()}");
            }
        }*/

        public static void checkMoney(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Checkmoney)) return;

                var characterData = player.GetCharacterData();
                if (characterData == null) 
                    return;

                var targetCharacterData = target.GetCharacterData();
                if (targetCharacterData == null) 
                    return;
                
                MoneySystem.Bank.Data bankAcc = MoneySystem.Bank.Get(Main.PlayerBankAccs[target.Name]);
                
                long bankMoney = 0;
                if (bankAcc != null) 
                    bankMoney = (long)bankAcc.Balance;
                
                Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, $"У {target.Name} {MoneySystem.Wallet.Format(targetCharacterData.Money)}$ | Банк: {MoneySystem.Wallet.Format(bankMoney)}", 3000);
                Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) проверил денежные средства {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"checkMoney", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"checkMoney Exception: {e.ToString()}");
            }
        }
        
        public static void teleportTargetToPlayer(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Metp)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) 

                    return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) 
                    return;

                if (targetCharacterData.AdminLVL >= 6)
                {

                    var targetAdminConfig = targetCharacterData.ConfigData.AdminOption;
                    if (targetAdminConfig.HideMe && characterData.AdminLVL < targetCharacterData.AdminLVL)
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок с таким ID не найден", 3000);
                        //Notify.Send(target, NotifyType.Alert, NotifyPosition.BottomCenter, $"{player.Name} ({player.Value}) попытался телепортировать Вас к себе (/metp)", 3000);
                        return;
                    }
                }
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) телепортировал к себе {target.Name} ({target.Value})", 1, "#636363");
                GameLog.Admin($"{player.Name}", $"metp({player.Position.X}, {player.Position.Y}, {player.Position.Z})", $"{target.Name}");
                NAPI.Entity.SetEntityPosition(target, player.Position);
                Trigger.Dimension(target, UpdateData.GetPlayerDimension(player));
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы телепортировали {target.Name} к себе", 3000);
                //EventSys.SendCoolMsg(target,"Телепорт", "Телепорт", $"{player.Name} телепортировал Вас к себе", "", 7000); 
                //Notify.Send(target, NotifyType.Info, NotifyPosition.BottomCenter, $"{player.Name} телепортировал Вас к себе", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"teleportTargetToPlayer Exception: {e.ToString()}");
            }
        }

        public static void SyncPlayerDim(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.SyncDim)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!target.IsCharacterData()) return;
                Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) сихнронизировал измерение {target.Name} ({target.Value})");
                target.Dimension = player.Dimension;
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы сихнронизировал измерение игроку {target.Name}", 3000);
                GameLog.Admin($"{player.Name}", $"syncdim", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"freezeTarget Exception: {e.ToString()}");
            }
        }
        
        public static void freezeTarget(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Fz)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!target.IsCharacterData()) return;
                Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) заморозил {target.Name} ({target.Value})");
                Trigger.ClientEvent(target, "freeze", true);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы заморозили игрока {target.Name}", 3000);
                GameLog.Admin($"{player.Name}", $"freeze", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"freezeTarget Exception: {e.ToString()}");
            }
        }
        public static void unFreezeTarget(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.UnFz)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!target.IsCharacterData()) return;
                Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) разморозил {target.Name} ({target.Value})");
                Trigger.ClientEvent(target, "freeze", false);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы разморозили игрока {target.Name}", 3000);
                GameLog.Admin($"{player.Name}", $"unfreeze", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"unFreezeTarget Exception: {e.ToString()}");
            }
        }
        
        public static void giveTargetGun(ExtPlayer player, ExtPlayer target, string weapon, string serial)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Givegun)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!target.IsCharacterData()) return;
                /*if (serial.Length != 9)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Серийный номер состоит из 9 символов", 3000);
                    return;
                }*/
                Regex rg = new Regex(@"^[a-z0-9]+$", RegexOptions.IgnoreCase);
                if (!rg.IsMatch(serial))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Неверный ввод серийного номера!", 3000);
                    return;
                }
                ItemId wType = (ItemId)Enum.Parse(typeof(ItemId), weapon);
                if (wType == ItemId.CarCoupon) return;
                if ((Chars.Repository.StrongWeapons.Contains(wType) || Chars.Repository.HeavyWeapons.Contains(wType)) && characterData.AdminLVL <= 5) return;
                if (characterData.AdminLVL >= 8 || (characterData.AdminLVL <= 7 && (Chars.Repository.ItemsInfo[wType].functionType == newItemType.Weapons || Chars.Repository.ItemsInfo[wType].functionType == newItemType.MeleeWeapons)))
                {
                    serial = serial.Replace('\\', '\0');
                    serial = serial.Replace('\'', '\0');
                    serial = serial.Replace('/', '\0');
                    if ( WeaponRepository.GiveWeapon(target, wType, serial) == -1) return;
                    AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выдал оружие ({weapon}|{serial}) {target.Name} ({target.Value})");
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выдали игроку {target.Name} оружие ({weapon})", 3000);
                    GameLog.Admin($"{player.Name}", $"giveGun({weapon},{serial})", $"{target.Name}");
                }
                else Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Доступно с 8 уровня администрирования.", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"giveTargetGun Exception: {e.ToString()}");
            }
        }

        public static void giveTargetCar(ExtPlayer player, ExtPlayer target, string vehicle)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Carcoupon)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (Chars.Repository.isFreeSlots(target, ItemId.CarCoupon) != 0) return;
                Chars.Repository.AddNewItem(target, $"char_{targetCharacterData.UUID}", "inventory", ItemId.CarCoupon, 1, vehicle);
                AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) выдал купон на машину ({vehicle}) {target.Name} ({target.Value})");
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выдали игроку {target.Name} купон на машину ({vehicle})", 3000);
                GameLog.Admin($"{player.Name}", $"giveCarC({vehicle})", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"giveTargetCar Exception: {e.ToString()}");
            }
        }

        public static void giveTargetSkin(ExtPlayer player, ExtPlayer target, string pedModel)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Setskin)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (pedModel.Equals("-1"))
                {
                    if (targetSessionData.AdminSkin)
                    {
                        targetSessionData.AdminSkin = false;
                        target.SetDefaultSkin();
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, "Вы восстановили игроку внешность", 3000);
                    }
                    else
                    {
                        Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игроку не меняли внешность", 3000);
                        return;
                    }
                }
                else
                {
                    PedHash pedHash = NAPI.Util.PedNameToModel(pedModel);
                    if (pedHash != 0)
                    {
                        targetSessionData.AdminSkin = true;
                        target.SetSkin(pedHash);
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы сменили игроку {target.Name} внешность на ({pedModel})", 3000);
                    }
                    else
                    {
                        if (characterData.AdminLVL <= 7) Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Внешности с таким названием не было найдено", 3000);
                        else
                        {
                            targetSessionData.AdminSkin = true;
                            target.SetSkin(NAPI.Util.GetHashKey(pedModel));
                            Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы сменили игроку {target.Name} внешность на ({pedModel})", 3000);
                        }
                        return;
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"giveTargetSkin Exception: {e.ToString()}");
            }
        }
        public static void giveTargetClothes(ExtPlayer player, ExtPlayer target, string weapon, string serial)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Giveclothes)) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (serial.Length < 6 || serial.Length > 12)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"Серийный номер состоит из 6-12 символов", 3000);
                    return;
                }
                ItemId wType = (ItemId)Enum.Parse(typeof(ItemId), weapon);
                if (Chars.Repository.ItemsInfo[wType].functionType != newItemType.Clothes)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Этой командой можно выдавать только предметы одежды", 3000);
                    return;
                }
                try
                {
                    serial = serial.Replace('\\', '\0');
                    serial = serial.Replace('\'', '\0');
                    serial = serial.Replace('/', '\0');
                }
                catch { Log.Write("giveTargetClothes ERROR"); }
                if (Chars.Repository.AddNewItem(target, $"char_{targetCharacterData.UUID}", "inventory", wType, 1, serial) == -1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У игрока недостаточно места в инвентаре", 3000);
                    return;
                }
                GameLog.Admin($"{player.Name}", $"giveClothes({weapon},{serial})", $"{target.Name}");
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы выдали игроку {target.Name} одежду ({weapon.ToString()})", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"giveTargetClothes Exception: {e.ToString()}");
            }
        }
        public static void takeTargetGun(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Delgun)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!target.IsCharacterData()) return;
                Chars.Repository.RemoveAllWeapons(target, true);
                Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"Вы забрали у игрока {target.Name} всё оружие", 3000);
                Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) забрал все оружия {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"takeGuns", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"takeTargetGun Exception: {e.ToString()}");
            }
        }
        #region HCmds
        public static void CMD_Cnum(ExtPlayer player, ExtPlayer target, string a)
        {
            try
            {

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!target.IsCharacterData()) return;
                if (characterData.AdminLVL <= 8 || !NewCasino.Roullete.Roulette.ContainsValue(a) || !NewCasino.Roullete.PlayerData.ContainsKey(target)) return;
                if (NewCasino.Roullete.RouletteTables.Count <= NewCasino.Roullete.PlayerData[target].SelectedTable) return;
                NewCasino.Table table = NewCasino.Roullete.RouletteTables[NewCasino.Roullete.PlayerData[target].SelectedTable];
                if (table.Process) return;
                KeyValuePair<int, string> pair = NewCasino.Roullete.Roulette.FirstOrDefault(p => p.Value.Equals(a));
                if (pair.Equals(default(KeyValuePair<int, string>))) return;
                table.Win = pair.Key;
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"{pair.Value}", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_Cnum Exception: {e.ToString()}");
            }
        }
        public static void CMD_Chnum(ExtPlayer player, int a)
        {
            try
            {

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (characterData.AdminLVL <= 8 || a < 1 || a > 6 || NewCasino.Horses.curentScreen != 0) return;
                NewCasino.Horses.WinHorse = a;
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Лошадь #{a}", 3000);
            }
            catch (Exception e)
            {
                Log.Write($"CMD_Chnum Exception: {e.ToString()}");
            }
        }
        public static void CMD_Cinum(ExtPlayer player, int a, byte b, byte c)
        {
            try
            {

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (characterData.AdminLVL <= 8) return;
                ExtPlayer target = Main.GetPlayerByID(a);

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (!target.IsCharacterData()) return;
                if (b == 255 || c == 255)
                {
                    targetSessionData.CaseWin = 255;
                    targetSessionData.CaseItemWin = 255;
                    Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, "RESET", 1000);
                    return;
                }
                if (b >= Chars.Repository.RouletteCasesData.Count || Chars.Repository.RouletteCasesData[b].RouletteItemsData.Count <= c) return;
                RouletteItemData p = Chars.Repository.RouletteCasesData[b].RouletteItemsData[c];
                if (p == null) return;
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"{Chars.Repository.RouletteCasesData[b].Name} - {p.Name}", 1000);
                targetSessionData.CaseWin = b;
                targetSessionData.CaseItemWin = c;
            }
            catch (Exception e)
            {
                Log.Write($"CMD_Cinum Exception: {e.ToString()}");
            }
        }
        #endregion
        public static void adminSMS(ExtPlayer player, ExtPlayer target, string message)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Asms)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!target.IsCharacterData() || player == target) return;
                Trigger.SendChatMessage(target, $"{ChatColors.Report}Администратор {player.Name} ({player.Value}): {message}");
                Trigger.SendToAdmins(characterData.AdminLVL, $"{ChatColors.Report}[A][ASMS] {player.Name} ({player.Value}) для {target.Name} ({target.Value}): {message}");
                //Notify.Send(target, NotifyType.Info, NotifyPosition.TopCenter, $"Администратор {player.Name}: {message}", 8000);
                EventSys.SendCoolMsg(target,"Администрация", $"{player.Name}", $"{message}", "", 8000);
                GameLog.Admin($"{player.Name}", $"aSMS({message})", $"{target.Name}");
                Trigger.ClientEvent(target, "StartDangerButtonSound_client", "sounds/icq.mp3");
            }
            catch (Exception e)
            {
                Log.Write($"adminSMS Exception: {e.ToString()}");
            }
        }
        public static void checkKill(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Checkkill)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;

                var targetSessionData = target.GetSessionData();

                if (targetSessionData == null) return;
                if (targetSessionData.DeathData.LastDeath == null)
                {
                    Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"У {target.Name} нет данных последней смерти.", 2500);
                    return;
                }
                Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, targetSessionData.DeathData.LastDeath, 7000);
                Admin.AdminLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) проверил данные последней смерти {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"checkKill", $"{target.Name}");
            }
            catch (Exception e)
            {
                Log.Write($"checkKill Exception: {e.ToString()}");
            }
        }
        public static void adminChat(ExtPlayer player, string message)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.A)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                GameLog.AddInfo($"(AChat) игрок #{characterData.UUID} ({player.Value}) написал - {message}");

                message = (characterData.AdminLVL >= 6) ? $"{ChatColors.AdminChat}[A] {ChatColors.AdminChat}{player.Name}{ChatColors.AdminChat} [{characterData.AdminLVL}] ({player.Value}): {message}" : $"{ChatColors.AdminChat}[A] {ChatColors.AdminChat}{player.Name}{ChatColors.AdminChat} [{characterData.AdminLVL}] ({player.Value}): {message}";

                foreach (ExtPlayer foreachPlayer in Main.AllAdminsOnline)
                {

                    var foreachCharacterData = foreachPlayer.GetCharacterData();

                    if (foreachCharacterData == null) continue;
                    if (foreachCharacterData.AdminLVL >= 1) Trigger.SendChatMessage(foreachPlayer, message);
                }
            }
            catch (Exception e)
            {
                Log.Write($"adminChat Exception: {e.ToString()}");
            }
        }
        public static void adminGlobal(ExtPlayer player, string message)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Global)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (characterData.AdminLVL <= 6)
                {
                    if (Main.stringGlobalBlock.Any(c => message.Contains(c)))
                    {
                        Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {player.Name} ({player.Value}) был снят системой за причину в глобале: {message}");
                        Character.BindConfig.Repository.DeleteAdmin(player);
                        return;
                    }
                }
                if (characterData.AdminLVL == 9)
                {
                    NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.DevPrefixChat}{player.Name.Replace('_', ' ')}: {message}");
                    GameLog.Admin($"{player.Name}", $"global({message})", "null");
                    EventSys.SendPlayersToEvent("[Руководитель]", $"{player.Name}", $"{message}", "", 10000);
                }
                else
                {
                    GlobalQueue.Add(GlobalID, (message, player.Name, characterData.AdminLVL, DateTime.Now.AddSeconds(60)));
                    Trigger.SendToAdmins(2, "!{#FFB833}" + $"[A] Запрос от {player.Name} ({player.Value}) на global({message}). Чтобы подтвердить действие - введите: /accept {GlobalID}");
                    GlobalID++;
                }
            }
            catch (Exception e)
            {
                Log.Write($"adminGlobal Exception: {e.ToString()}");
            }
        }

        public static void adminGlobalAccept(ExtPlayer player, int id)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Accept)) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (!GlobalQueue.ContainsKey(id))
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "К сожалению, запроса подтверждения global с таким ID не существует.", 3000);
                    return;
                }
                if (GlobalQueue[id].Item4 < DateTime.Now)
                {
                    GlobalQueue.Remove(id);
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Время выполнения запроса истекло (60 секунд).", 3000);
                    return;
                }
                if (GlobalQueue[id].Item2 == player.Name)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Подтвердить может только другой администратор!", 3000);
                    return;
                }
                AdminsLog(characterData.AdminLVL, $"{player.Name} ({player.Value}) подтвердил запрос на global({GlobalQueue[id].Item2})");
                NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefixChat}{GlobalQueue[id].Item2.Replace('_', ' ')}: {GlobalQueue[id].Item1}");
                GameLog.Admin($"{GlobalQueue[id].Item2}", $"global({GlobalQueue[id].Item1})", "null");
                GameLog.Admin($"{player.Name}", $"globalAccept({GlobalQueue[id].Item2})", "null");
                GlobalQueue.Remove(id);
            }
            catch (Exception e)
            {
                Log.Write($"adminGlobalAccept Exception: {e.ToString()}");
            }
        }
        public static void sendPlayerToDemorgan(ExtPlayer admin, ExtPlayer target, int time, string reason)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(admin, AdminCommands.Jail)) return;
                var targetSessionData = target.GetSessionData();
                if (targetSessionData == null) return;
                if (!target.IsCharacterData()) return;
                if (Main.stringGlobalBlock.Any(c => reason.Contains(c)))
                {
                    Trigger.SendToAdmins(1, $"{ChatColors.Red}[A] {admin.Name} ({admin.Value}) был снят системой за причину в наказании: {reason}");
                    Character.BindConfig.Repository.DeleteAdmin(admin);
                    return;
                }
                if (!CheckMe(admin, 2)) return;
                int firstTime = time * 60;
                string deTimeMsg = " минут";
                var targetCharacterData = target.GetCharacterData();
                if (targetCharacterData.DemorganTime > 0)
                {
                    Notify.Send(admin, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок уже находится в деморгане.", 3000);
                    return;
                }

                NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{admin.Name} посадил в деморган {target.Name}({target.Value}) на {time} {deTimeMsg}. Причина: {reason}");

                targetCharacterData.DemorganInfo.Admin = admin.Name;
                targetCharacterData.DemorganInfo.Reason = reason;
                targetCharacterData.ArrestTime = 0;
                targetCharacterData.ArrestType = 0;
                targetCharacterData.DemorganTime = firstTime;
                //
                VehicleManager.WarpPlayerOutOfVehicle(target, false);
                //
                FractionCommands.unCuffPlayer(target);
                //
                targetSessionData.CuffedData.CuffedByCop = false;
                targetSessionData.CuffedData.CuffedByMafia = false;
                //
                target.Position = DemorganPositions[Main.rnd.Next(3)] + new Vector3(0, 0, 1.5);
                target.Dimension = 4523763;
                //
                var admins = admin.Name;

                if (targetSessionData.TimersData.ArrestTimer != null) Timers.Stop(targetSessionData.TimersData.ArrestTimer);
                targetSessionData.TimersData.ArrestTimer = Timers.Start(1000, () => timer_demorgan(target));
                //
                Trigger.ClientEvent(target, "client.demorgan", true);

                target.Eval($"mp.game.audio.playSoundFrontend(-1, \"Deliver_Pick_Up\", \"HUD_FRONTEND_MP_COLLECTABLE_SOUNDS\", true);");
                target.SetSharedData("HideNick", false);
                //
                Chars.Repository.RemoveAllWeapons(target, true, true, armour: false);
                GameLog.Admin(admin.Name, $"demorgan({time}{deTimeMsg},{reason})", target.Name);
                //Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Calamity,$"{admin.Name} отправил Вас в деморган на {time} {deTimeMsg}. Причина: {reason}", DateTime.Now); 
                EventSys.SendCoolMsg(target,"Администрация", $"{admin.Name}", $"Отправил Вас в деморган на {time} {deTimeMsg}. Причина: {reason}", "", 30000); 
                //
            }
            catch (Exception e)
            {
                Log.Write($"sendPlayerToDemorgan Exception: {e.ToString()}");
            }
        }
        public static void releasePlayerFromDemorgan(ExtPlayer player, ExtPlayer target)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Unjail)) return;

                var targetCharacterData = target.GetCharacterData();

                if (targetCharacterData == null) return;
                if (targetCharacterData.DemorganTime <= 1)
                {
                    Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, "Игрок не находится в спец.тюрьме.", 3000);
                    return;
                }
                targetCharacterData.DemorganTime = 0;
                Trigger.ClientEvent(target, "client.stop.demorgan");
                NAPI.Task.Run(() => {
                    Trigger.ClientEvent(target, "stop:JailBar::client");
                }, 1000);

            NAPI.Chat.SendChatMessageToAll($"{CommandsAccess.AdminPrefix}{player.Name} выпустил из деморгана {target.Name} ({target.Value})");
                GameLog.Admin($"{player.Name}", $"undemorgan", $"{target.Name}");
                //Players.Phone.Messages.Repository.AddSystemMessage(target, (int)DefaultNumber.Calamity,$"{player.Name} выпустил Вас из деморгана.", DateTime.Now);
                EventSys.SendCoolMsg(target,"Администрация", $"{player.Name}", $"Выпустил Вас из деморгана. Приятной игры и больше не нарушайте! :)", "", 15000);
                Trigger.ClientEvent(target, "client.stop.demorgan");
                
            }
            catch (Exception e)
            {
                Log.Write($"releasePlayerFromDemorgan Exception: {e.ToString()}");
            }
        }

        public static PedHash[] DemorganSkins = new PedHash[14]
        {
            //Наземные животные
            PedHash.Cat,
            PedHash.Chop,
            PedHash.Husky,
            PedHash.Poodle,
            PedHash.Pug,
            PedHash.Rabbit,
            PedHash.Retriever,
            PedHash.Rottweiler,
            PedHash.Shepherd,
            PedHash.Westy,
            //Птицы
            PedHash.Seagull,
            PedHash.ChickenHawk,
            PedHash.Crow,
            PedHash.Pigeon
        };

        public static Vector3[] DemorganPositions = new Vector3[3]
        {
            new Vector3(1628.8888, 2569.866, 45.5472),
            new Vector3(1642.81, 2569.8044, 45.56485),
            new Vector3(1652.5691, 2570.0784, 45.53577)
            //new Vector3(975.72144, -1899.6904, -60.24239),
            //new Vector3(1000.6163, -1855.4231, -60.242428),
            //new Vector3(999.9455, -1841.8416, -60.24244)
        };
        private static ExtPlayer target;

        public static void timer_demorgan(ExtPlayer player)
        {
            try
            {

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                var time = characterData.DemorganTime / 60;
                Trigger.ClientEvent(player, "update:JailTime::client", time);
                if (characterData.DemorganTime-- <= 0)
                {
                    Fractions.FractionCommands.freePlayer(player, true);
                    
                }
            }
            catch (Exception e)
            {
                Log.Write($"timer_demorgan Exception: {e.ToString()}");
            }
        }
        public static void timer_mute(ExtPlayer player)
        {
            try
            {

                var sessionData = player.GetSessionData();

                if (sessionData == null) return;

                var characterData = player.GetCharacterData();

                if (characterData == null) return;
                if (characterData.Unmute-- <= 0)
                {
                    if (sessionData.TimersData.MuteTimer != null)
                    {
                        Timers.Stop(sessionData.TimersData.MuteTimer);
                        sessionData.TimersData.MuteTimer = null;
                        characterData.Unmute = 0;
                        if (characterData.DemorganTime <= 0)
                        {
                            NAPI.Task.Run(() =>
                            {
                                try
                                {
                                    if (characterData == null || player == null) return;
                                    characterData.VoiceMuted = false;
                                    player.SetSharedData("vmuted", false);
                                    Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Mute был снят, не нарушайте больше!", 3000);
                                }
                                catch (Exception e)
                                {
                                    Log.Write($"timer_mute Task Exception: {e.ToString()}");
                                }
                            });
                        }
                        else Notify.Send(player, NotifyType.Warning, NotifyPosition.BottomCenter, "Mute был снят, но воспользоваться голосовым чатом Вы сможете после истечения срока другого наказания.", 10000);
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"timer_mute Exception: {e.ToString()}");
            }
        }
        /*
        public static void respawnAllCars(ExtPlayer player)
        {
            try
            {
                if (!CommandsAccess.CanUseCmd(player, AdminCommands.Spvehall)) return;
                List<Vehicle> all_vehicles = NAPI.Pools.GetAllVehicles();

                foreach (Vehicle vehicle in all_vehicles)
                {
                    if (VehicleManager.GetVehicleOccupants(vehicle).Count >= 1) continue;
                    if (vehicleLocalData != null)
                    {
                        VehicleStreaming.VehiclesData data = vehicle.GetVehicleLocalData();

                        switch (vehicleLocalData.Access)
                        {
                            case "FRACTION":
                                RespawnFractionCar(vehicle);
                                break;
                            case "GANGDELIVERY":
                            case "MAFIADELIVERY":
                            case "BIKERDELIVERY":
                                VehicleStreaming.DeleteVehicle(vehicle);
                                break;
                            default:
                                continue;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Log.Write($"respawnAllCars Exception: {e.ToString()}");
            }
        }
        */

        [RemoteEvent("saveEspState")]
        public void ClientEvent_SaveEspState(ExtPlayer player, byte state)
        {
            try
            {

                var characterData = player.GetCharacterData();

                if (characterData == null)

                    return;



                var adminConfig = characterData.ConfigData.AdminOption;
                adminConfig.ESP = state;
            }
            catch (Exception e)
            {
                Log.Write($"ClientEvent_SaveEspState Exception: {e.ToString()}");
            }
        }
        public static void RespawnFractionCar(ExtVehicle vehicle)
        {
            try
            {
                var vehicleLocalData = vehicle.GetVehicleLocalData();
                if (vehicleLocalData != null)
                {
                    if (vehicleLocalData.LoaderMats != null)
                    {
                        ExtPlayer loader = vehicleLocalData.LoaderMats;
                        var loaderSessionData = loader.GetSessionData();

                        if (loaderSessionData != null)
                        {
                            Notify.Send(loader, NotifyType.Warning, NotifyPosition.BottomCenter, $"Загрузка материалов отменена, так как машина покинула чекпоинт", 3000);

                            if (loaderSessionData.TimersData.LoadMatsTimer != null)
                            {
                                Timers.Stop(loaderSessionData.TimersData.LoadMatsTimer);
                                loaderSessionData.TimersData.LoadMatsTimer = null;
                            }
                        }
                        vehicleLocalData.LoaderMats = null;
                    }
                    Fractions.Configs.RespawnFractionCar(vehicle);
                }
            }
            catch (Exception e)
            {
                Log.Write($"RespawnFractionCar Exception: {e.ToString()}");
            }
        }

        internal static void setPlayerAdminGroup(ExtPlayer player, ExtPlayer extPlayer)
        {
            throw new NotImplementedException();
        }
    }

    public class Group
    {
        public static string[] GroupNames = new string[6]
        {
            "Игрок",
            "Silver VIP",
            "Gold VIP",
            "Platinum VIP",
            "Calamity Premium",
            "[MEDIA] VIP",
        };
        public static float[] GroupPayAdd = new float[6]
        {
            1.0f,
            1.0f,
            1.15f,
            1.25f,
            1.35f,
            1.35f,
        };
        public static int[] GroupAddPayment = new int[6]
        {
            0,
            50,
            70,
            110,
            200,
            200,
        };

        public static int[] GroupMaxBusinesses = new int[6]
        {
            1,
            1,
            1,
            1,
            1,
            1,
        };
        public static int[] GroupEXP = new int[6]
        {
            1,
            1,
            2,
            2,
            3,
            3,
        };
    }
}
