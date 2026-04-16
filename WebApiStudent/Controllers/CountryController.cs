using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApiStudent.Data;

using WebApiStudent.Models;
using WebApiStudent.Repository.CountryRepo;

namespace WebApiStudent.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CountryController : ControllerBase
    {

        private readonly ICountryRepo _counteryRepo;

        public CountryController(ICountryRepo counteryRepo)
        {
            _counteryRepo = counteryRepo;
        }
        [HttpGet]
        public List<Country> GetAllCountries()
        {
            return _counteryRepo.GetAllCountries();
        }

        [HttpGet("{id}")]
        public Country GetCountryById(int id)
        {
            return _counteryRepo.GetCountryById(id);
        }

        [HttpPost]

        public void PostCountry(Country country)
        {
            _counteryRepo.PostCountry(country);
        }
        [HttpPut]

        public Country UpdateCountry(Country country)
        {
            return _counteryRepo.UpdateCountry(country);
        }
        [HttpDelete]

        public void DeleteCountry(int id)
        {
            _counteryRepo.DeleteCountry(id);


        }


    }
}
