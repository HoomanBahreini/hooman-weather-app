using System.Net;
using System.Text;
using Datatorque.WeatherApi.Services;
using Datatorque.WeatherApi.Tests.Helpers;
using FluentAssertions;
using Microsoft.Extensions.Configuration;

namespace Datatorque.WeatherApi.Tests;

public class WeatherServiceTests
{
    [Fact]
    public async Task GetWeatherAsync_Maps_Clear_And_Converts_Wind_To_Kph()
    {
        // Open Weather returns wind.speed in m/s; 5.5 m/s = 19.8 km/h
        var json = /* minimal viable OWM payload */
        """
        {
          "weather": [ { "main": "Clear" } ],
          "main": { "temp": 14.5 },
          "wind": { "speed": 5.5 }
        }
        """;

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var client = TestHelper.CreateHttpClient(response);
        var config = TestHelper.CreateConfig();
        var sut = new WeatherService(client, config); // assumes ctor (HttpClient, IConfiguration)

        var result = await sut.GetWeatherAsync(-41.2865, 174.7762);

        result.Should().NotBeNull();
        result!.TemperatureCelsius.Should().Be(14.5);
        result.WindSpeedKph.Should().BeApproximately(19.8, 0.01);
        result.Condition.Should().Be("Sunny"); // Clear -> Sunny
    }

    [Fact]
    public async Task GetWeatherAsync_Maps_Rain_And_Windy_Fallback()
    {
        var json = """
        {
          "weather": [ { "main": "Rain" } ],
          "main": { "temp": 9.3 },
          "wind": { "speed": 2.0 }
        }
        """;

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var client = TestHelper.CreateHttpClient(response);
        var config = TestHelper.CreateConfig();
        var sut = new WeatherService(client, config);

        var result = await sut.GetWeatherAsync(-41.0, 175.0);

        result.Should().NotBeNull();
        result!.Condition.Should().Be("Rainy");
        result.WindSpeedKph.Should().BeApproximately(7.2, 0.001);
    }

    [Fact]
    public async Task GetWeatherAsync_When_Unknown_Main_And_Strong_Wind_Returns_Windy()
    {
        // wind 9 m/s = 32.4 km/h -> >= 30 => "Windy"
        var json = """
        {
          "weather": [ { "main": "Clouds" } ],
          "main": { "temp": 12.0 },
          "wind": { "speed": 9.0 }
        }
        """;

        var response = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var http = TestHelper.CreateHttpClient(response);
        var config = TestHelper.CreateConfig();
        var sut = new WeatherService(http, config);

        var result = await sut.GetWeatherAsync(-41.0, 175.0);

        result.Should().NotBeNull();
        result!.Condition.Should().Be("Windy");
        result.WindSpeedKph.Should().BeApproximately(32.4, 0.001);
    }

    [Fact]
    public async Task GetWeatherAsync_ReturnsNull_On_NonSuccess_Status()
    {
        var response = new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("""{"cod":401,"message":"Invalid API key"}""", Encoding.UTF8, "application/json")
        };

        var http = TestHelper.CreateHttpClient(response);
        var config = TestHelper.CreateConfig();
        var sut = new WeatherService(http, config);

        var result = await sut.GetWeatherAsync(-41.2865, 174.7762);

        result.Should().BeNull();
    }

    [Fact]
    public async Task GetWeatherAsync_ReturnsNull_When_ApiKey_Missing()
    {
        var http = TestHelper.CreateHttpClient(new HttpResponseMessage(HttpStatusCode.OK));
        var config = TestHelper.CreateConfig(apiKey: "");
        var sut = new WeatherService(http, config);

        var result = await sut.GetWeatherAsync(-41.2865, 174.7762);

        result.Should().BeNull();
    }
}