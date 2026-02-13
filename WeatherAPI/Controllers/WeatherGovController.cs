using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace WeatherAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherGovController : ControllerBase
    {
        private readonly HttpClient _httpClient;

        public WeatherGovController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("WeatherAPI/1.0 (contact@example.com)");
        }

        [HttpGet("points/{lat},{lon}")]
        public async Task<IActionResult> GetPointData(double lat, double lon)
        {
            var url = $"https://api.weather.gov/points/{lat},{lon}";
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, response.Content.Headers.ContentType?.ToString() ?? "application/json");
        }

        [HttpGet("forecast/{lat},{lon}")]
        public async Task<IActionResult> GetForecast(double lat, double lon)
        {
            var pointsUrl = $"https://api.weather.gov/points/{lat},{lon}";
            var pointsResponse = await _httpClient.GetAsync(pointsUrl);
            var pointsContent = await pointsResponse.Content.ReadAsStringAsync();

            if (!pointsResponse.IsSuccessStatusCode)
                return Content(pointsContent, "application/json");

            using var doc = JsonDocument.Parse(pointsContent);
            var forecastUrl = doc.RootElement
                .GetProperty("properties")
                .GetProperty("forecast")
                .GetString();

            var forecastResponse = await _httpClient.GetAsync(forecastUrl);
            var forecastContent = await forecastResponse.Content.ReadAsStringAsync();
            return Content(forecastContent, forecastResponse.Content.Headers.ContentType?.ToString() ?? "application/json");
        }
    }
}


