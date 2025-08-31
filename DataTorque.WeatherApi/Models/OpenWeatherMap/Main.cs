using System.Text.Json.Serialization;

namespace Datatorque.WeatherApi.Models.OpenWeatherMap;

public class Main
{
    [JsonPropertyName("temp")]
    public double Temp { get; set; }
}