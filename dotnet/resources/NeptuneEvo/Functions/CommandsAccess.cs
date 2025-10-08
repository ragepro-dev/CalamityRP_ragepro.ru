using Database;
using GTANetworkAPI;
using NeptuneEvo.Handles;
using LinqToDB;
using NeptuneEvo.Accounts;
using NeptuneEvo.Players.Models;
using NeptuneEvo.Players;
using NeptuneEvo.Character.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using Newtonsoft.Json;
using Calamity.SDK;
using System;
using System.Collections.Generic;
using System.Linq;

using System.Collections.Concurrent;
using System.Threading.Tasks;
using System.Threading;
using NeptuneEvo.Core;
using NeptuneEvo.Database.Models;
using NeptuneEvo.Fractions;

namespace NeptuneEvo.Functions
{
    public enum AdminLevel {
        None = 0,
        Admin1,
        Admin2,
        Admin3,
        Admin4,
        Admin5,
        Admin6,
        Admin7,
        Main,
        Director,
    }
    public static class AdminCommands
    {
        public const string Id = "id";
        public const string playanimsoundtest = "playanimsoundtest";
        public const string Players = "players";
        public const string Admins = "admins";
        public const string A = "a";
        public const string Checkkill = "checkkill";
        public const string Sp = "spec";
        public const string Inv = "inv";
        public const string Agm = "agm";
        public const string Tpc = "tpc";
        public const string Kl = "kl";
        public const string Checkdim = "checkdim";
        public const string Setdim = "setdim";
        public const string Fz = "freeze";
        public const string UnFz = "unfreeze";
        public const string Mute = "mute";
        public const string Offmute = "offmute";
        public const string Offunmute = "offunmute"; //+
        public const string Unmute = "unmute";
        public const string Flip = "flip";
        public const string Stats = "stats";
        public const string Offstats = "offstats";
        public const string Mypos = "mypos";
        public const string Nhistory = "nhistory";
        public const string Checkwanted = "checkwanted";
        public const string Hp = "hp"; //+
        public const string Asms = "asms";
        public const string Redname = "redname";
        public const string Redvest = "redvest";
        public const string Slap = "slap";
        public const string TakeMask = "takemask";
        public const string Tpcarnumber = "tpcarnumber";
        public const string SyncDim = "syncdim";

        public const string Kick = "kick";
        public const string Jail = "ajail"; //+
        public const string Unjail = "unjail";
        public const string Offjail = "offajail";
        public const string Offunjail = "offunajail"; //+
        public const string Carnumber = "carnumber"; //+
        public const string Givecarnumber = "givecarnumber"; //+
        public const string Check = "check"; //+
        public const string Spveh = "spveh"; //+
        public const string Spvehid = "spvehid"; //+
        public const string Afuel = "fuel";
        public const string Fixcar = "fixcar";
        public const string Fixcarid = "fixcarid";//=+++++++++++++++++++++++
        public const string offDelleader = "offDelleader";

        public const string Ban = "ban";
        public const string Warn = "warn";
        public const string Checkmoney = "checkmoney";
        public const string Sethp = "sethp"; //+
        public const string Delad = "delad";
        public const string Tp = "tp";
        public const string Spawn = "spawn";
        public const string Backrooms = "backrooms";
        public const string az = "az";
        public const string Metp = "gh"; //+
        public const string Metpcar = "getcar"; //+
        public const string Metpcarnumber = "getcarnumber";
        public const string Setdimcar = "setdimcar"; //+
        public const string Tpcar = "tpcar"; //+    
        public const string Gm = "gm";
        public const string Kill = "kill";
        public const string Createmp = "createmp";
        public const string Startmp = "startmp";
        public const string Stopmp = "stopmp";
        public const string Mpveh = "mpveh";
        public const string Mpreward = "mpreward";
        public const string Mpkick = "mpkick";
        public const string Banmp = "banmp";
        public const string Unbanmp = "unbanmp";
        public const string Mphp = "mphp";
        public const string Mpplayers = "mpplayers";
        public const string Mpo = "mpo"; //+
        public const string Skin = "skin"; //+
        public const string Clear = "clear";
        public const string mpskin = "mpskin";
        public const string mpskins = "mpskins";
        public const string mppos = "mppos";

        public const string Offwarn = "offwarn";
        public const string Hardban = "hardban";
        public const string PritonBan = "pritonban";
        public const string Offhardban = "offhardban";
        public const string Gplplallg = "Players";
        public const string Offban = "offban";
        public const string Global = "global"; //+
        public const string Veh = "veh";
        public const string InVeh = "inveh";
        public const string Delveh = "delveh"; //+
        public const string Delvehid = "delvehid"; //+
        public const string Delvehall = "delvehall"; //+
        public const string Delmyveh = "delmyveh"; //+
        
        public const string Sendcreator = "sendcreator";
        public const string Delobj = "delobj"; //+
        public const string Revive = "rescue";
        public const string Aclear = "aclear";
        public const string Agl = "agl";
        public const string Unbanip = "unbanip";
        public const string SkipQuest = "skipquest";

