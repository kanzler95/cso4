using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CarDealershipApi.Models;

public class Car
{
    [Key]
    public int Id { get; set; }

    [Required]
    public string Model { get; set; } = string.Empty;

    [Required]
    public string VIN { get; set; } = string.Empty;  // уникальный идентификатор

    public int Year { get; set; }

    [Column(TypeName = "decimal(18,2)")]
    public decimal Price { get; set; }

    public int BrandId { get; set; }
    public Brand? Brand { get; set; }

    public ICollection<Sale> Sales { get; set; } = new List<Sale>();
}