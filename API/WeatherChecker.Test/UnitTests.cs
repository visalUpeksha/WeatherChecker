using Moq;
using WeatherChecker.Application.IRepository;
using WeatherChecker.Application.Service;
using WeatherChecker.Domain.Models;

namespace WeatherChecker.Test
{
    public class Tests
    {
        [Test]
        public async Task GetCurrentWeatherConditions_Returns_Success_When_Repo_Returns_Success()
        {
            var mockRepo = new Mock<IWeatherRepository>();

            mockRepo.Setup(repo => repo.GetOpenWeatherAPIResponseAsync(It.IsAny<double>(), It.IsAny<double>()))
                .ReturnsAsync(new CurrentWeather
                {
                    Success = true,
                    Temperature = 20.0,
                    WindSpeed = 5.0,
                    CurrentWeatherType = "Sunny"
                });

            var weatherService = new WeatherService(mockRepo.Object);
            var result = await weatherService.GetCurrentWeatherCondition(1.1, 2.2);

            Assert.True(result.Success);
            Assert.AreEqual(20.0, result.CurrentTemperature);
            Assert.AreEqual(18.0, result.WindSpeed); // 5 * 3.6
            Assert.AreEqual("Don't forget to bring a hat", result.Recommendation);
        }

        [Test]
        public async Task GetCurrentWeatherCondition_ReturnsError_WhenRepositoryFailsAsync()
        {
            var mockRepo = new Mock<IWeatherRepository>();
            mockRepo.Setup(x => x.GetOpenWeatherAPIResponseAsync(It.IsAny<double>(), It.IsAny<double>()))
                    .ReturnsAsync(new CurrentWeather
                    {
                        Success = false,
                        error = "API error",
                        StatusCode = 500
                    });

            var service = new WeatherService(mockRepo.Object);
            var result = await service.GetCurrentWeatherCondition(1.1, 2.2);

            Assert.IsFalse(result.Success);
            Assert.AreEqual("API error", result.error);
            Assert.AreEqual(500, result.StatusCode);
        }

        [Test]
        public async Task GetCurrentWeatherCondition_Returns503_OnFifthRequestAsync()
        {
            var mockRepo = new Mock<IWeatherRepository>();
            mockRepo.Setup(x => x.GetOpenWeatherAPIResponseAsync(It.IsAny<double>(), It.IsAny<double>()))
                    .ReturnsAsync(new CurrentWeather
                    {
                        Success = true,
                        Temperature = 15,
                        WindSpeed = 3,
                        CurrentWeatherType = "Rain"
                    });

            var service = new WeatherService(mockRepo.Object);

            for (int i = 0; i < 4; i++)
            {
                var result = await service.GetCurrentWeatherCondition(1.1, 2.2);
                Assert.IsTrue(result.Success);
            }

            var fifth = await service.GetCurrentWeatherCondition(1.1, 2.2);
            Assert.IsFalse(fifth.Success);
            Assert.AreEqual(503, fifth.StatusCode);
            Assert.AreEqual("Servie Unavailable", fifth.error);
        }


    }
}