using System.Text.Json.Serialization;

namespace DataTorque.WeatherApi.Models.OpenWeatherMap
{
    public class Weather 
    {
        [JsonPropertyName("main")]
        public string Main { get; set; } = string.Empty; 
    }
}