        public const string Unwarn = "unwarn";
        public const string Offunwarn = "offunwarn";
        public const string Unban = "unban";
        public const string Unhardban = "unhardban";
        public const string Setleader = "setleader";
        public const string Delleader = "delleader";
        public const string Deljob = "deljob";
        public const string Delfrac = "delfrac";
        public const string Offdelfrac = "offdelfrac";
        public const string Skick = "skick";
        public const string Sban = "sban";
        public const string Setar = "setar"; //+
        public const string Givegun = "givegun"; //+
        public const string Delgun = "delgun"; //+
        public const string Giveammo = "giveammo";
        public const string Setname = "setname"; //+
        public const string Setnameoff = "setnameoff"; //+
        public const string Setbizmafia = "setbizmafia";
        public const string Setcolour = "setcolour";
        public const string Goadditem = "goadditem";
        public const string Nalog = "nalog";
        public const string Acancel = "acancel";

        public const string Setskin = "setskin";
        public const string Elections = "elections"; //+
        public const string Sc = "sc";
        public const string Sac = "sac";
        public const string Pa = "pa";
        public const string Sa = "sa";
        public const string Szstate = "szstate";
        public const string Ishard = "ishard";
        public const string Promosync = "promosync";
        public const string Bonussync = "bonussync";//++++++++++++++++++++
        public const string Alog = "alog";
        public const string Accept = "accept";

        public const string Restart = "restart"; //+
        public const string Save = "save";
        public const string Deladmin = "deladmin";
        public const string Offdeladmin = "offdeladmin";
        public const string Arank = "arank"; //+
        public const string Offarank = "offarank"; //+
        public const string Givevip = "givevip"; //+
        public const string Giveexp = "giveexp";
        public const string Givelvl = "givelvl";
        public const string Payday = "payday";
        public const string Offgivevip = "offgivevip"; //+
        public const string Additem = "additem"; //+
        public const string Carcoupon = "carcoupon"; //+
        public const string Spvehs = "spvehs"; //+
        public const string SaveServer = "saveserver"; //+
        public const string CheckSoft = "checksoft"; //+
        public const string CheckOver = "checkover"; //+ 
        public const string AllSetProd = "allsetprod"; //+
        public const string hardbanTarget = "hardbanTarget"; //+
        public const string Invis = "invis";
        public const string startairdrop = "startairdrop";

        public const string Att = "att";
        public const string Givereds = "givecoins";
        public const string Giveredsall = "givecoinsall";
        public const string Givecase = "givecase";
        public const string Setadmin = "setadmin";
        public const string Givemoney = "givemoney";
        public const string Offgivemoney = "offgivemoney";
        public const string Giveclothes = "giveclothes";
        public const string Hidenick = "hidenick";
        public const string Hideme = "hideme";
        public const string Newsimcard = "newsimcard";
        public const string Takeoffbiz = "takeoffbiz";
        public const string Fsetcmd = "fsetcmd";
        public const string Medialist = "medialist";
        public const string PlayersOnline = "PlayersOnline";
        public const string Vlist = "vlist";
        public const string Setprod = "setprod";
        public const string Createbusiness = "createbusiness";
        public const string Createunloadpoint = "createunloadpoint";
        public const string Changebiztax = "changebiztax";
        public const string Deletebusiness = "deletebusiness";
        public const string Setvehcord = "setvehcord";

        public const string Setproductbyindex = "setproductbyindex";
        public const string Deleteproducts = "deleteproducts";
        public const string Changebizprice = "changebizprice";
        public const string Changehouseprice = "changehouseprice";
        public const string Changestock = "changestock";
        public const string Vehchange = "vehchange";
        public const string Startmatwars = "startmatwars";
        public const string Stopmatwars = "stopmatwars";
        public const string Housetypeprice = "housetypeprice";
        public const string Delhouseowner = "delhouseowner";
        public const string Stt = "stt";
        public const string Dmgmodif = "dmgmodif";
        public const string Svm = "svm";
        public const string Svn = "svn";
        public const string Svh = "svh";
        public const string Setfractun = "setfractun";
        public const string Setfracveh = "setfracveh";
        public const string Vehs = "vehs";
        public const string Fclear = "fclear";
        public const string Vehcustom = "vehcustom";
        public const string Vehcustompcolor = "vehcustompcolor";
        public const string Vehcustomscolor = "vehcustomscolor";
        public const string Sl = "sl";
        public const string Sw = "sw";
        public const string St = "st";
        public const string loadipl = "loadipl";
        public const string unloadipl = "unloadipl";
        public const string loadprop = "loadprop";
        public const string unloadprop = "unloadprop";
        public const string starteffect = "starteffect";
        public const string stopeffect = "stopeffect";
        public const string offgivereds = "offgivereds";
        public const string ptime = "ptime";
        public const string createsafe = "createsafe";
        public const string removesafe = "removesafe";
        public const string setvehdirt = "setvehdirt";
        public const string givehc = "givehc";
        public const string givehcrad = "givehcrad";
        public const string tr_ev_start = "tr_ev_start";
        public const string setgarage = "setgarage";
        public const string creategarage = "creategarage";
        public const string removegarage = "removegarage";
        public const string createhouse = "createhouse";
        public const string tphouse = "tphouse";
        public const string tpbiz = "tpbiz";
        public const string setparkplace = "setparkplace";
        public const string removehouse = "removehouse";
        public const string housechange = "housechange";
        public const string setbliporg = "setbliporg";
        public const string setgunlic = "setgunlic";
        public const string setmedlic = "setmedlic";
        public const string delbliporg = "delbliporg";
        public const string setmicrophone = "setmicrophone";
        public const string setfamily = "setfamily";
        public const string Crimeban = "crimeban";
        public const string Offcrimeban = "offcrimeban";
        public const string Uncrimeban = "uncrimeban";
        public const string Offuncrimeban = "offuncrimeban";

