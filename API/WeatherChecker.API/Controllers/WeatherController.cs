using Microsoft.AspNetCore.Mvc;
using WeatherChecker.Application.IService;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace WeatherChecker.API.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class WeatherController : ControllerBase
    {
        private IWeatherService weatherService;
        public WeatherController(IWeatherService _weatherService)
        {
            weatherService = _weatherService;
        } 

        [HttpGet]
        public async Task<IActionResult> GetAsync(double latitude, double longitude)
        {
            var weatherResponse = await weatherService.GetCurrentWeatherCondition(latitude,longitude);
            if(weatherResponse.Success) { 
                return Ok(new {
                    weatherResponse.CurrentTemperature, 
                    weatherResponse.WindSpeed, 
                    weatherResponse.WeatherCondition,
                    weatherResponse.Recommendation
                }); 
            }
            else { return StatusCode(weatherResponse.StatusCode, weatherResponse); }
        }

    }
}
