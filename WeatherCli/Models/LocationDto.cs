using System;
using System.Collections.Generic;
using System.Text;

namespace WeatherCli.Models
{
    public class LocationDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public string Country { get; set; } = string.Empty;
        public string Timezone { get; set; } = string.Empty;
    }
}
