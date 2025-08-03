# 🌤️ WeatherGrabberBlazor

**Blazor Server + OpenWeather API + SQLite + Docker + Swagger**

Приложение для сбора, хранения и визуализации погоды в реальном времени.  
Собирает данные по **Москве, Волгограду и Благовещенску**, сохраняет в **SQLite**, и отображает на графике.

![Blazor](https://img.shields.io/badge/.NET-Blazor-blue?logo=dotnet)
![Docker](https://img.shields.io/badge/Docker-Container-blue?logo=docker)
![SQLite](https://img.shields.io/badge/Database-SQLite-black?logo=sqlite)
![OpenWeather](https://img.shields.io/badge/API-OpenWeather-green)

---

## 📌 Функционал

- 📡 Автоматический сбор погоды каждые 30 минут (`IHostedService`)
- 💾 Хранение в **SQLite** (`weather.db`)
- 📈 Отображение температуры на графике (Blazor + BlazorBootstrap)
- 🌐 REST API с **Swagger UI** для просмотра данных
- 🐳 Полная поддержка **Docker**
- 🧪 Готов к развёртыванию в продакшене

---

## 🚀 Быстрый старт

### 1. Получите API-ключ от OpenWeather

1. Перейдите: [https://openweathermap.org/api](https://openweathermap.org/api)
2. Зарегистрируйтесь и получите **API Key**
3. Сохраните его — он понадобится ниже

---

### 2. Настройте `appsettings.json`

Создайте или обновите файл `appsettings.json`:

```json
{
  "WeatherGrabber": {
    "Cities": [ "Moscow", "Volgograd", "Blagoveshchensk" ],
    "ApiKey": "ваш_ключ_здесь",
    "PollIntervalMinutes": 30
  },
  "Kestrel": {
    "Endpoints": {
      "Http": {
        "Url": "http://+:5000"
      }
    }
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*"
}
```

---

### 3. Запустить 
Перейти в папку с проектом WeatherGrabberBlazor
прописать в терминале

`docker-compose up --build`

Перейти на адрес с графиком http://localhost:5000/

По умолчанию будет только 1 запись, так как отсутствуют записи в бд.

Для перехода на swagger http://localhost:5000/swagger
в city прописать город.

Для перехода на страницу с запросом GET города Москва 20 последних записей http://localhost:5000/weather/Moscow

Для перехода на страницу с запросом GET города Москва последней записи http://localhost:5000/weather/Moscow/latest

### 4. Примеры запросов к API
http://localhost:5000/weather/Moscow

![http://localhost:5000/weather/Moscow](image-4.png)

http://localhost:5000/weather/Moscow/latest

![http://localhost:5000/weather/Moscow/latest](image-1.png)