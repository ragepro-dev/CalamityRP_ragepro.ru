using EternalCore.Json.Interfaces;
using NeptuneEvo.EternalDev.VehiclePetrol.Enums;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace NeptuneEvo.EternalDev.VehiclePetrol.Configs
{
    public class VehiclesPetrolConfig : IConfigJson
    {
        public static string Path => "vehicle_petrol_types.json";

        /// <summary>
        /// Включена ли система разделения на топливо
        /// </summary>
        [JsonProperty("isEnabled")]
        public bool IsEnabled { get; set; } = true;

        /// <summary>
        /// Стандартное значение топлива для каждого авто
        /// </summary>
        [JsonProperty("defaultType")]
        public PetrolType DefaultType { get; set; } = PetrolType.Regular;

        /// <summary>
        /// Словарь с моделями авто и типом топлива
        /// </summary>
        [JsonProperty("data")]
        public Dictionary<string, PetrolType> Data { get; set; } = new Dictionary<string, PetrolType>();
    }
}
