using Microsoft.EntityFrameworkCore;
using CarDealershipApi.Data;
using CarDealershipApi.Models;

namespace CarDealershipApi.Services;

public class CarService : ICarService
{
    private readonly AppDbContext _context;

    public CarService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Car>> GetAllCarsAsync()
    {
        return await _context.Cars
            .Include(c => c.Brand)
            .Include(c => c.Sales)
            .ToListAsync();
    }

    public async Task<List<Car>> GetCarsByBrandAsync(int brandId)
    {
        return await _context.Cars
            .Include(c => c.Brand)
            .Where(c => c.BrandId == brandId)
            .ToListAsync();
    }

    public async Task<Car?> GetCarByIdAsync(int id)
    {
        return await _context.Cars
            .Include(c => c.Brand)
            .Include(c => c.Sales)
            .FirstOrDefaultAsync(c => c.Id == id);
    }
}