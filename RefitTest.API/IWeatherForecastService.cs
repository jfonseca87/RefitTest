using Refit;

namespace RefitTest.Client.API;

public interface IWeatherForecastService
{
    [Get("/weatherforecast")]
    Task<ApiResponse<IEnumerable<WeatherForecast>>> GetWeatherForecastAsync();
}

public class WeatherForecast
{
    public DateOnly Date { get; set; }
    public int TemperatureC { get; set; }
    public string? Summary { get; set; }
}
