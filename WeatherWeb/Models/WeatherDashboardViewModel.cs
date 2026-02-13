namespace WeatherWeb.Models;

public class WeatherDashboardViewModel
{
    public double Lat { get; set; }
    public double Lon { get; set; }
    public PointsProperties? Points { get; set; }
    public List<ForecastPeriod> Periods { get; set; } = new();
    public string? ErrorMessage { get; set; }
}

public class PointsProperties
{
    public string? City { get; set; }
    public string? State { get; set; }
    public string? GridId { get; set; }
    public int GridX { get; set; }
    public int GridY { get; set; }
    public string? TimeZone { get; set; }
}

public class ForecastPeriod
{
    public string? Name { get; set; }
    public bool IsDaytime { get; set; }
    public DateTimeOffset StartTime { get; set; }
    public int Temperature { get; set; }
    public string? TemperatureUnit { get; set; }
    public string? WindSpeed { get; set; }
    public string? WindDirection { get; set; }
    public string? ShortForecast { get; set; }
    public string? DetailedForecast { get; set; }
    public string? Icon { get; set; }
}
