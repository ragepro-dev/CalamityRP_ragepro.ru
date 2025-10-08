using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Accounts;
using Calamity.SDK;
using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Data;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NeptuneEvo.Character.Load
{
    class Events : Script
    {
        private static readonly nLog Log = new nLog("Core.Character.Load");

        [RemoteEvent("selectchar")]
        public void ClientEvent_selectCharacter(ExtPlayer player, int uuid, int spawnid)
        {
            try
            {
                var accountData = player.GetAccountData();
                if (accountData == null) return;
                if (!accountData.Chars.Contains(uuid)) return;
                Log.Write($"{player.Name}[{uuid}] выбрал персонажа - id {spawnid}");
                using (StreamWriter PlayerSelect = new StreamWriter("Logs/Connect-Disconnect.txt", true, Encoding.UTF8))
                {
                    DateTime Time2 = DateTime.Now;
                    PlayerSelect.Write(Time2 + $" {player.Name}[{uuid}] выбрал персонажа - id {spawnid}\r\n");
                    PlayerSelect.Close();
                }

                accountData.LastSelectCharUUID = uuid;
                
                Trigger.SetTask(async () =>
                {
                    await Repository.Load(player, uuid, spawnid);
                    
                });
            }
            catch (Exception e)
            {
                Log.Write($"ClientEvent_selectCharacter Exception: {e.ToString()}");
            }
        }
    }
}
