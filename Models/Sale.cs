using System.ComponentModel.DataAnnotations;

namespace CarDealershipApi.Models;

public class Sale
{
    [Key]
    public int Id { get; set; }

    public DateTime SaleDate { get; set; }

    public int CarId { get; set; }
    public Car? Car { get; set; }

    public decimal Discount { get; set; }

    public string? CustomerName { get; set; }
}