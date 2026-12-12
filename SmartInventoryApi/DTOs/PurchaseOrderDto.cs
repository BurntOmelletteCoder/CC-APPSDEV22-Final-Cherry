using System.ComponentModel.DataAnnotations;

namespace SmartInventoryApi.DTOs;

public class PurchaseOrderDto
{
    [Range(1, int.MaxValue)]
    public int ProductId { get; set; }

    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}