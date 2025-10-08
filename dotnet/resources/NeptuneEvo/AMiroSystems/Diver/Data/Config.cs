using NeptuneEvo.AleSystems.Fishing.Classes;
using System;
using System.Collections.Generic;
using System.Text;
using GTANetworkAPI;
using NeptuneEvo.Chars.Models;
using Newtonsoft.Json;
using NeptuneEvo.AleSystems.Fishing.Store;
using NeptuneEvo.AleSystems.Fishing.Store.Classes;
using System.Linq;

namespace NeptuneEvo.AleSystems.Diver.Data
{
    public class Config
    {
        public static int DivingAward = 13500;

        public static readonly Dictionary<int, int> EXP_LVL_DATA = new Dictionary<int, int>()
        {
            { 1, 125 },
            { 2, 220 },
            { 3, 525 },
            { 4, 775 },
            { 5, 1250 },
        };
    }
}