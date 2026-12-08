using System;
using System.Collections.Generic;
using System.Text;
using System.Net;
using WeatherCli.Configuration;
using WeatherCli.Services;
using WeatherCli.Models;

namespace WeatherCli.Tests
{
    public class WeatherServiceTests
    {
        [Fact]
        public async Task GetWeatherAsync_ReturnsCurrentWeather()
        {
            string json = """
{
    "latitude": 41.69143,
    "longitude": 44.83412,
    "timezone": "Asia/Tbilisi",
    "current": {
        "time": "2026-12-09T12:00",
        "temperature_2m": 15.5,
        "wind_speed_10m": 8.2
    },
    "daily": {
        "time": [
            "2026-12-09",
            "2026-12-10",
            "2026-12-11"
        ],
        "temperature_2m_max": [18.5, 20.0, 17.3],
        "temperature_2m_min": [10.2, 11.5, 9.0]
    }
}
""";
            HttpResponseMessage fakeResponse = new(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };

            FakeHttpMessageHandler fakeHandler = new(fakeResponse);

            using HttpClient client = new(fakeHandler);

            OpenMeteoSettings settings = new()
            {
                WeatherUrl = "https://example.com/weather",
                ForecastDays = 3
            };

            WeatherService service = new(client, settings);

            WeatherResponseDto? result = await service.GetWeatherAsync(41.69143, 44.83412, CancellationToken.None);

            Assert.NotNull(result);
            Assert.NotNull(result.Current);
            Assert.Equal("Asia/Tbilisi", result.Timezone);
            Assert.Equal("2026-12-09T12:00", result.Current.Time);
            Assert.Equal(15.5, result.Current.Temperature);
            Assert.Equal(8.2, result.Current.WindSpeed);
        }

        [Fact]
        public async Task GetWeatherAsync_ReturnsDailyForecast()
        {
            string json = """
{
    "latitude": 41.69143,
    "longitude": 44.83412,
    "timezone": "Asia/Tbilisi",
    "current": {
        "time": "2026-12-09T12:00",
        "temperature_2m": 15.5,
        "wind_speed_10m": 8.2
    },
    "daily": {
        "time": [
            "2026-12-09",
            "2026-12-10",
            "2026-12-11"
        ],
        "temperature_2m_max": [18.5, 20.0, 17.3],
        "temperature_2m_min": [10.2, 11.5, 9.0]
    }
}
""";
            HttpResponseMessage fakeResponse = new(HttpStatusCode.OK)
            {
                Content = new StringContent(json)
            };

            FakeHttpMessageHandler fakeHandler = new(fakeResponse);

            using HttpClient client = new(fakeHandler);

            OpenMeteoSettings settings = new()
            {
                WeatherUrl = "https://example.com/weather",
                ForecastDays = 3
            };

            WeatherService service = new(client, settings);

            WeatherResponseDto? result = await service.GetWeatherAsync(41.69143, 44.83412, CancellationToken.None);

            Assert.NotNull(result);
            Assert.NotNull(result.Daily);
            Assert.NotNull(result.Daily.Times);
            Assert.NotNull(result.Daily.MaxTemperatures);
            Assert.NotNull(result.Daily.MinTemperatures);

            Assert.Equal(3, result.Daily.Times.Count);
            Assert.Equal(3, result.Daily.MaxTemperatures.Count);
            Assert.Equal(3, result.Daily.MinTemperatures.Count);

            Assert.Equal(18.5, result.Daily.MaxTemperatures[0]);
            Assert.Equal(10.2, result.Daily.MinTemperatures[0]);
        }
    }
}
