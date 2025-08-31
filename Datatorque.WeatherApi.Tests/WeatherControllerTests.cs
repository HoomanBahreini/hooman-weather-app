using System.Net;
using System.Reflection;
using System.Text;
using Datatorque.WeatherApi.Controllers;
using Datatorque.WeatherApi.Models;
using Datatorque.WeatherApi.Services;
using Datatorque.WeatherApi.Tests.Helpers; // StubHttpMessageHandler
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;

namespace Datatorque.WeatherApi.Tests;

public class WeatherControllerTests
{
    private static WeatherController CreateController(HttpResponseMessage response, string apiKey = "TEST_KEY")
    {
        var client = TestHelper.CreateHttpClient(response);
        var cfg = TestHelper.CreateConfig(apiKey);
        var weatherSvc = new WeatherService(client, cfg);
        var recoSvc = new RecommendationService(); // real impl
        return new WeatherController(weatherSvc, recoSvc);
    }

    // The controller uses a private static _requestCount; reset it for deterministic tests.
    private static void SetRequestCount(int value)
    {
        var field = typeof(WeatherController)
            .GetField("_requestCount", BindingFlags.NonPublic | BindingFlags.Static);
        field!.SetValue(null, value);
    }

    [Fact]
    public async Task Get_Returns_BadRequest_When_LatLon_Invalid()
    {
        SetRequestCount(0);

        // Response won't be used because we fail fast on validation
        var controller = CreateController(new HttpResponseMessage(HttpStatusCode.OK));

        var result = await controller.Get(double.NaN, 174.77);

        result.Should().BeOfType<BadRequestObjectResult>()
              .Which.Value.Should().Be("Invalid lat/lon");
    }

    [Fact]
    public async Task Get_Returns_503_On_Every_Fifth_Request()
    {
        // Force next increment to 5 (simulated outage path)
        SetRequestCount(4);

        var controller = CreateController(new HttpResponseMessage(HttpStatusCode.OK));

        var result = await controller.Get(-41.28, 174.77);

        var obj = result as ObjectResult;
        obj.Should().NotBeNull();
        obj!.StatusCode.Should().Be(503);
        obj.Value.Should().Be("Service Unavailable (simulated)");
    }

    [Fact]
    public async Task Get_Returns_502_When_WeatherService_Returns_Null()
    {
        SetRequestCount(0);

        // Simulate upstream failure (e.g., 401 from OWM) so WeatherService returns null
        var upstream = new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("""{"cod":401,"message":"Invalid API key"}""", Encoding.UTF8, "application/json")
        };

        var controller = CreateController(upstream);

        var result = await controller.Get(-41.2865, 174.7762);

        var obj = result as ObjectResult;
        obj.Should().NotBeNull();
        obj!.StatusCode.Should().Be(502);
        obj.Value.Should().Be("Failed to fetch weather data");
    }

    [Fact]
    public async Task Get_Returns_200_With_Body_And_Recommendation()
    {
        SetRequestCount(0);

        // Minimal viable OWM success payload: Clear -> Sunny, wind 5.5 m/s => 19.8 km/h
        var json = """
        {
          "weather": [ { "main": "Clear" } ],
          "main": { "temp": 14.5 },
          "wind": { "speed": 5.5 }
        }
        """;

        var upstream = new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        };

        var controller = CreateController(upstream);

        var result = await controller.Get(-41.2865, 174.7762);

        var ok = result as OkObjectResult;
        ok.Should().NotBeNull();

        var body = ok!.Value as WeatherResponse;
        body.Should().NotBeNull();
        body!.TemperatureCelsius.Should().Be(14.5);
        body.WindSpeedKph.Should().BeApproximately(19.8, 0.01);
        body.Condition.Should().Be("Sunny");
        body.Recommendation.Should().NotBeNullOrWhiteSpace();
        // If your RecommendationService follows the spec exactly, you can assert:
        // body.Recommendation.Should().Be("Don't forget to bring a hat");
    }
}