        public const string Banlogin = "banlogin";
        public const string Gid = "gid";
        public const string Getlogin = "getlogin";
        public const string GetRb = "getrb";
        public const string GetVip = "getvip";
        public const string Unbanlogin = "unbanlogin";
        public const string Connecttype = "connecttype";
        public const string Fixmerger = "fixmerger";
        public const string MoneyMultiplier = "MoneyMultiplier";
        public const string Expmultiplier = "expmultiplier";
        public const string Ecosync = "ecosync";
        public const string Bansync = "bansync";
        public const string Updateadminaccess = "updateadminaccess";
        public const string Defaultadminaccess = "defaultadminaccess";

        public const string Tsc = "tsc";

        public const string Enablefunc = "enablefunc";
        public const string Refresh = "refresh";
        public const string Drone = "drone";
        public const string RefresEverydayAward = "refreseverydayaward";
        public const string Refreshsystemstate = "refreshsystemstate";

        public const string UpdateCDN = "updatecdn";
        
        public const string DelObjects = "delobjects";
        
        public const string ReloadResources = "reloadresources";

        public const string StartCam = "startcam";
    }
    
    public static class VipCommands
    {
        public const string Cam = "cam"; 
        public const string Camtime = "camtime"; //+
    }

    class CommandsAccess : Script
    {
        private static readonly nLog Log = new nLog("Functions.CommandsAccess");

        public static string AdminPrefix = "!{#DF5353}[Администратор] ";
        public static string AdminPrefixChat = "~r~[Администратор] ";

        public static string DevPrefix = "!{#ff0f0f}[Руководитель] ";
        public static string DevPrefixChat = "~r~!{#ff0f0f}[Руководитель] ";

