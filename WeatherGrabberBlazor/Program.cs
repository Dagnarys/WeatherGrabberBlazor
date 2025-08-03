using WeatherGrabberBlazor.Components;

using WeatherGrabber.Data;
using WeatherGrabber.Models;
using WeatherGrabber.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов — ВСЁ до Build()!

// Razor Components
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddBlazorBootstrap();
// Логирование
builder.Logging.AddConsole();
// Добавление DbContext
builder.Services.AddDbContext<WeatherContext>(options =>
    options.UseSqlite("Data Source=weather.db"));

// HTTP Client
builder.Services.AddHttpClient("OpenWeather", client =>
{
    client.BaseAddress = new Uri("https://api.openweathermap.org/");
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Сервисы
builder.Services.AddScoped<IWeatherService, WeatherService>();
builder.Services.AddHostedService<WeatherBackgroundService>();

// --- ВАЖНО: ВСЕ Add*() ДО Build() ---

var app = builder.Build();

// Создание БД — можно после Build(), т.к. мы используем ServiceProvider
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<WeatherContext>();
    context.Database.EnsureCreated();
}

// Настройка конвейера HTTP-запросов
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}


app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

// Minimal API
app.MapGet("/weather/{city}", async (string city, WeatherContext context) =>
{
    var data = await context.WeatherHistory
        .Where(w => w.City.ToLower() == city.ToLower())
        .OrderByDescending(w => w.TimestampUtc)
        .Take(20)
        .Select(w => new
        {
            w.City,
            w.Temperature,
            Timestamp = w.TimestampUtc.ToString("yyyy-MM-ddTHH:mm:ss'Z'")
        })
        .ToListAsync();

    return data.Any() ? Results.Ok(data) : Results.NotFound($"Нет данных для города {city}");
})
.WithName("GetWeatherHistory");

app.MapGet("/weather/{city}/latest", async (string city, WeatherContext context) =>
{
    var latest = await context.WeatherHistory
        .Where(w => w.City.ToLower() == city.ToLower())
        .OrderByDescending(w => w.TimestampUtc)
        .Select(w => new
        {
            w.City,
            w.Temperature,
            Timestamp = w.TimestampUtc.ToString("yyyy-MM-ddTHH:mm:ss'Z'")
        })
        .FirstOrDefaultAsync();

    return latest != null ? Results.Ok(latest) : Results.NotFound($"Нет данных для города {city}");
})
.WithName("GetLatestWeather");

// Blazor
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();



app.Run();