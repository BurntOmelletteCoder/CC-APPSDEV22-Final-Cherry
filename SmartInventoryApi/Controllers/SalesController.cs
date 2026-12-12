using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartInventoryApi.Data;
using SmartInventoryApi.DTOs;
using SmartInventoryApi.Models;

namespace SmartInventoryApi.Controllers;

[ApiController]
[Route("api/sales")]
[Authorize(Roles = "Manager,Staff")]
public class SalesController : ControllerBase
{
    private readonly AppDbContext _context;

    public SalesController(AppDbContext context)
    {
        _context = context;
    }

    // Display sales history
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var sales = await _context.Sales
            .OrderByDescending(s => s.SaleDate)
            .Select(s => new
            {
                s.Id,
                s.ProductId,
                ProductName = s.Product.Name,
                s.Quantity,
                s.TotalPrice,
                s.SaleDate
            })
            .ToListAsync();

        return Ok(sales);
    }

    // Record a sale
    [HttpPost]
    public async Task<IActionResult> Create(SaleDto dto)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var product = await _context.Products
            .FindAsync(dto.ProductId);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        if (product.Quantity < dto.Quantity)
        {
            return BadRequest("Insufficient stock.");
        }

        var sale = new Sale
        {
            ProductId = product.Id,
            Quantity = dto.Quantity,
            TotalPrice = product.Price * dto.Quantity,
            SaleDate = DateTime.UtcNow
        };

        // Deduct inventory stock
        product.Quantity -= dto.Quantity;

        _context.Sales.Add(sale);

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return Ok(new
        {
            message = "Sale recorded successfully.",
            sale.Id,
            sale.ProductId,
            sale.Quantity,
            sale.TotalPrice,
            remainingStock = product.Quantity
        });
    }
}