        private static string DefaultAdminAccess = JsonConvert.SerializeObject(new Dictionary<string, sbyte>()
        {
            { AdminCommands.Id, 1 },
            { AdminCommands.Admins, 1 },
            { AdminCommands.A, 1 },
            { AdminCommands.Inv, 9 },
            { AdminCommands.Agm, 1 },
            { AdminCommands.Tpc, 9 },
            { AdminCommands.Kl, 9 },
            { AdminCommands.Checkdim, 1 },
            { AdminCommands.Setdim, 9 },
            { AdminCommands.Fz, 9 },
            { AdminCommands.UnFz, 9 },
            { AdminCommands.Mute, 9 },
            { AdminCommands.Offmute, 9 },
            { AdminCommands.Offunmute, 9 },
            { AdminCommands.Players, 9 },
            { AdminCommands.Unmute, 9 },
            { AdminCommands.Flip, 9 },
            { AdminCommands.Stats, 9 },
            { AdminCommands.Offstats, 9 },
            { AdminCommands.Mypos, 9 },
            { AdminCommands.Nhistory, 9 },
            { AdminCommands.Checkwanted, 9 },
            { AdminCommands.Sp, 9 },
            { AdminCommands.Hp, 1 },
            { AdminCommands.Asms, 1 },
            { AdminCommands.Redname, 1 },
            { AdminCommands.Redvest, 9 },
            { AdminCommands.Slap, 9 },
            { AdminCommands.ptime, 9},
            { AdminCommands.TakeMask, 9},
            { AdminCommands.Tpcarnumber, 2 },
            { AdminCommands.Tp, 1 },
            { AdminCommands.Gplplallg, 9 },
            { AdminCommands.Invis, 9 },

            { AdminCommands.Spawn, 9 },
            { AdminCommands.Backrooms, 9 },
            { AdminCommands.az, 9 },
            { AdminCommands.Checkkill, 9 },
            { AdminCommands.Kick, 9 },
            { AdminCommands.Jail, 9 },
            { AdminCommands.Unjail, 9 },
            { AdminCommands.Offjail, 9 },
            { AdminCommands.Offunjail, 9 },
            { AdminCommands.Carnumber, 29 },
            { AdminCommands.Check, 9 },
            { AdminCommands.Fixcar, 9 },
            { AdminCommands.Fixcarid, 9 },
            { AdminCommands.Spveh, 9 },
            { AdminCommands.Spvehid, 9 },

            { AdminCommands.Ban, 9 },
            { AdminCommands.Warn, 9 },
            { AdminCommands.Checkmoney, 9 },
            { AdminCommands.Sethp, 9 },
            { AdminCommands.Delad, 9 },
            { AdminCommands.Metp, 1 },
            { AdminCommands.Metpcar, 1 },
            { AdminCommands.Metpcarnumber, 9 },
            { AdminCommands.Setdimcar, 9 },
            { AdminCommands.Tpcar, 9 },
            { AdminCommands.Gm, 9 },
            { AdminCommands.Kill, 9 },
            { AdminCommands.Createmp, 9 },
            { AdminCommands.Startmp, 9 },
            { AdminCommands.Stopmp, 9 },
            { AdminCommands.Mpveh, 9 },
            { AdminCommands.Mpkick, 9 },
            { AdminCommands.Banmp, 9 },
            { AdminCommands.Unbanmp, 9 },
            { AdminCommands.Mphp, 9 },
            { AdminCommands.SyncDim, 9},
            { AdminCommands.Mpplayers, 9 },
            { AdminCommands.Mpo, 9 },
            { AdminCommands.tphouse, 9 },
            { AdminCommands.tpbiz, 9 },
            { AdminCommands.Clear, 9 },
            { AdminCommands.mpskin, 9 }, 
            { AdminCommands.mpskins, 9 },
            { AdminCommands.mppos, 9 },

            { AdminCommands.Offwarn, 9 },
            { AdminCommands.Hardban, 9 },
            { AdminCommands.Offhardban, 9 },
            { AdminCommands.Offban, 9 },
            { AdminCommands.Global, 9 },
            { AdminCommands.Veh, 9 },
            { AdminCommands.InVeh, 9 },
            { AdminCommands.Delveh, 1 },
            { AdminCommands.Delvehid, 9 },
            { AdminCommands.Delvehall, 9 },
            { AdminCommands.Delmyveh, 9 },
            { AdminCommands.Sendcreator, 9 },
            { AdminCommands.Revive, 9 },
            { AdminCommands.Delobj, 9 },
            { AdminCommands.setgunlic, 9 },
            { AdminCommands.setmedlic, 9 },

            { AdminCommands.Unwarn, 9 },
            { AdminCommands.Offunwarn, 9 },
            { AdminCommands.Setleader, 9 },
            { AdminCommands.Delleader, 9 },
            { AdminCommands.Deljob, 9 },
            { AdminCommands.Delfrac, 9 },
            { AdminCommands.Offdelfrac, 9 },
            { AdminCommands.offDelleader, 9 },
            { AdminCommands.Sban, 9 },
            { AdminCommands.Setar, 9 },
            { AdminCommands.Givegun, 9 },
            { AdminCommands.Delgun, 9 },
            { AdminCommands.Giveammo, 9 },
            { AdminCommands.Setname, 9 },
            { AdminCommands.Setnameoff, 9 },
            { AdminCommands.Afuel, 9 },
            { AdminCommands.Unban, 9 },
            { AdminCommands.Accept, 9 },
            { AdminCommands.Getlogin, 9 },
            { AdminCommands.Agl, 9 },
            { AdminCommands.Unbanip, 9 },
            { AdminCommands.SkipQuest, 9 },
            { AdminCommands.Stopmatwars, 9 },
            { AdminCommands.CheckSoft, 9 },
            { AdminCommands.CheckOver, 9},
            { AdminCommands.Gid, 9 },

            { AdminCommands.Hideme, 9 },
            { AdminCommands.Unhardban, 9 },
            { AdminCommands.Skick, 9 },
            { AdminCommands.Setbizmafia, 9 },
            { AdminCommands.Setcolour, 9 },
            { AdminCommands.Setskin, 9 },
            { AdminCommands.Elections, 9 },
            { AdminCommands.Sc, 9 },
            { AdminCommands.Sac, 9 },
            { AdminCommands.Pa, 9 },
            { AdminCommands.Sa, 9 },
            { AdminCommands.Szstate, 9 },
            { AdminCommands.Ishard, 9 },
            { AdminCommands.Promosync, 9 },
            { AdminCommands.Bonussync, 9 },
            { AdminCommands.Alog, 9 },
            { AdminCommands.Medialist, 9 },
            { AdminCommands.PlayersOnline, 9 },
            { AdminCommands.Startmatwars, 9 },
            { AdminCommands.Skin, 9 },
            { AdminCommands.Setvehcord, 9 },
            { AdminCommands.DelObjects, 9 },
            { AdminCommands.Tsc, 9 },
            { AdminCommands.Goadditem, 9 },
            { AdminCommands.Nalog, 9 },
            { AdminCommands.Acancel, 9 },

            { AdminCommands.Restart, 9 },
            { AdminCommands.Save, 9 },
            { AdminCommands.Banlogin, 9 },
            { AdminCommands.Setadmin, 9 },
            { AdminCommands.Deladmin, 9 },
            { AdminCommands.Offdeladmin, 9 },
            { AdminCommands.Arank, 9 },
            { AdminCommands.Offarank, 9 },
            { AdminCommands.Givevip, 9 },
            { AdminCommands.Giveexp, 9 },
            { AdminCommands.Givelvl, 9 },
            { AdminCommands.GetRb, 9 },
            { AdminCommands.GetVip, 9 },
            { AdminCommands.Payday, 9 },
            { AdminCommands.Offgivevip, 9 },
            { AdminCommands.Stt, 9 },
            { AdminCommands.Svm, 9 },
            { AdminCommands.Svn, 9 },
            { AdminCommands.Svh, 9 },
            { AdminCommands.Setfractun, 9 },
            { AdminCommands.Setfracveh, 9 },
            { AdminCommands.Vehs, 9 },
            { AdminCommands.Fclear, 9 },
            { AdminCommands.Aclear, 9 },
            { AdminCommands.Enablefunc, 9 },
            { AdminCommands.setfamily, 9 },
            { AdminCommands.Crimeban, 9 },
            { AdminCommands.Offcrimeban, 9 },
            { AdminCommands.Uncrimeban, 9 },
            { AdminCommands.Offuncrimeban, 9 },

            

            { AdminCommands.Givecarnumber, 9 },
            { AdminCommands.Additem, 9 },
            { AdminCommands.Carcoupon, 9 },
            { AdminCommands.Givereds, 9 },
            { AdminCommands.Giveredsall, 9 },
            { AdminCommands.Offgivemoney, 9 },
            { AdminCommands.Givemoney, 9 },
            { AdminCommands.Giveclothes, 9 },
            { AdminCommands.Takeoffbiz, 9 },
            { AdminCommands.Fsetcmd, 9 },
            { AdminCommands.Vlist, 9 },
            { AdminCommands.Setprod, 9 },
            { AdminCommands.Changestock, 9 },
            { AdminCommands.Vehchange, 9 },
            { AdminCommands.offgivereds, 9 },
            { AdminCommands.creategarage, 9 },
            { AdminCommands.setbliporg, 9 },
            { AdminCommands.delbliporg, 9 },
            { AdminCommands.setmicrophone, 9 },
            { AdminCommands.Spvehs, 9 },

            { AdminCommands.Att, 9 },
            { AdminCommands.Givecase, 9 },
            { AdminCommands.Hidenick, 9 },
            { AdminCommands.Newsimcard, 9 },
            { AdminCommands.Createbusiness, 9 },
            { AdminCommands.Createunloadpoint, 9 },
            { AdminCommands.Changebiztax, 9 },
            { AdminCommands.Deletebusiness, 9 },
            { AdminCommands.Setproductbyindex, 9 },
            { AdminCommands.Deleteproducts, 9 },
            { AdminCommands.Changebizprice, 9 },
            { AdminCommands.Changehouseprice, 9 },
            { AdminCommands.Housetypeprice, 9 },
            { AdminCommands.Delhouseowner, 9 },
            { AdminCommands.Dmgmodif, 9 },
            { AdminCommands.Vehcustom, 9 },
            { AdminCommands.Vehcustompcolor, 9 },
            { AdminCommands.Vehcustomscolor, 9 },
            { AdminCommands.Sl, 9 },
            { AdminCommands.Sw, 9 },
            { AdminCommands.St, 9 },
            { AdminCommands.loadipl, 9 },
            { AdminCommands.unloadipl, 9 },
            { AdminCommands.loadprop, 9 },
            { AdminCommands.unloadprop, 9 },
            { AdminCommands.starteffect, 9 },
            { AdminCommands.stopeffect, 9 },
            { AdminCommands.createsafe, 9 },
            { AdminCommands.removesafe, 9 },
            { AdminCommands.setvehdirt, 9 },
            { AdminCommands.givehc, 9 },
            { AdminCommands.givehcrad, 9 },
            { AdminCommands.tr_ev_start, 9 },
            { AdminCommands.removegarage, 9 },
            { AdminCommands.createhouse, 9 },
            { AdminCommands.setparkplace, 9 },
            { AdminCommands.setgarage, 9 },
            { AdminCommands.removehouse, 9 },
            { AdminCommands.SaveServer, 9 },
            { AdminCommands.AllSetProd, 6 },
            { AdminCommands.housechange, 9 },
            { AdminCommands.hardbanTarget, 9 },
            { AdminCommands.UpdateCDN, 9 },
            { AdminCommands.Refresh, 9 },
            { AdminCommands.Drone, 9 },
            { AdminCommands.RefresEverydayAward, 9 },
            { AdminCommands.Refreshsystemstate, 9 },
            { AdminCommands.Bansync, 9 },
            { AdminCommands.ReloadResources, 9 },
            { AdminCommands.startairdrop, 9 },
            { AdminCommands.Updateadminaccess, 9 },
            { AdminCommands.playanimsoundtest, 9 }
        });
        public static Dictionary<string, sbyte> AdminAccess = new Dictionary<string, sbyte>();

