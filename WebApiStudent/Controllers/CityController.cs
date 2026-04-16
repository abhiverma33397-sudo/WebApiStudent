using Microsoft.AspNetCore.Mvc;
using WebApiStudent.Models;
using WebApiStudent.Repository.CityRepo;

namespace WebApiStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityRepo _cityRepo;

        public CityController(ICityRepo cityRepo)
        {
            _cityRepo = cityRepo;
        }

        [HttpGet]
        public IActionResult GetAllCities()
        {
            var cities = _cityRepo.GetAllCities();
            return Ok(cities);
        }

        [HttpGet("{id}")]
        public IActionResult GetCityById(int id)
        {
            var city = _cityRepo.GetCityById(id);
            if (city == null)
                return NotFound(new { message = "City not found" });

            return Ok(city);
        }

        [HttpPost]
        public IActionResult PostCity([FromBody] City city)
        {
            if (city == null)
                return BadRequest(new { message = "Invalid city data" });

            var createdCity = _cityRepo.PostCity(city);
            return Ok(createdCity);   
        }

        [HttpPut("{id}")]
        public IActionResult PutCity(int id, [FromBody] City city)
        {
            if (city == null)
                return BadRequest(new { message = "Invalid city data" });

            var updatedCity = _cityRepo.PutCity(id, city);
            if (updatedCity == null)
                return NotFound(new { message = $"City with ID {id} not found" });

            return Ok(updatedCity);
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteCity(int id)
        {
            var city = _cityRepo.GetCityById(id);
            if (city == null)
                return NotFound(new { message = "City not found" });

            _cityRepo.DeleteCity(id);
            return Ok(new { message = "City deleted successfully" });
        }
    }
}