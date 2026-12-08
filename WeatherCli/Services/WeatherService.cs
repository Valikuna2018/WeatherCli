using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;
using WeatherCli.Configuration;
using WeatherCli.Models;

namespace WeatherCli.Services
{
    public class WeatherService
    {
        private readonly HttpClient _client;
        private readonly OpenMeteoSettings _settings;

        public WeatherService(HttpClient client,OpenMeteoSettings settings)
        {
            _client = client;
            _settings = settings;
        }

        public async Task<WeatherResponseDto?> GetWeatherAsync(double latitude,double longitude,CancellationToken token)
        {
            string lat = latitude.ToString(CultureInfo.InvariantCulture);
            string lon = longitude.ToString(CultureInfo.InvariantCulture);
            string url = $"{_settings.WeatherUrl}?latitude={lat}&longitude={lon}&current=temperature_2m,wind_speed_10m&daily=temperature_2m_max,temperature_2m_min&timezone=auto&forecast_days={_settings.ForecastDays}";

            using HttpResponseMessage response = await _client.GetAsync(url, token);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync(token);

            JsonSerializerOptions options = new()
            {
                PropertyNameCaseInsensitive = true
            };

            WeatherResponseDto? weatherResponse = JsonSerializer.Deserialize<WeatherResponseDto>(json, options);

            return weatherResponse;
        }
    }
}