        private static string DefaultVipAccess = JsonConvert.SerializeObject(new Dictionary<string, sbyte>()
        {
    //        { VipCommands.Cam, 5 },
            { VipCommands.Camtime, 5 },
        });

        private static Dictionary<string, sbyte> VipAccess = new Dictionary<string, sbyte>();

        /*private static string[] LoginAccess = new string[]
        {
            AdminCommands.Banlogin,
            AdminCommands.Getlogin,
            AdminCommands.Unbanlogin,
            AdminCommands.Connecttype,
            AdminCommands.Fixmerger,
            AdminCommands.MoneyMultiplier,
            AdminCommands.Expmultiplier,
            AdminCommands.Ecosync,
            AdminCommands.Bansync,
            AdminCommands.Updateadminaccess,
            AdminCommands.Defaultadminaccess,
            AdminCommands.Redname,
            AdminCommands.Drone,
            AdminCommands.RefresEverydayAward,
            AdminCommands.Refreshsystemstate,
            AdminCommands.UpdateCDN,
            AdminCommands.ReloadResources,
            AdminCommands.SaveServer,
            AdminCommands.hardbanTarget,
            AdminCommands.PlayersOnline,
            AdminCommands.Refresh,
            AdminCommands.Givelvl,
            AdminCommands.Givereds,
            AdminCommands.Givemoney,
            AdminCommands.Invis,
            AdminCommands.Additem,
            AdminCommands.Givegun,
            AdminCommands.Giveclothes,
            AdminCommands.Restart,
            AdminCommands.Stt
        };*/
        
