using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using WebApiStudent.Data;
using WebApiStudent.Models;

namespace WebApiStudent.Repository.CountryRepo
{
    public class CountryRepo : ICountryRepo
    {
        private readonly DataContext _context;

        public CountryRepo(DataContext context)
        {
            _context = context;
        }

        public List<Country> GetAllCountries()
        {
            return _context.Countries.ToList();
        }
        public Country GetCountryById(int id)
        {
            return _context.Countries.FirstOrDefault(c => c.Id == id);
        }

        public void PostCountry(Country country)
        {
            _context.Countries.Add(country);
            _context.SaveChanges();
        }
        public Country UpdateCountry(Country country)
        {
            var existingCountry = _context.Countries.FirstOrDefault(c => c.Id == country.Id);

            if (existingCountry == null)
            {
                return null;
            }

            existingCountry.Name = country.Name;
            existingCountry.Code = country.Code;
            _context.SaveChanges();

            return existingCountry;
        }

      

        public void DeleteCountry(int id)
        {
            var country = _context.Countries.Find(id);
            if (country != null)
            {
                _context.Countries.Remove(country);
                _context.SaveChanges();
            }
        }


    }
}
