using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using WeatherCli.Configuration;
using WeatherCli.Models;

namespace WeatherCli.Services
{
    public class GeocodingService
    {
        private readonly HttpClient _client;
        private readonly OpenMeteoSettings _settings;

        public GeocodingService(HttpClient client,OpenMeteoSettings settings)
        {
            _client = client;
            _settings = settings;
        }

        public async Task<LocationDto?> GetLocationAsync(string city,CancellationToken token)
        {
            string url = $"{_settings.GeocodingUrl}?name={Uri.EscapeDataString(city)}&count={_settings.SearchResultCount}";
            using HttpResponseMessage response = await _client.GetAsync(url, token);

            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync(token);


            JsonSerializerOptions options = new()
            {
                PropertyNameCaseInsensitive = true
            };

            GeocodingResponseDto? locations = JsonSerializer.Deserialize<GeocodingResponseDto>(json,options);

            return locations?.Results?.FirstOrDefault();

        }
    }
}