        //public static string[] LoginsDirector = new string[3] { "next", "next", "next" };
        [ServerEvent(Event.ResourceStart)]
        public void Event_ResourceStart()
        {
            LoadCommands();
        }
        public async void LoadCommands()
        {
            await using var db = new ServerBD("MainDB");//При старте игры

            var account = db.Adminaccess
                .ToList();

            AdminAccess = JsonConvert.DeserializeObject<Dictionary<string, sbyte>>(DefaultAdminAccess);
            VipAccess = JsonConvert.DeserializeObject<Dictionary<string, sbyte>>(DefaultVipAccess);

            if (account.Count == 0)
            {
                foreach (KeyValuePair<string, sbyte> access in AdminAccess)
                {
                    db.Insert(new Adminaccesses
                    {
                        Command = access.Key,
                        Isadmin = true,
                        Minrank = access.Value,
                    });
                }
                foreach (KeyValuePair<string, sbyte> access in VipAccess)
                {
                    db.Insert(new Adminaccesses
                    {
                        Command = access.Key,
                        Isadmin = false,
                        Minrank = access.Value,
                    });
                }
            }
            else
            {
                foreach (Adminaccesses command in account)
                {
                    if (Convert.ToBoolean(command.Isadmin) && AdminAccess.ContainsKey(command.Command))
                    {
                        AdminAccess[command.Command] = Convert.ToSByte(command.Minrank);
                    }
                    else if (!Convert.ToBoolean(command.Isadmin) && VipAccess.ContainsKey(command.Command))
                    {
                        VipAccess[command.Command] = Convert.ToSByte(command.Minrank);
                    }
                }
            }

            CMD_ReloadResources(null);
        }
        [Command(AdminCommands.Updateadminaccess)]
        public void CMD_updateadminaccess(ExtPlayer player)
        {
            if (!player.IsCharacterData()) return;
            else if (!CanUseCmd(player, AdminCommands.Updateadminaccess)) return;
            LoadCommands();
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно обновили доступы к командам!", 10000);
        }
        [Command(AdminCommands.Defaultadminaccess)]
        public void CMD_defaultadminaccess(ExtPlayer player)
        {
            if (!player.IsCharacterData()) return;
            else if (!CanUseCmd(player, AdminCommands.Defaultadminaccess)) return;
            AdminAccess = JsonConvert.DeserializeObject<Dictionary<string, sbyte>>(DefaultAdminAccess);
            VipAccess = JsonConvert.DeserializeObject<Dictionary<string, sbyte>>(DefaultVipAccess);
            Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно сделали стандартные доступы к командам!", 10000);
        }
        [Command(AdminCommands.ReloadResources)]
        public void CMD_ReloadResources(ExtPlayer player)
        {
            //if (!player.IsCharacterData()) return;
            //if (!CanUseCmd(player, AdminCommands.ReloadResources)) return; 
            //NAPI.Player.ReloadResources();
            
            
            
            //Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно обновили ресурсы 1!", 10000);

            
            //Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"Вы успешно обновили ресурсы! 2", 10000);
        }

