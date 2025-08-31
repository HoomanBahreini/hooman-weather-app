using Microsoft.Extensions.Configuration;

namespace Datatorque.WeatherApi.Tests.Helpers;

public static class TestHelper
{
    public static HttpClient CreateHttpClient(HttpResponseMessage response)
    {
        return new(new StubHttpMessageHandler(response), disposeHandler: true);
    }

    public static IConfiguration CreateConfig(string apiKey = "TEST_KEY", string baseUrl = "https://api.openweathermap.org/data/2.5/weather")
    { 
        return new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["OpenWeatherMap:ApiKey"] = apiKey,
                ["OpenWeatherMap:BaseUrl"] = baseUrl
            })
            .Build();
    }
}