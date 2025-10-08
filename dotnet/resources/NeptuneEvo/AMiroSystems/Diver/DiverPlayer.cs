using NeptuneEvo.Handles;
using NeptuneEvo.AleSystems.Diver.Classes;
using NeptuneEvo;
using Calamity.SDK;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace NeptuneEvo.AleSystems.Diver
{
    public static class DiverPlayer
    {
        private static readonly nLog Log = new nLog(nameof(DiverPlayer));
        private static Dictionary<int, DiverPlayerData> _players = new Dictionary<int, DiverPlayerData>();

        public static void Inititalize()
        {
            try
            {
                DataTable dataTable = MySQL.QueryRead("SELECT * FROM `diver_job`");
                if (dataTable is null || dataTable.Rows.Count == 0) return;

                foreach (DataRow row in dataTable.Rows)
                {
                    int uuid = Convert.ToInt32(row["uuid"]);
                    int lvl = Convert.ToInt32(row["lvl"]);
                    int progress = Convert.ToInt32(row["progress"]);
                    int total = Convert.ToInt32(row["total"]);

                    DiverPlayerData playerData = new DiverPlayerData()
                    {
                        LVL = lvl,
                        Progress = progress,
                        Total = total
                    };

                    _players.TryAdd(uuid, playerData);
                }
            }
            catch (Exception ex) { Log.Write("Inititalize: " + ex.ToString()); }
        }

        public static DiverPlayerData GetDivingPlayer(this ExtPlayer player)
        {
            var characterData = player.CharacterData;
            if (characterData is null) return null;

            return GetDivingPlayerByUUID(characterData.UUID);
        }

        public static DiverPlayerData GetDivingPlayerByUUID(int uuid)
        {
            if (!_players.TryGetValue(uuid, out DiverPlayerData data))
            {
                data = new DiverPlayerData();
                _players.TryAdd(uuid, data);
                MySQL.Query($"INSERT INTO `diver_job` (`uuid`,`lvl`,`progress`,`total`) VALUES({uuid}, {data.LVL}, {data.Progress}, {data.Total})");
                return data;
            }
            return data;
        }
    }
}
