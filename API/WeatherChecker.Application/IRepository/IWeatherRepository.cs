using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherChecker.Domain.Models;

namespace WeatherChecker.Application.IRepository
{
    public interface IWeatherRepository
    {
        Task<CurrentWeather> GetOpenWeatherAPIResponseAsync(double latitude, double longitude);
    }
}
