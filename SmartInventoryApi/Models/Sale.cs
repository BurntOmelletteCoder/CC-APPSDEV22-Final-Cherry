using System.ComponentModel.DataAnnotations;

namespace SmartInventoryApi.Models;

public class Sale
{
    public int Id { get; set; }

    public int ProductId { get; set; }

    public Product Product { get; set; } = null!;

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }

    public decimal TotalPrice { get; set; }

    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
}