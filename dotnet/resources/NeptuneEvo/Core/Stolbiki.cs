using GTANetworkAPI;
using NeptuneEvo.Handles;
using NeptuneEvo.Character;
using NeptuneEvo.Chars;
using NeptuneEvo.Chars.Models;
using NeptuneEvo.Core;
using NeptuneEvo.Fractions;
using NeptuneEvo.Functions;
using NeptuneEvo.MoneySystem;
using NeptuneEvo.Players;
using NeptuneEvo.Quests;
using NeptuneEvo.Quests.Models;
using Newtonsoft.Json;
using Calamity.SDK;
using System;
using System.Collections.Generic;
using Localization;


namespace NeptuneEvo.Core
{
    class StolbikiData
    {
        public Vector3 StolbikiPos;
        public GTANetworkAPI.Object StolbikiObject;

        public StolbikiData(Vector3 stolbikiPos)
        {
            this.StolbikiPos = stolbikiPos;
        }
    }
    class Stolbiki : Script
    {
        private static readonly nLog Log = new nLog("Core.Stolbiki");

        private static Dictionary<int, StolbikiData> StolbikiDataDict = new Dictionary<int, StolbikiData>();

        private static List<(string, Vector3)> StolbikiPos = new List<(string, Vector3)>()
        {
            ("prop_bollard_01c", new Vector3(-198.95695, -823.4961, 30.91146 - 0.70)),
("prop_bollard_01c", new Vector3(-198.40189, -821.7847, 30.97132 - 0.70)),
("prop_bollard_01c", new Vector3(-197.8631, -820.56506, 30.97053 - 0.70)),
("prop_bollard_01c", new Vector3(-197.3145, -819.3942, 30.953642 - 0.70)),
("prop_bollard_01c", new Vector3(-196.61081, -817.67725, 30.9107 - 0.70)),
("prop_bollard_01c", new Vector3(-195.0913, -818.2694, 30.915358 - 0.70)),
("prop_bollard_01c", new Vector3(-193.85344, -818.7487, 30.919939 - 0.70)),
("prop_bollard_01c", new Vector3(-191.94278, -819.5013, 30.933832 - 0.70)),
("prop_bollard_01c", new Vector3(-191.24324, -817.68726, 30.918718 - 0.70)),
("prop_bollard_01c", new Vector3(-190.23169, -815.62036, 31.0483 - 0.70)),
("prop_bollard_01c", new Vector3(-189.28363, -813.1138, 31.106905 - 0.70)),
("prop_bollard_01c", new Vector3(-187.98486, -809.6418, 31.255556 - 0.70)),
("prop_bollard_01c", new Vector3(-186.53221, -806.0687, 31.33042 - 0.70)),
("prop_bollard_01c", new Vector3(-184.74152, -801.7194, 30.854877 - 0.70)),
("prop_bollard_01c", new Vector3(-183.43355, -798.21313, 31.442007 - 0.70)),
("prop_bollard_01c", new Vector3(-181.84908, -794.7277, 31.547758 - 0.70)),
("prop_bollard_01c", new Vector3(-180.74973, -790.8211, 30.854841 - 0.70)),
("prop_bollard_01c", new Vector3(-179.06537, -786.431, 31.484884 - 0.70)),
("prop_bollard_01c", new Vector3(-177.8179, -783.0592, 31.490795 - 0.70)),
("prop_bollard_01c", new Vector3(-176.01624, -779.1769, 30.85464 - 0.70)),
("prop_bollard_01c", new Vector3(-174.65018, -775.0768, 30.403637 - 0.70)),
("prop_bollard_01c", new Vector3(-173.63632, -772.1891, 30.454 - 0.70)),
("prop_bollard_01c", new Vector3(-237.33215, -809.12823, 30.872066 - 0.70)),
("prop_bollard_01c", new Vector3(-236.64299, -807.33026, 30.940702 - 0.70)),
("prop_bollard_01c", new Vector3(-235.88518, -805.40564, 30.911844 - 0.70)),
("prop_bollard_01c", new Vector3(-234.97348, -802.2053, 30.622124 - 0.70)),
("prop_bollard_01c", new Vector3(-234.41847, -800.57355, 30.454494 - 0.70)),
("prop_bollard_01c", new Vector3(-233.6744, -798.8341, 30.454035 - 0.70)),
("prop_bollard_01c", new Vector3(-233.11833, -797.13617, 30.453993 - 0.70)),
("prop_bollard_01c", new Vector3(-171.54184, -766.2579, 30.454016 - 0.70)),
("prop_bollard_01c", new Vector3(-170.61914, -763.7626, 30.454016 - 0.70)),
("prop_bollard_01c", new Vector3(-169.93745, -761.964, 30.454016 - 0.70)),
            /*("prop_bollard_01c", new Vector3(-745.7686, 5365.8086, 58.530267)),
            ("prop_bollard_01c", new Vector3(-741.93896, 5346.169, 62.21719)), // 5
            ("prop_bollard_01c", new Vector3(-715.21985, 5336.8125, 68.98486)),
            ("prop_bollard_01c", new Vector3(-710.70544, 5348.108, 66.373535)),
            ("prop_bollard_01c", new Vector3(-719.62537, 5364.328, 60.659718)),
            ("prop_bollard_01c", new Vector3(-674.38513, 5344.7563, 64.90457)),
            ("prop_bollard_01c", new Vector3(-730.6759, 5308.5503, 71.931584)), // 10
            ("prop_bollard_01c", new Vector3(-768.9096, 5335.1772, 72.9305)),
            ("prop_bollard_01c", new Vector3(-722.92194, 5430.9097, 42.95168)),
            ("prop_bollard_01c", new Vector3(-690.00464, 5427.835, 45.990658)),
            ("prop_bollard_01c", new Vector3(-692.1988, 5365.391, 63.91889)),
            ("prop_bollard_01c", new Vector3(-785.2335, 5440.486, 34.90428)), // 15
            ("prop_bollard_01c", new Vector3(-689.9537, 5460.7627, 45.985755)),
            ("prop_bollard_01c", new Vector3(-635.2205, 5391.6675, 51.974277)),
            ("prop_bollard_01c", new Vector3(-649.722, 5296.2793, 67.606575)),
            ("prop_bollard_01c", new Vector3(-800.69574, 5296.5015, 83.9044)),
            ("prop_bollard_01c", new Vector3(-848.02264, 5367.2676, 42.695429)) // 20*/
        };
        [ServerEvent(Event.ResourceStart)]
        public void StolbikiCreate()
        {
            try
            {
                for (int i = 0; i < StolbikiPos.Count; i++)
                {
                    StolbikiData stolbikiData = new StolbikiData(new Vector3(StolbikiPos[i].Item2.X, StolbikiPos[i].Item2.Y, StolbikiPos[i].Item2.Z - 0.45));
                    stolbikiData.StolbikiObject = NAPI.Object.CreateObject(NAPI.Util.GetHashKey(StolbikiPos[i].Item1), stolbikiData.StolbikiPos, new Vector3(0, 0, 0), 255, 0);

                    StolbikiDataDict.Add(i, stolbikiData);
                }
            }
            catch (Exception e)
            {
                Log.Write($"StolbikiCreate Exception: {e.ToString()}");
            }
        }
    }
}