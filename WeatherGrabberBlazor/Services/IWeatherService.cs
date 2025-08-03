namespace WeatherGrabber.Services;

public interface IWeatherService
{
    Task FetchAndStoreWeatherAsync();
}