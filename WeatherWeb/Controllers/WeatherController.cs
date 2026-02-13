using Microsoft.AspNetCore.Mvc;
using WeatherWeb.Models;
using WeatherWeb.Services;

namespace WeatherWeb.Controllers;

public class WeatherController(WeatherApiClient weatherApiClient) : Controller
{
    [HttpGet]
    public IActionResult Index() => View();

    [HttpGet]
    public async Task<IActionResult> Dashboard(double lat, double lon)
    {
        var vm = new WeatherDashboardViewModel { Lat = lat, Lon = lon };

        try
        {
            var (points, pointsError) = await weatherApiClient.GetPointsAsync(lat, lon);
            var (periods, forecastError) = await weatherApiClient.GetForecastAsync(lat, lon);

            vm.Points = points;
            vm.Periods = periods;
            vm.ErrorMessage = pointsError ?? forecastError;
        }
        catch (KeyNotFoundException)
        {
            vm.ErrorMessage = "Location not supported - United States locations only.";
        }

        return View(vm);
    }
}
