using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherChecker.Domain.Models
{
    public class Weather
    {
        public double CurrentTemperature { get; set; }
        public double WindSpeed { get; set; }
        public string WeatherCondition { get; set; } = string.Empty;
        public string Recommendation { get; set; } = string.Empty;
        public bool Success { get; set; }
        public string? error;
        public int StatusCode;
    }
}
