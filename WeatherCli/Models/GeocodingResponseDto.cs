using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherCli.Models
{
    public class GeocodingResponseDto
    {
        public List<LocationDto>? Results { get; set; } = new();
    }
}
