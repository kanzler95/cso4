using CarDealershipApi.Models;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;

namespace CarDealershipApi.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Brand> Brands { get; set; }
    public DbSet<Car> Cars { get; set; }
    public DbSet<Sale> Sales { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // VIN должен быть уникальным
        modelBuilder.Entity<Car>()
            .HasIndex(c => c.VIN)
            .IsUnique();

        // Уникальность названия марки
        modelBuilder.Entity<Brand>()
            .HasIndex(b => b.Name)
            .IsUnique();

        modelBuilder.Entity<Brand>().HasData(
            new Brand { Id = 1, Name = "Toyota", Country = "Japan" },
            new Brand { Id = 2, Name = "BMW", Country = "Germany" },
            new Brand { Id = 3, Name = "Tesla", Country = "USA" }
        );

        modelBuilder.Entity<Car>().HasData(
            new Car { Id = 1, Model = "Camry", VIN = "JT2BG22KXK1234567", Year = 2020, Price = 25000, BrandId = 1 },
            new Car { Id = 2, Model = "X5", VIN = "5UXCR6C07L9A12345", Year = 2022, Price = 60000, BrandId = 2 },
            new Car { Id = 3, Model = "Model 3", VIN = "5YJ3E1EA7KF123456", Year = 2023, Price = 45000, BrandId = 3 },
            new Car { Id = 4, Model = "Corolla", VIN = "JTDBR32E40J123456", Year = 2019, Price = 18000, BrandId = 1 }
        );

        modelBuilder.Entity<Sale>().HasData(
            new Sale { Id = 1, CarId = 1, SaleDate = new DateTime(2024, 5, 10), Discount = 5, CustomerName = "Иван Петров" },
            new Sale { Id = 2, CarId = 3, SaleDate = new DateTime(2024, 5, 15), Discount = 10, CustomerName = "Мария Сидорова" }
        );
    }
}