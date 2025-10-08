using GTANetworkAPI;
using System;
using System.Collections.Generic;
using NeptuneEvo.EternalDev.Containers.Classes;
using NeptuneEvo.EternalDev.Containers.Enums;
using Newtonsoft.Json;

namespace NeptuneEvo.EternalDev.Containers.Data
{
    public class Config
    {
        /// <summary>
        /// Название команды для старта аукциона
        /// </summary>
        [JsonProperty("command_start")]
        public const string COMMAND_START = "startcont";

        /// <summary>
        /// Минимальный уровень администратора для использования команд связанных с системой контейнеров
        /// </summary>
        [JsonProperty("admin_lvl")]
        public static readonly int ADMIN_LVL = 7;

        /// <summary>
        /// Название блипа
        /// </summary>
        [JsonProperty("blip_name")]
        public static readonly string BLIP_NAME = "Аукцион контейнеров";

        /// <summary>
        /// Спрайт блипа на карте
        /// Все спрайты и цвета - https://wiki.rage.mp/index.php?title=Blips
        /// </summary>
        [JsonProperty("blip_sprite")]
        public static readonly short BLIP_SPRITE = 568;

        /// <summary>
        /// Цвет блипа на карте, когда аукцион не проводится
        /// Все спрайты и цвета - https://wiki.rage.mp/index.php?title=Blips
        /// </summary>
        [JsonProperty("blip_inactive_color")]
        public static readonly byte BLIP_INACTIVE_COLOR = 4;

        /// <summary>
        /// Цвет блипа на карте, когда аукцион проводится
        /// Все спрайты и цвета - https://wiki.rage.mp/index.php?title=Blips
        /// </summary>
        [JsonProperty("blip_active_color")]
        public static readonly byte BLIP_ACTIVE_COLOR = 2;

        /// <summary>
        /// Зона проведения аукциона
        /// </summary>
        [JsonProperty("location")]
        public static readonly Vector3 LOCATION = new Vector3(884.9928, -2938.086, 5.900781);

        /// <summary>
        /// Продолжительность аукциона в минутах
        /// </summary>
        [JsonProperty("container_auction_duration")]
        public static readonly int CONTAINER_AUCTION_DURATION = 10;

        /// <summary>
        /// Время в минутах, в течении которого, победитель может забрать приз
        /// </summary>
        [JsonProperty("time_to_claim_prize")]
        public static readonly int TIME_TO_CLAIM_PRIZE = 1;

        /// <summary>
        /// Время в секундах, когда при ставках время будет увеличиваться
        /// </summary>
        [JsonProperty("time_rule_to_add_by_bet")]
        public static readonly int TIME_RULE_TO_ADD_BY_BET = 60;

        /// <summary>
        /// Время в секундах, когда при ставке увлечивается конец на текущее значение
        /// </summary>
        [JsonProperty("time_add_auction_by_bet")]
        public static readonly int TIME_ADD_AUCTION_BY_BET = 30;

        /// <summary>
        /// Расписание проведения аукциона контейнеров
        /// </summary>
        [JsonProperty("auction_time")]
        public static readonly Dictionary<DayOfWeek, int[]> AUCTION_TIME = new Dictionary<DayOfWeek, int[]>()
        {
            { DayOfWeek.Monday, new int[] { 13, 14, 15, 16, 17 ,18, 19, 20, 21, 22 } },
            { DayOfWeek.Tuesday, new int[] { 13, 14, 15, 16, 17 ,18, 19, 20, 21, 22 } },
            { DayOfWeek.Wednesday, new int[] { 13, 14, 15, 16, 17 ,18, 19, 20, 21, 22 } },
            { DayOfWeek.Thursday, new int[] { 13, 14, 15, 16, 17 ,18, 19, 20, 21, 22 } },
            { DayOfWeek.Friday, new int[] { 13, 14, 15, 16, 17 ,18, 19, 20, 21, 22 } },
            { DayOfWeek.Saturday, new int[] { 13, 14, 15, 16, 17 ,18, 19, 20, 21, 22 } },
            { DayOfWeek.Sunday, new int[] { 13, 14, 15, 16, 17 ,18, 19, 20, 21, 22 } },
        };

