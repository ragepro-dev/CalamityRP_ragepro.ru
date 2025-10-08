using System;
using GTANetworkAPI;
using Calamity.SDK;
using NeptuneEvo.Character;
using NeptuneEvo.Handles;
using NeptuneEvo.Fractions.Player;

namespace NeptuneEvo.AleSystems
{
    class CustomBodyArmors : Script
    {
        private static readonly nLog Log = new nLog(nameof(CustomBodyArmors));

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Log.Write("Система бронежилетов загружена " + "\u001B[33m" + "[by w1zarys]" + "\u001B[0m");
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }
        public static void Check(ExtPlayer player)
        {
            var characterData = player.GetCharacterData();
            if (characterData == null) return;

            var memberFractionData = player.GetFractionMemberData();
            if (memberFractionData == null) return;

            if (memberFractionData.Id == 0)
            {
                characterData.ArmorSkin = 94_70;
                
            }
            else if (memberFractionData.Id == 1)
            {
                characterData.ArmorSkin = 15;
                
            }
            else if (memberFractionData.Id == 2)
            {
                characterData.ArmorSkin = 15;
                
            }
            else if (memberFractionData.Id == 3)
            {
                characterData.ArmorSkin = 15;
                
            }
            else if (memberFractionData.Id == 4)
            {
                characterData.ArmorSkin = 15;
                
            }
            else if (memberFractionData.Id == 5)
            {
                characterData.ArmorSkin = 15;
                
            }
            else if (memberFractionData.Id == 6)
            {
                characterData.ArmorSkin = 6;
            }
            else if (memberFractionData.Id == 7)
            {
                characterData.ArmorSkin = 7;
            }
            else if (memberFractionData.Id == 8)
            {
                characterData.ArmorSkin = 8;
            }
            else if (memberFractionData.Id == 9)
            {
                characterData.ArmorSkin = 9;
            }
            else if (memberFractionData.Id == 10)
            {
                characterData.ArmorSkin = 10;
                
            }
            else if (memberFractionData.Id == 11)
            {
                characterData.ArmorSkin = 11;
                
            }
            else if (memberFractionData.Id == 12)
            {
                characterData.ArmorSkin = 12;
                
            }
            else if (memberFractionData.Id == 13)
            {
                characterData.ArmorSkin = 13;
                
            }
            else if (memberFractionData.Id == 14)
            {
                characterData.ArmorSkin = 14;
            }
            else if (memberFractionData.Id == 15)
            {
                characterData.ArmorSkin = 15;
            }
            else if (memberFractionData.Id == 16)
            {
                characterData.ArmorSkin = 16;
                
            }
            else if (memberFractionData.Id == 17)
            {
                characterData.ArmorSkin = 17;
            }
            else if (memberFractionData.Id == 18)
            {
                characterData.ArmorSkin = 18;
            }
            else if (memberFractionData.Id == 19)
            {
                characterData.ArmorSkin = 19;
            }
            else if (memberFractionData.Id == 20)
            {
                characterData.ArmorSkin = 20;
            }
        }
    }
}