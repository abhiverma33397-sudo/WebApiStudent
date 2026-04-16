using Microsoft.EntityFrameworkCore;
using WebApiStudent.Data;
using WebApiStudent.Models;

namespace WebApiStudent.Repository.CityRepo
{
    public class CityRepo : ICityRepo
    {
        private readonly DataContext _context;

        public CityRepo(DataContext context)
        {
            _context = context;
        }

        public List<City> GetAllCities()
        {
            return _context.Cities.Include(s => s.State).ThenInclude(s=>s.Country).ToList();
        }

        public City GetCityById(int id)
        {
            return _context.Cities
         .Include(c => c.State)
         .ThenInclude(s => s.Country)
         .FirstOrDefault(c => c.Id == id);
        }

        public City PostCity(City city)
        {
            _context.Cities.Add(city);
            _context.SaveChanges();

            return _context.Cities
                .Include(c => c.State)
                .ThenInclude(s => s.Country)
                .FirstOrDefault(c => c.Id == city.Id);
        }

        public City PutCity(int id, City city)
        {
            var existingCity = _context.Cities.FirstOrDefault(c => c.Id == id);
            if (existingCity == null)
                return null;

            existingCity.Name = city.Name;
            existingCity.PinCode = city.PinCode;
            existingCity.StateId = city.StateId;

            _context.SaveChanges();

            return _context.Cities
                .Include(c => c.State)
                .ThenInclude(s => s.Country)
                .FirstOrDefault(c => c.Id == id);
        }

        public void DeleteCity(int id)
        {
            var city = _context.Cities.Find(id);
            if (city != null)
            {
                _context.Cities.Remove(city);
                _context.SaveChanges();
            }
        }
    }
}