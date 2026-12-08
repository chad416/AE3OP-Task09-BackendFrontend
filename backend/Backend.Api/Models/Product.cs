using System.ComponentModel.DataAnnotations;

namespace Backend.Api.Models;

public sealed class Product
{
    public int ProductID { get; set; }
    [Required, MaxLength(200)] public string ProductName { get; set; } = string.Empty;
    [Required, MaxLength(255)] public string Category { get; set; } = string.Empty;
    [Range(0, double.MaxValue)] public decimal UnitPrice { get; set; }
    [Range(0, int.MaxValue)] public int UnitsInStock { get; set; }
    public bool Discontinued { get; set; }
}
