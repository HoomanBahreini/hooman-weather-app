using System.Text.Json.Serialization;
using Datatorque.WeatherApi.Models.OpenWeatherMap;

namespace DataTorque.WeatherApi.Models.OpenWeatherMap
{
    public class OpenWeatherMapResponse
    {
        [JsonPropertyName("weather")]
        public List<Weather> Weather { get; set; } = new();

        [JsonPropertyName("main")]
        public Main Main { get; set; } = new();

        [JsonPropertyName("wind")]
        public Wind Wind { get; set; } = new();
    }
}
