using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherCli.Configuration
{
    public class OpenMeteoSettings
    {
        public string GeocodingUrl { get; set; } = string.Empty;
        public string WeatherUrl { get; set; } = string.Empty;
        public int ForecastDays { get; set; }
        public int SearchResultCount { get; set; }
    }
}
