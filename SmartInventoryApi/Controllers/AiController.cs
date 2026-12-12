using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartInventoryApi.Data;
using SmartInventoryApi.Services;
using SmartInventoryApi.Models;
using System.Text.Json;

namespace SmartInventoryApi.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize(Roles = "Manager,Staff")]
public class AiController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly AiService _aiService;

    public AiController(AppDbContext context, AiService aiService)
    {
        _context = context;
        _aiService = aiService;
    }

    // Generate reorder recommendations
    [HttpGet("recommendations")]
    public async Task<IActionResult> GetRecommendations()
    {
        var products = await _context.Products
            .ToListAsync();

        var sales = await _context.Sales
            .ToListAsync();

        var prompt = "Analyze the following inventory and sales history.\n";

        foreach (var product in products)
        {
            var totalSold = sales
                .Where(s => s.ProductId == product.Id)
                .Sum(s => s.Quantity);

            prompt += $"Product: {product.Name}, " +
                $"Current stock: {product.Quantity}, " +
                $"Reorder level: {product.ReorderLevel}, " +
                $"Total sold: {totalSold}\n";
        }

        prompt += "Identify low-stock products, suggest reorder quantities, and explain why.";

        try
        {
            var recommendation =
                await _aiService.GetRecommendation(prompt);

            return Ok(new
            {
                recommendation
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, new
            {
                message = "AI unavailable or rate limited. Try again later."
            });
        }
        catch (InvalidOperationException)
        {
            return StatusCode(503, new
            {
                message = "AI service is not configured correctly."
            });
        }
    }
    [HttpPost("draft/{productId}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> CreateDraft(int productId)
    {
        var product = await _context.Products.FindAsync(productId);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        if (product.Quantity >= product.ReorderLevel)
        {
            return BadRequest("Product does not need reordering.");
        }

        var totalSold = await _context.Sales
            .Where(s => s.ProductId == productId)
            .SumAsync(s => s.Quantity);

        var prompt = $"Product: {product.Name}, " +
            $"Current stock: {product.Quantity}, " +
            $"Reorder level: {product.ReorderLevel}, " +
            $"Total sold: {totalSold}. " +
            "Recommend a reorder quantity. " +
            "Return only a positive whole number.";

        try
        {
            var recommendation =
                await _aiService.GetRecommendation(prompt);

            if (!int.TryParse(recommendation.Trim(), out int quantity)
                || quantity <= 0
                || quantity > 100000
                || quantity > int.MaxValue - product.Quantity)
            {
                return BadRequest("Invalid AI reorder quantity.");
            }

            var order = new PurchaseOrder
            {
                ProductId = productId,
                Quantity = quantity,
                AiRecommendation = recommendation,
                Status = "Pending"
            };

            _context.PurchaseOrders.Add(order);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                message = "AI purchase order draft created.",
                order.Id,
                order.ProductId,
                order.Quantity,
                order.Status
            });
        }
        catch (HttpRequestException)
        {
            return StatusCode(503, "AI service unavailable.");
        }
        catch (InvalidOperationException)
        {
            return StatusCode(503, "AI service configuration error.");
        }
    }
    
}