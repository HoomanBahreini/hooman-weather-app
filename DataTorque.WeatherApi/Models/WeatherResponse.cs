namespace Datatorque.WeatherApi.Models;

public class WeatherResponse
{
    public double TemperatureCelsius { get; set; }
    public double WindSpeedKph { get; set; }
    public string Condition { get; set; } = string.Empty;
    public string Recommendation { get; set; } = string.Empty;
}