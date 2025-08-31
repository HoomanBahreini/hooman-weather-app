using Datatorque.WeatherApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace Datatorque.WeatherApi.Controllers;

[ApiController]
[Route("weather")]
public class WeatherController : ControllerBase
{
    private readonly WeatherService _weatherService;
    private readonly RecommendationService _recommendationService;
    private static int _requestCount = 0;

    public WeatherController(WeatherService weatherService, RecommendationService recommendationService)
    {
        _weatherService = weatherService;
        _recommendationService = recommendationService;
    }

    /// <summary>
    /// Retrieves the current weather forecast for the given coordinates
    /// and provides clothing recommendations.
    /// </summary>
    /// <param name="lat">
    /// The latitude of the location (in decimal degrees), e.g., -41.2865 for Wellington, New Zealand.
    /// </param>
    /// <param name="lon">
    /// The longitude of the location (in decimal degrees), e.g., 174.7762 for Wellington, New Zealand.
    /// </param>
    /// <returns>
    /// An <see cref="IActionResult"/> containing:
    /// <list type="bullet">
    ///   <item><description><c>200 OK</c> – the weather forecast and recommendation.</description></item>
    ///   <item><description><c>400 Bad Request</c> – if the latitude or longitude is invalid.</description></item>
    ///   <item><description><c>502 Bad Gateway</c> – if weather data could not be fetched.</description></item>
    ///   <item><description><c>503 Service Unavailable</c> – simulated failure every 5th request.</description></item>
    /// </list>
    /// </returns>
    [HttpGet]
    [Produces("application/json")]
    public async Task<IActionResult> Get([FromQuery] double lat, [FromQuery] double lon)
    {
        if (double.IsNaN(lat) || double.IsNaN(lon))
        {
            return BadRequest("Invalid lat/lon");
        }

        var current = Interlocked.Increment(ref _requestCount);
        if (current % 5 == 0)
        {
            return StatusCode(503, "Service Unavailable (simulated)");
        }

        var forecast = await _weatherService.GetWeatherAsync(lat, lon);
        if (forecast == null)
        {
            return StatusCode(502, "Failed to fetch weather data");
        }


        forecast.Recommendation = _recommendationService.GetRecommendation(forecast);
        return Ok(forecast);
    }
}