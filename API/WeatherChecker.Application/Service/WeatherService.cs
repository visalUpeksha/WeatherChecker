using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherChecker.Application.IRepository;
using WeatherChecker.Application.IService;
using WeatherChecker.Domain.Models;

namespace WeatherChecker.Application.Service
{
    public class WeatherService : IWeatherService
    {
        private readonly IWeatherRepository _weatherRepository;

        int requestCount = 0;
        public WeatherService(IWeatherRepository weatherRepository) {
            _weatherRepository = weatherRepository;
        }
        public async Task<Weather> GetCurrentWeatherCondition(double latitude, double longitude)
        {
            if(requestCount < 4)
            {
                Interlocked.Increment(ref requestCount);
                CurrentWeather OpenWeatherResponse = await _weatherRepository.GetOpenWeatherAPIResponseAsync(latitude, longitude);
                if (OpenWeatherResponse.Success)
                {
                    return ParseOpenWeatherResponse(OpenWeatherResponse);
                }
                else
                {
                    return new Weather() { Success = false, error = OpenWeatherResponse.error, StatusCode = OpenWeatherResponse.StatusCode };
                }
            }
            else
            {
                requestCount = 0;
                return new Weather() { Success = false, error = "Servie Unavailable", StatusCode = 503 };
            }
            
        }

        private Weather ParseOpenWeatherResponse(CurrentWeather openWeatherResponse)
        {
            Weather result = new();
            result.CurrentTemperature = openWeatherResponse.Temperature;
            result.WindSpeed = openWeatherResponse.WindSpeed * 3.6;
            SetWeatherType(ref result, openWeatherResponse);
            SetRecommendation(ref result);
            result.Success = true;
            return result;
        }

        private void SetRecommendation(ref Weather result)
        {
            switch (result.WeatherCondition.ToLower()) {
                case "sunny":
                    result.Recommendation = "Don't forget to bring a hat";
                    break;
                case "rainy":
                    result.Recommendation = "Don’t forget the umbrella";
                    break;
            }

            if(result.CurrentTemperature > 25)
            {
                result.Recommendation = "It’s a great day for a swim";
            }

            if (result.CurrentTemperature < 15 && (result.WeatherCondition.ToLower() == "rainy" || result.WeatherCondition.ToLower() == "snowing"))
            {
                result.Recommendation = "Don't forget to bring a coat";
            }
        }

        private void SetWeatherType(ref Weather result, CurrentWeather openWeatherResponse)
        {
            if (openWeatherResponse.CurrentWeatherType.ToLower().Contains("clear"))
            {
                result.WeatherCondition = "Sunny";
            }
            else if (openWeatherResponse.CurrentWeatherType.ToLower().Contains("snow"))
            {
                result.WeatherCondition = "Snowing";
            }
            else if (openWeatherResponse.CurrentWeatherType.ToLower().Contains("rain"))
            {
                result.WeatherCondition = "Rainy";
            }
            else if (openWeatherResponse.WindSpeed >= 10)
            {
                result.WeatherCondition = "Windy"; // I assumed if the wind speed is greater than 10 meters per second its a windy day
            }
            else
            {
                result.WeatherCondition = openWeatherResponse.CurrentWeatherType;
            }
        }
    }
}
