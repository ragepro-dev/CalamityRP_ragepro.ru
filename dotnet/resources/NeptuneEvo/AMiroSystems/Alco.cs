using System;
using GTANetworkAPI;
using Calamity.SDK;
using NeptuneEvo.Handles;
using System.Collections.Generic;
using NeptuneEvo.Chars.Models;

namespace NeptuneEvo.AleSystems
{
    public class AlcoholBoost
    {
        private static readonly nLog Log = new nLog(nameof(AlcoholBoost));

        [ServerEvent(Event.ResourceStart)]
        public void onResourceStart()
        {
            try
            {
                Log.Write("Система запива загружена " + "\u001B[33m" + "[by w1zarys]" + "\u001B[0m");
            }
            catch (Exception e)
            {
                Log.Write($"onResourceStart Exception: {e.ToString()}");
            }
        }

        /// <summary>
        /// Список со всеми значениями для каждого типа алкаголя
        /// 
        /// 0 - Нисколько
        /// 100 - Бессмертный
        /// </summary>
        public static readonly Dictionary<ItemId, int> DAMAGE_BOOSTERS = new Dictionary<ItemId, int>()
        {
            { ItemId.RusDrink1, 40 }, // Виски
            { ItemId.RusDrink2, 20 }, // Текила
            { ItemId.RusDrink3, 55 }  // Водка
        };

        public static void Set(ExtPlayer player, ItemId itemId)
        {
            if (!DAMAGE_BOOSTERS.TryGetValue(itemId, out var boosterValue)) return;
            player.SetSharedData("alcohol.boost", boosterValue);
        }

        public static void Reset(ExtPlayer player)
        {
            player.SetSharedData("alcohol.boost", 0);
        }
    }
}