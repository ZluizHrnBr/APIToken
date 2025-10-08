using System;
using System.Collections.Generic;
using System.Linq;

using System.Security.Claims;
using System.Threading.Tasks;
using APIWebApplication.Models;
using APIWebApplication.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;



namespace APIWebApplication.Controllers
{
    [ApiController]
    [Route("api/WeatherForeCast")]
    public class WeatherForecastController : ControllerBase
    {
        private static readonly string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        private readonly  TokenService _tokenService;
        
        public WeatherForecastController()
        {
           _tokenService = new TokenService();
        }

        [HttpGet]
        public IEnumerable<WeatherForecast> Get()
        {
            var rng = new Random();
            return Enumerable.Range(1, 5).Select(index => new WeatherForecast
            {
                Date = DateTime.Now.AddDays(index),
                TemperatureC = rng.Next(-20, 55),
                Summary = Summaries[rng.Next(Summaries.Length)]
            })
            .ToArray();
        }

        [HttpGet("/Token")]
        public ActionResult GerarToken()
        {
            string user = _tokenService.Create(new User(
                1,
                "balta.io@gmail.com",
                "André Baltieri",
                "xyzz",
                new List<string>()
                {
                    "student",
                    "premium"
                }));
            return Ok(user);
        }
    }
}
