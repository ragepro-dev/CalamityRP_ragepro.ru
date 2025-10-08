using System;
using System.Collections.Generic;
using GTANetworkAPI;
using Calamity.SDK;
using System.Data;
using Newtonsoft.Json;
using NeptuneEvo.Handles;
using Localization;
using NeptuneEvo.Players.Phone.Messages.Models;
using NeptuneEvo.VehicleData.LocalData.Models;
using NeptuneEvo.Character;
using NeptuneEvo.Functions;
using GTANetworkMethods;
using Database;

namespace NeptuneEvo.Core
{
    class ScriptEatStats : Script
    {
        private static nLog Log = new nLog("EatStats by w1zarys");

        public class EatStats
        {
            public static Random rnd = new Random();
            public int Eat { get; set; }
            public int Water { get; set; }
        }
    }
}