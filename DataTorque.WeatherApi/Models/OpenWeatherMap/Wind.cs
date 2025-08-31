using System.Text.Json.Serialization;

namespace DataTorque.WeatherApi.Models.OpenWeatherMap
{
    public class Wind 
    {
        [JsonPropertyName("speed")]
        public double Speed { get; set; } 
    }
}