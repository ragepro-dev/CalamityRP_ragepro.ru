using NeptuneEvo.Character;
using NeptuneEvo.Handles;
using NeptuneEvo.AleSystems.Fishing.Data;
using Calamity.SDK;
using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkMethods;
using NeptuneEvo.AleSystems.Fishing.Classes;

namespace NeptuneEvo.AleSystems.Diver.Classes
{
    public class DiverPlayerData
    {
        private static readonly nLog Log = new nLog(nameof(DiverPlayerData));
        public int LVL { get; set; } = 1;
        public int Progress { get; set; } = 0;
        public int Total { get; set; } = 0;

        public void AddProgress(ExtPlayer player)
        {
            try
            {
                var characterData = player.GetCharacterData();
                if (characterData is null) return;


                if (Config.EXP_LVL_DATA.TryGetValue(LVL, out int needExp))
                {
                    Progress += 5;
                    if (Progress >= needExp)
                    {
                        LVL++;
                        Progress = 0;
                        Notify.Send(player, NotifyType.Success, NotifyPosition.BottomCenter, $"����������� � ���������� ������ ������� - {LVL}!", 3000);
                    }
                    else
                    {
                        Notify.Send(player, NotifyType.Info, NotifyPosition.BottomCenter, $"�� ���������� ���������� ������ ������� �������� ������� {needExp - Progress} ������.", 5000);
                    }
                }

                Total += 5;
                Save(player);
            }
            catch (Exception ex) { Log.Write("AddProgress: " + ex.ToString()); }
        }

        public void Save(ExtPlayer player)
        {
            try
            {
                MySQL.Query($"UPDATE `diver_job` SET `lvl`={LVL}, `progress`={Progress}, `total`={Total} WHERE `uuid`={player.CharacterData.UUID}");
            }
            catch (Exception ex) { Log.Write("Save: " + ex.ToString()); }
        }
    }
}