using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartInventoryApi.Data;
using SmartInventoryApi.DTOs;
using SmartInventoryApi.Models;

namespace SmartInventoryApi.Controllers;

[ApiController]
[Route("api/purchaseorders")]
[Authorize(Roles = "Manager,Staff")]
public class PurchaseOrdersController : ControllerBase
{
    private readonly AppDbContext _context;

    public PurchaseOrdersController(AppDbContext context)
    {
        _context = context;
    }

    // Display purchase orders
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var orders = await _context.PurchaseOrders
            .OrderByDescending(p => p.CreatedAt)
            .Select(p => new
            {
                p.Id,
                p.ProductId,
                ProductName = p.Product.Name,
                p.Quantity,
                p.AiRecommendation,
                p.Status,
                p.CreatedAt,
                p.ApprovedAt
            })
            .ToListAsync();

        return Ok(orders);
    }

    // Create purchase order
    [HttpPost]
    public async Task<IActionResult> Create(PurchaseOrderDto dto)
    {
        var product = await _context.Products
            .FindAsync(dto.ProductId);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        var order = new PurchaseOrder
        {
            ProductId = dto.ProductId,
            Quantity = dto.Quantity,
            Status = "Pending"
        };

        _context.PurchaseOrders.Add(order);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Purchase order created.",
            order.Id,
            order.Status
        });
    }

    // Approve purchase order
    [HttpPut("{id}/approve")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Approve(int id)
    {
        var order = await _context.PurchaseOrders.FindAsync(id);

        if (order == null)
        {
            return NotFound("Order not found.");
        }

        if (order.Status != "Pending")
        {
            return BadRequest("Order is not pending.");
        }

        order.Status = "Approved";
        order.ApprovedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Purchase order approved."
        });
    }

    // Reject purchase order
    [HttpPut("{id}/reject")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Reject(int id)
    {
        var order = await _context.PurchaseOrders.FindAsync(id);

        if (order == null)
        {
            return NotFound("Order not found.");
        }

        if (order.Status != "Pending")
        {
            return BadRequest("Order is not pending.");
        }

        order.Status = "Rejected";

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Purchase order rejected."
        });
    }

    // Receive inventory
    [HttpPut("{id}/receive")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Receive(int id)
    {
        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var order = await _context.PurchaseOrders
            .Include(p => p.Product)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (order == null)
        {
            return NotFound("Order not found.");
        }

        if (order.Status != "Approved")
        {
            return BadRequest("Order must be approved first.");
        }

        if (order.Quantity > int.MaxValue - order.Product.Quantity)
        {
            return BadRequest("Stock quantity is too large.");
        }

        order.Product.Quantity += order.Quantity;
        order.Status = "Received";

        await _context.SaveChangesAsync();

        await transaction.CommitAsync();

        return Ok(new
        {
            message = "Inventory received successfully.",
            newStock = order.Product.Quantity
        });
    }
}