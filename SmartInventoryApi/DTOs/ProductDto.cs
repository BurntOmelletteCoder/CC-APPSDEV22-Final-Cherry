using System.ComponentModel.DataAnnotations;

namespace SmartInventoryApi.DTOs;

public class ProductDto
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = "";

    [Required]
    public string Category { get; set; } = "";

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(0.01, 1000000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; } = 10;
}