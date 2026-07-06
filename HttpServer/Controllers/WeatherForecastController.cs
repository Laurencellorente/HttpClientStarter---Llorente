using HttpServer;
using Microsoft.AspNetCore.Mvc;

namespace HttpServer.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class WeatherForecastController : ControllerBase
    {
        private readonly ILogger<WeatherForecastController> _logger;

        public WeatherForecastController(ILogger<WeatherForecastController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var forecast = new WeatherForecast
            {
                Date = DateOnly.FromDateTime(DateTime.Now),
                TemperatureC = 30,
                Summary = "Sunny"
            };

            return Ok(forecast);
        }

        [HttpPost]
        public IActionResult Post([FromBody] WeatherForecast forecast)
        {
            return Ok(new
            {
                Message = "POST Successful",
                Data = forecast
            });
        }

        [HttpPut]
        public IActionResult Put([FromBody] WeatherForecast forecast)
        {
            return Ok(new
            {
                Message = "PUT Successful",
                Data = forecast
            });
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] WeatherForecast forecast)
        {
            return Ok(new
            {
                Message = "DELETE Successful",
                Data = forecast
            });
        }
    }
}