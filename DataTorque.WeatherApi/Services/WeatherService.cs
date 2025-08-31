using Datatorque.WeatherApi.Models;
using DataTorque.WeatherApi.Models.OpenWeatherMap;

namespace Datatorque.WeatherApi.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _config;

    public WeatherService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _config = config;
    }

    public async Task<WeatherResponse?> GetWeatherAsync(double lat, double lon)
    {
        var apiKey = _config["OpenWeatherMap:ApiKey"];
        var baseUrl = _config["OpenWeatherMap:BaseUrl"];
        if (string.IsNullOrWhiteSpace(apiKey)) return null;

        var url = $"{baseUrl}?lat={lat}&lon={lon}&appid={apiKey}&units=metric";

        try
        {
            var owm = await _httpClient.GetFromJsonAsync<OpenWeatherMapResponse>(url);
            if (owm is null)
            {
                return null;
            }

            var windKph = ToKilometersPerHour(owm.Wind?.Speed ?? 0);
            var condition = MapCondition(owm.Weather.FirstOrDefault()?.Main, windKph);
            return new WeatherResponse
            {
                TemperatureCelsius = owm.Main.Temp,
                WindSpeedKph = windKph,
                Condition = condition
            };
        }
        catch (TaskCanceledException)
        {
            return null;
        }
        catch (HttpRequestException)
        {
            return null; // non-2xx like 401/500 will land here
        }
    }

    private static double ToKilometersPerHour(double metersPerSecond)
    {
        return metersPerSecond * 3.6;
    }

    private static string MapCondition(string? condition, double windKph)
    {
        return condition switch
        {
            "Clear" => "Sunny",
            "Rain" => "Rainy",
            "Snow" => "Snowing",
            _ => windKph >= 30 ? "Windy" : "Sunny"
        };
    }
}