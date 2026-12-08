using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherCli.Models
{
    public class WeatherResponseDto
    {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Timezone { get; set; } = string.Empty;
        public CurrentWeatherDto? Current { get; set; }
        public DailyWeatherDto? Daily { get; set; }

    }
}
