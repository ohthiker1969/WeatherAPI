using System.Text.Json;
using WeatherWeb.Models;

namespace WeatherWeb.Services;

public class WeatherApiClient(HttpClient httpClient)
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public async Task<(PointsProperties? points, string? error)> GetPointsAsync(double lat, double lon)
    {
        var response = await httpClient.GetAsync($"api/weathergov/points/{lat},{lon}");
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return (null, $"Points API error {(int)response.StatusCode}: {json}");

        using var doc = JsonDocument.Parse(json);
        var props = doc.RootElement.GetProperty("properties");

        var relativeLocation = props.TryGetProperty("relativeLocation", out var rl)
            ? rl.GetProperty("properties")
            : default;

        return (new PointsProperties
        {
            City      = relativeLocation.ValueKind != JsonValueKind.Undefined ? relativeLocation.GetProperty("city").GetString() : null,
            State     = relativeLocation.ValueKind != JsonValueKind.Undefined ? relativeLocation.GetProperty("state").GetString() : null,
            GridId    = props.TryGetProperty("gridId", out var gid) ? gid.GetString() : null,
            GridX     = props.TryGetProperty("gridX", out var gx) ? gx.GetInt32() : 0,
            GridY     = props.TryGetProperty("gridY", out var gy) ? gy.GetInt32() : 0,
            TimeZone  = props.TryGetProperty("timeZone", out var tz) ? tz.GetString() : null,
        }, null);
    }

    public async Task<(List<ForecastPeriod> periods, string? error)> GetForecastAsync(double lat, double lon)
    {
        var response = await httpClient.GetAsync($"api/weathergov/forecast/{lat},{lon}");
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return (new(), $"Forecast API error {(int)response.StatusCode}: {json}");

        using var doc = JsonDocument.Parse(json);
        var periodsJson = doc.RootElement
            .GetProperty("properties")
            .GetProperty("periods");

        var periods = periodsJson.Deserialize<List<ForecastPeriod>>(JsonOptions) ?? new();
        return (periods, null);
    }
}
