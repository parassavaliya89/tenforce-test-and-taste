using Newtonsoft.Json;

namespace Test_Taste_Console_Application.Domain.DataTransferObjects
{
    /// <summary>
    /// Minimal DTO used when loading temperature data in bulk.
    /// A separate DTO keeps the temperature lookup independent from the
    /// nested moon-reference converter used by the existing model.
    /// </summary>
    public class BodyTemperatureDto
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("avgTemp")]
        public float? AverageTemperature { get; set; }
    }
}
