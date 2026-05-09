using Microsoft.EntityFrameworkCore;
using CarDealershipApi.Data;
using CarDealershipApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.WriteIndented = true;
    options.SerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.Preserve;
});

// Подключение к БД
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

builder.Services.AddScoped<ICarService, CarService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}


// 1. Все автомобили
app.MapGet("/api/cars", async (ICarService carService, int? brandId) =>
{
    var cars = brandId.HasValue
        ? await carService.GetCarsByBrandAsync(brandId.Value)
        : await carService.GetAllCarsAsync();
    return Results.Ok(cars);
});


// 2. Все бренды (с их автомобилями)
app.MapGet("/api/brands", async (AppDbContext db) =>
{
    var brands = await db.Brands.Include(b => b.Cars).ToListAsync();
    return Results.Ok(brands);
});

// 3. Все продажи (с автомобилями)
app.MapGet("/api/sales", async (AppDbContext db) =>
{
    var sales = await db.Sales.Include(s => s.Car).ThenInclude(c => c!.Brand).ToListAsync();
    return Results.Ok(sales);
});

// 4. Конфигурация
app.MapGet("/api/config", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        AppName = config["AppSettings:AppName"],
        Version = config["AppSettings:Version"],
        MaxItems = config.GetValue<int>("AppSettings:MaxItems")
    });
});

app.MapGet("/", () => "Use /api/cars, /api/brands, /api/sales");

app.Run();