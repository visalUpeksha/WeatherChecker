using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherChecker.Domain.Models;

namespace WeatherChecker.Application.IService
{
    public interface IWeatherService
    {
        Task<Weather> GetCurrentWeatherCondition(double latitude, double longitude);
    }
}
