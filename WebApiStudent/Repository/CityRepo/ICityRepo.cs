using WebApiStudent.Models;

public interface ICityRepo
{
    public List<City> GetAllCities();
    public City GetCityById(int id);
    public City PostCity(City city);
    public City PutCity(int id, City city);
    public void DeleteCity(int id);
}