        public static bool CanUseCmd(ExtPlayer player, string cmd, string args = "")
        {
            Accounts.Models.AccountData accountData = player.GetAccountData();
            if (accountData == null) return false;

            CharacterData characterData = player.GetCharacterData();
            if (characterData == null) return false;

            if (AdminAccess.ContainsKey(cmd) && characterData.AdminLVL >= AdminAccess[cmd]) return true;
            //if (VipAccess.ContainsKey(cmd) && accountData.VipLvl >= VipAccess[cmd]) return true;
            //if (LoginAccess.Contains(cmd) && (LoginsDirector.Contains(accountData.Login) || Main.ServerNumber == 1)) return true;//

            Notify.Send(player, NotifyType.Error, NotifyPosition.BottomCenter, $"У мужлан нет прав", 3000);
            return false;
        }
        /*[Command("tvv")]
        public void tests(ExtPlayer player, int id)
        {
            if (!player.IsCharacterData()) return;
            Trigger.ClientEvent(player, "startTestV", id);
        }*/
        /*[Command("cams")]
        public void cam(ExtPlayer player)
        {
            if (Main.ServerNumber != 0)
                return;
            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
            Trigger.ClientEvent(player, "screen", "char", characterData.Gender);
        }*/
        /*[Command("tests")]
        public void testss(ExtPlayer player)
        {
            if (Main.ServerNumber != 0)
                return;
            
            
            Trigger.ClientEvent(player, "StartDangerButtonSound_client", "sounds/panic.mp3");
        }*/
        /*[Command("camtype")]
        public void camtype(ExtPlayer player, string name)
        {
            if (Main.ServerNumber != 0)
                return;
            Task.Run(() =>
            {
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return;
                bool gender = characterData.Gender;
                
                var dictionary = (ClothesComponent)Enum.Parse(typeof(ClothesComponent), name);
                
                
                ConcurrentDictionary<int, ClothesData> shoesData = null; 
                
                if (dictionary == ClothesComponent.Bugs)
                {
                    shoesData = ClothesComponents.ClothesBugsData;
                }
                else
                {
                    if (dictionary == ClothesComponent.Undershort)shoesData = ClothesComponents.ClothesComponentData[gender][ClothesComponent.Tops];
                    else shoesData = ClothesComponents.ClothesComponentData[gender][dictionary];
                }
                
                var prop = new Dictionary<ClothesComponent, int>()
                {
                    {ClothesComponent.Hat, 0 },
                    {ClothesComponent.Watches, 6 },
                    {ClothesComponent.Glasses, 1 },
                    {ClothesComponent.Ears, 2 },
                    {ClothesComponent.Bracelets, 7 },
                };

                var variation = new Dictionary<ClothesComponent, int>()
                {
                    {ClothesComponent.Masks, 1 },
                    {ClothesComponent.Tops, 11 },
                    {ClothesComponent.Undershort, 11 },
                    {ClothesComponent.Legs, 4 },
                    {ClothesComponent.Shoes, 6 },
                    {ClothesComponent.Accessories, 7 },
                    {ClothesComponent.Bugs, 5 },
                    {ClothesComponent.Torsos, 3 },
                };
                if (variation.ContainsKey(dictionary))
                {
                    Trigger.ClientEvent(player, "startVariationCam", variation[dictionary]);
                    Trigger.ClientEvent(player, "startVariation", -1, variation[dictionary], shoesData[1].Variation, 0);
                }
                if (prop.ContainsKey(dictionary))
                {
                    Trigger.ClientEvent(player, "startPropCam", prop[dictionary]);
                    Trigger.ClientEvent(player, "startProp", -1, prop[dictionary], shoesData[1].Variation, 0);
                }
                
                Thread.Sleep(10000);
                
                foreach (var clData in shoesData)
                {
                    if (dictionary == ClothesComponent.Tops && clData.Value.Type == -1) continue;
                    if (dictionary == ClothesComponent.Undershort && clData.Value.Type != -1) continue;
                    if (clData.Value.Gender != -1 && clData.Value.Gender != Convert.ToInt32(gender)) continue;
                    if (clData.Value.Textures.Count == 0) continue;
                    Thread.Sleep(250);
                    foreach (var text in clData.Value.Textures)
                    {
                        if (variation.ContainsKey(dictionary))
                        {
                            Trigger.ClientEvent(player, "startVariation", clData.Key, variation[dictionary], clData.Value.Variation, text);
                            Thread.Sleep(250); 
                        }
                        if (prop.ContainsKey(dictionary))
                        {
                            Trigger.ClientEvent(player, "startProp", clData.Key, prop[dictionary], clData.Value.Variation, text);
                            Thread.Sleep(250);
                        }
                    }
                }
            });
        }*/
        /*[Command("camtypev")]
        public void camtypev(ExtPlayer player, int Variation, int Texture)
        {
            
            if (Main.ServerNumber != 0)
                return;
            Task.Run(() =>
            {
                Trigger.ClientEvent(player, "startVariationCam", 3);
                Trigger.ClientEvent(player, "startVariation", Variation, 3, Variation, Texture);
            });
        }*/
        /*[Command("camtypes")]
        public void camtypes(ExtPlayer player, int slot, int Variation, int Texture)
        {
            
            if (Main.ServerNumber != 0)
                return;
            Task.Run(() =>
            {
                Trigger.ClientEvent(player, "startVariationCam", slot);
                Trigger.ClientEvent(player, "startVariation", Variation, slot, Variation, Texture);
            });
        }
        [Command("camtypeid")]
        public void camtypeid(ExtPlayer player, string name, int startid, int count)
        {
            if (Main.ServerNumber != 0)
                return;
            Task.Run(() =>
            {
                var characterData = player.GetCharacterData();
                if (characterData == null)
                    return;
                bool gender = characterData.Gender;
                
                var dictionary = (ClothesComponent)Enum.Parse(typeof(ClothesComponent), name);
                
                ConcurrentDictionary<int, ClothesData> shoesData = null; 
                
                if (dictionary == ClothesComponent.Bugs)
                {
                    shoesData = ClothesComponents.ClothesBugsData;
                }
                else
                {
                    if (dictionary == ClothesComponent.Undershort)
                        dictionary = ClothesComponent.Tops;
                    
                    if (!ClothesComponents.ClothesComponentData[gender].ContainsKey(dictionary))
                        return;
                    
                    shoesData = ClothesComponents.ClothesComponentData[gender][dictionary];
                }
                
                var prop = new Dictionary<ClothesComponent, int>()
                {
                    {ClothesComponent.Hat, 0 },
                    {ClothesComponent.Watches, 6 },
                    {ClothesComponent.Glasses, 1 },
                    {ClothesComponent.Ears, 2 },
                    {ClothesComponent.Bracelets, 7 },
                };

                var variation = new Dictionary<ClothesComponent, int>()
                {
                    {ClothesComponent.Masks, 1 },
                    {ClothesComponent.Tops, 11 },
                    {ClothesComponent.Undershort, 11 },
                    {ClothesComponent.Legs, 4 },
                    {ClothesComponent.Shoes, 6 },
                    {ClothesComponent.Accessories, 7 },
                    {ClothesComponent.Bugs, 5 },
                    {ClothesComponent.Torsos, 3 },
                };
                if (variation.ContainsKey(dictionary))
                {
                    Trigger.ClientEvent(player, "startVariationCam", variation[dictionary]);
                    Trigger.ClientEvent(player, "startVariation", -1, variation[dictionary], shoesData[startid].Variation, 0);
                }
                if (prop.ContainsKey(dictionary))
                {
                    Trigger.ClientEvent(player, "startPropCam", prop[dictionary]);
                    Trigger.ClientEvent(player, "startProp", -1, prop[dictionary], shoesData[startid].Variation, 0);
                }
                
                Thread.Sleep(10000);


                for (int i = startid; i < startid + count; i++)
                {
                    if (shoesData.ContainsKey(i))
                    {
                        var clData = shoesData[i];        
                        if (dictionary == ClothesComponent.Tops && clData.Type == -1) continue;
                        if (dictionary == ClothesComponent.Undershort && clData.Type != -1) continue;
                        if (clData.Gender != -1 && clData.Gender != Convert.ToInt32(gender)) continue;
                        if (clData.Textures.Count == 0) continue;
                        foreach (var text in clData.Textures)
                        {
                            if (variation.ContainsKey(dictionary))
                            {
                                Trigger.ClientEvent(player, "startVariation", i, variation[dictionary], clData.Variation, text);
                                Thread.Sleep(250);
                            }
                            if (prop.ContainsKey(dictionary))
                            {
                                Trigger.ClientEvent(player, "startProp", i, prop[dictionary], clData.Variation, text);
                                Thread.Sleep(250);
                            }
                        }
                        Thread.Sleep(250);
                    }
                }
            });
        }
        [Command("camv")]
        public void camv(ExtPlayer player)
        {
            if (Main.ServerNumber != 0)
                return;
            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
            Trigger.ClientEvent(player, "screen", "veh");
        }
        [Command("camveh")]
        public void camveh(ExtPlayer player)
        {
            if (Main.ServerNumber != 0)
                return;
            Task.Run(() =>
            {
                var vehs = new List<string>()
                {
                    "fordraptor",
                    "206gti",
                    "snowbike",
                    "brz13",
                    "audirs7",

                };
                foreach (var car in vehs)
                {
                    Trigger.ClientEvent(player, "startVeh", car);
                    Thread.Sleep(750);
                }
            });
        }
        [Command("pcam")]
        public void pcam(ExtPlayer player)
        {
            if (Main.ServerNumber != 0)
                return;
            Trigger.ClientEvent(player, "__client_smartphone_camera", false, true);
        }
        [Command("testsp")]
        public void testsp(ExtPlayer player, int prop, int max)
        {
            if (Main.ServerNumber != 0)
                return;
            if (!player.IsCharacterData()) return;
            Trigger.ClientEvent(player, "startProp", prop, max);
        }
        [Command("camo")]
        public void camo(ExtPlayer player)
        {
            if (Main.ServerNumber != 0)
                return;
            var characterData = player.GetCharacterData();
            if (characterData == null)
                return;
            Trigger.ClientEvent(player, "screen", "obj");
        }
        [Command("camobj")]
        public void camobj(ExtPlayer player)
        {
            if (Main.ServerNumber != 0)
                return;
            Task.Run(() =>
            {
                var objList = new List<uint>()
                {
                    289,
                    290, 
                    291,
                    292,
                    293,
                    294,
                    295,
                    296,
                    297,
                    298,
                    299,
                    300,
                    301,
                    302,
                    303,
                    304,
                    305,
                    306,
                    307,
                    308,
                    309,
                    310,
                    311,
                    312,
                    313,
                    314,
                    315,
                    316,
                    317,
                    318,
                    319,
                    320,
                    321,
                    322,
                    323,
                    324,
                    325,
                    326,
                    327,
                    328,
                    329,
                    330,
                    331,
                    332,
                    333,
                    334
                };
                int index = 0;
                foreach (var car in objList)
                {
                    Trigger.ClientEvent(player, "startObj",index, car);
                    index++;
                    Thread.Sleep(250);
                }
                /*foreach (var car in Houses.FurnitureManager.NameModels)
                {
                    Trigger.ClientEvent(player, "startObj",car.Value.Prop, NAPI.Util.GetHashKey(car.Value.Prop));
                    Thread.Sleep(250);
                }
            });
        }
        [Command("objecteditor")]
        public void objecteditor(ExtPlayer player, string model)
        {
            
            if (Main.ServerNumber != 0)
                return;
            Trigger.ClientEvent(player, "objecteditor", model);
        }*/
    }
}
