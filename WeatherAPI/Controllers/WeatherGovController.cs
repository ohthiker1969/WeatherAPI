using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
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
            var url = $"https://api.weather.gov/points/{lat},{lon}/forecast";
            var response = await _httpClient.GetAsync(url);
            var content = await response.Content.ReadAsStringAsync();
            return Content(content, response.Content.Headers.ContentType?.ToString() ?? "application/json");
        }
    }
}


