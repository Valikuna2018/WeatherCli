using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace WeatherCli.Models
{
    public class DailyWeatherDto
    {
        [JsonPropertyName("time")]
        public List<string>? Times { get; set; } = new();
        [JsonPropertyName("temperature_2m_max")]
        public List<double>? MaxTemperatures { get; set; } = new();
        [JsonPropertyName("temperature_2m_min")]
        public List<double>? MinTemperatures { get; set; } = new();
    }
}
