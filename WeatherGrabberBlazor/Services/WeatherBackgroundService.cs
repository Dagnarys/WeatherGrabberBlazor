namespace WeatherGrabber.Services;

public class WeatherBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<WeatherBackgroundService> _logger;
    private readonly int _interval;

    public WeatherBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<WeatherBackgroundService> logger,
        IConfiguration configuration)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
        _interval = configuration.GetValue<int>("WeatherGrabber:PollIntervalMinutes", 30) * 60 * 1000;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Фоновый сервис получения погоды запущен.");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var weatherService = scope.ServiceProvider.GetRequiredService<IWeatherService>();
                await weatherService.FetchAndStoreWeatherAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка в фоновой задаче");
            }

            await Task.Delay(_interval, stoppingToken);
        }

        _logger.LogInformation("Фоновый сервис остановлен.");
    }
}