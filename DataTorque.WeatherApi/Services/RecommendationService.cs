using Datatorque.WeatherApi.Models;

namespace Datatorque.WeatherApi.Services;

public class RecommendationService
{
    public string GetRecommendation(WeatherResponse forecast)
    {
        if (forecast.TemperatureCelsius > 25)
        {
            return "It’s a great day for a swim";
        }

        if (forecast.TemperatureCelsius < 15 && (forecast.Condition == "Rainy" || forecast.Condition == "Snowing")) 
        {
            return "Don't forget to bring a coat";
        }

        if (forecast.Condition == "Rainy") 
        {
            return "Don’t forget the umbrella";
        }

        if (forecast.Condition == "Sunny") 
        {
            return "Don't forget to bring a hat";
        }
        
        return string.Empty;
    }
}