        /// <summary>
        /// Настройка всех типов контейнеров
        /// </summary>
        [JsonProperty("container_settings")]
        public static readonly Dictionary<ContainerType, ContainerSettingsData> CONTAINER_SETTINGS = new Dictionary<ContainerType, ContainerSettingsData>()
        {
            { ContainerType.Low, new ContainerSettingsData(name: "Низкий класс", prizes: new List<PrizeData>()
                {
                    new PrizeData("senna", chance: 3, rarity: Rarity.Unique),
                    new PrizeData("bolide", chance: 5, rarity: Rarity.Unique),
                    new PrizeData("essenza", chance: 5, rarity: Rarity.Unique),
                    new PrizeData("xclass", chance: 5, rarity: Rarity.Unique),
                    new PrizeData("rrphantom2", chance: 10, rarity: Rarity.Gold),
                    new PrizeData("918s", chance: 10, rarity: Rarity.Gold),
                    new PrizeData("chiron19", chance: 10, rarity: Rarity.Gold),
                    new PrizeData("laferrari", chance: 10, rarity: Rarity.Gold),
                    new PrizeData("sf90", chance: 10, rarity: Rarity.Gold),
                    new PrizeData("720s", chance: 10, rarity: Rarity.Red, price: 90000000),
                    new PrizeData("corvette2", chance: 20, rarity: Rarity.Red, price: 100000000),
                    new PrizeData("urus", chance: 35, rarity: Rarity.Purple, price: 80000000),
                    new PrizeData("huracan", chance: 35, rarity: Rarity.Purple, price: 80000000),
                    new PrizeData("pts21", chance: 35, rarity: Rarity.Purple, price: 50000000),
                    new PrizeData("priora", chance: 50, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("vaz2107", chance: 50, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("samara", chance: 50, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("urban", chance: 50, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("vesta", chance: 50, rarity: Rarity.Blue, price: 20000000),                                                                                                                                                    
                    new PrizeData("matiz", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("lex570", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("charger20", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("skyline", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("m5e60", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("bmwe39", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("camry2", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("bmwe38", chance: 75, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("s600", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("ae86", chance: 75, rarity: Rarity.Gray, price: 1200000),                   
                }, isDonate: false, containerModel: "prop_container_02a", leftDoorModel: "prop_cntrdoor_ld_l", rightDoorModel: "prop_cntrdoor_ld_r")
            },

            { ContainerType.Premium, new ContainerSettingsData(name: "Премиум класс", prizes: new List<PrizeData>()
                {
                    new PrizeData("mistral", chance: 1, rarity: Rarity.Unique),
                    new PrizeData("terzo", chance: 1, rarity: Rarity.Unique),
                    new PrizeData("utopia", chance: 1, rarity: Rarity.Unique),
                    new PrizeData("speedtail", chance: 1, rarity: Rarity.Unique),
                    new PrizeData("huracan2", chance: 1, rarity: Rarity.Unique),                    
                    new PrizeData("senna", chance: 5, rarity: Rarity.Unique),
                    new PrizeData("bolide", chance: 9, rarity: Rarity.Unique),
                    new PrizeData("essenza", chance: 9, rarity: Rarity.Unique),
                    new PrizeData("xclass", chance: 9, rarity: Rarity.Unique),
                    new PrizeData("rrphantom2", chance: 15, rarity: Rarity.Gold),
                    new PrizeData("918s", chance: 15, rarity: Rarity.Gold),
                    new PrizeData("chiron19", chance: 15, rarity: Rarity.Gold),
                    new PrizeData("laferrari", chance: 15, rarity: Rarity.Gold),
                    new PrizeData("sf90", chance: 15, rarity: Rarity.Gold),
                    new PrizeData("720s", chance: 15, rarity: Rarity.Red, price: 90000000),
                    new PrizeData("corvette2", chance: 25, rarity: Rarity.Red, price: 100000000),
                    new PrizeData("urus", chance: 40, rarity: Rarity.Purple, price: 80000000),
                    new PrizeData("huracan", chance: 40, rarity: Rarity.Purple, price: 80000000),
                    new PrizeData("pts21", chance: 40, rarity: Rarity.Purple, price: 50000000),
                    new PrizeData("priora", chance: 60, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("vaz2107", chance: 60, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("samara", chance: 60, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("urban", chance: 60, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("vesta", chance: 60, rarity: Rarity.Blue, price: 20000000),
                    new PrizeData("matiz", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("lex570", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("charger20", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("skyline", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("m5e60", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("bmwe39", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("camry2", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("bmwe38", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("s600", chance: 85, rarity: Rarity.Gray, price: 1200000),
                    new PrizeData("ae86", chance: 85, rarity: Rarity.Gray, price: 1200000),
                }, isDonate: false, containerModel: "prop_container_02a", leftDoorModel: "prop_cntrdoor_ld_l", rightDoorModel: "prop_cntrdoor_ld_r")
            },
        };
    }
}
