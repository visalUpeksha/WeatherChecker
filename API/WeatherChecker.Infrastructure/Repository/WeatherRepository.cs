using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using WeatherChecker.Application.IRepository;
using WeatherChecker.Domain.Models;
using WeatherChecker.Infrastructure.Models;

namespace WeatherChecker.Infrastructure.Repository
{
    public class WeatherRepository : IWeatherRepository
    {
        private readonly HttpClient _httpClient;
        private readonly OpenWatherApiOptions _options;
        private string OpenWeatherAPIResponse = string.Empty;

        public WeatherRepository(HttpClient httpClient, IOptions<OpenWatherApiOptions> options)
        {
            _httpClient = httpClient;
            _options = options.Value;
        }

        public async Task<CurrentWeather> GetOpenWeatherAPIResponseAsync(double latitude, double longitude)
        {
            await CallOpenWatherAPIAsync(latitude, longitude);
            using var doc = JsonDocument.Parse(OpenWeatherAPIResponse);
            var root = doc.RootElement;

            if (!ValidateOpenWeatherResponse(root))
            {
                var result = new CurrentWeather
                {
                    CurrentWeatherType = root.GetProperty("weather")[0].GetProperty("main").GetString(),
                    Temperature = root.GetProperty("main").GetProperty("temp").GetDouble(),
                    WindSpeed = root.GetProperty("wind").GetProperty("speed").GetDouble(),
                    Success = true
                };

                return result;
            }
            else
            {
                return new CurrentWeather { Success = false, error = root.GetProperty("error").GetString(), StatusCode = root.GetProperty("statusCode").GetInt32() };
            }
        }

        private bool ValidateOpenWeatherResponse(JsonElement root)
        {
            if (root.TryGetProperty("error", out _))
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task CallOpenWatherAPIAsync(double latitude, double longitude)
        {
            var url = $"{_options.BaseUrl}?lat={latitude}&lon={longitude}&units=Metric";

            _httpClient.DefaultRequestHeaders.Clear();
            _httpClient.DefaultRequestHeaders.Add("X-API-Key", _options.ApiKey);

            try
            {
                var response = await _httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode)
                {
                    OpenWeatherAPIResponse =  await response.Content.ReadAsStringAsync();
                }
                else
                {
                    OpenWeatherAPIResponse = JsonSerializer.Serialize(new
                    {
                        error = "API call failed",
                        statusCode = (int)response.StatusCode
                    });
                }
            }
            catch (Exception ex)
            {
                OpenWeatherAPIResponse = JsonSerializer.Serialize(new
                {
                    error = ex.Message,
                    statusCode = 503
                });
            }
            
        }
    }
}
