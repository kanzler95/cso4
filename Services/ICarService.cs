using CarDealershipApi.Models;

namespace CarDealershipApi.Services;

public interface ICarService
{
    Task<List<Car>> GetAllCarsAsync();
    Task<List<Car>> GetCarsByBrandAsync(int brandId);
    Task<Car?> GetCarByIdAsync(int id);
}