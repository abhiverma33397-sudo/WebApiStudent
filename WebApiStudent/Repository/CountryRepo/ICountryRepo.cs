using System.Diagnostics.Metrics;
using WebApiStudent.Models;

namespace WebApiStudent.Repository.CountryRepo
{
    public interface ICountryRepo
    {
        public List<Country> GetAllCountries();

        public Country GetCountryById(int id);

        public Country UpdateCountry(Country country);
        public void PostCountry(Country country);
        public void DeleteCountry(int id);

    }
}
