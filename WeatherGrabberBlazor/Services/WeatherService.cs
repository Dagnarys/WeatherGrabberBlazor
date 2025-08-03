using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WeatherGrabber.Data;
using WeatherGrabber.Models;

namespace WeatherGrabber.Services;

public class WeatherService(
    IHttpClientFactory httpClientFactory,
    WeatherContext context,
    IConfiguration configuration,
    ILogger<WeatherService> logger) : IWeatherService
{
    private readonly IHttpClientFactory _httpClientFactory = httpClientFactory;
    private readonly WeatherContext _context = context;
    private readonly IConfiguration _configuration = configuration;
    private readonly ILogger<WeatherService> _logger = logger;

    public async Task FetchAndStoreWeatherAsync()
    {
        var cities = _configuration.GetSection("WeatherGrabber:Cities").Get<string[]>();
        var apiKey = _configuration["WeatherGrabber:ApiKey"];

        if (cities == null || string.IsNullOrEmpty(apiKey))
        {
            _logger.LogError("Города или API-ключ не настроены.");
            return;
        }

        // Получаем именованный клиент
        var httpClient = _httpClientFactory.CreateClient("OpenWeather");

        foreach (var city in cities)
        {
            try
            {
                // Теперь путь относительный — BaseAddress добавится автоматически
                var response = await httpClient.GetAsync(
                    $"/data/2.5/weather?q={city}&appid={apiKey}&units=metric"
                );

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning("Не удалось получить данные для города {City}: {StatusCode}", city, response.StatusCode);
                    continue;
                }

                using var stream = await response.Content.ReadAsStreamAsync();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var weatherData = await JsonSerializer.DeserializeAsync<OpenWeatherResponse>(stream, options);

                if (weatherData?.Main?.Temp == null)
                {
                    _logger.LogWarning("Нет данных о температуре для города {City}", city);
                    continue;
                }

                var record = new WeatherHistory
                {
                    City = city,
                    Temperature = (double)weatherData.Main.Temp,
                    TimestampUtc = DateTime.UtcNow
                };
                // Проверка на дубликат: есть ли запись для этого города в интервале ±1 минута?
                var minuteBefore = record.TimestampUtc.AddMinutes(-1);
                var minuteAfter = record.TimestampUtc.AddMinutes(1);

                var exists = await _context.WeatherHistory
                    .AnyAsync(w => w.City == city &&
                                   w.TimestampUtc >= minuteBefore &&
                                   w.TimestampUtc <= minuteAfter);
                if (!exists)
                {
                    _context.WeatherHistory.Add(record);
                    _logger.LogInformation("Сохранено: {City}, {Temp}°C", city, record.Temperature);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обработке города {City}", city);
            }
        }

        await _context.SaveChangesAsync();
    }
}

// Вспомогательные классы
public class OpenWeatherResponse
{
    public MainData? Main { get; set; }
}

public class MainData
{
    public double? Temp { get; set; }
}