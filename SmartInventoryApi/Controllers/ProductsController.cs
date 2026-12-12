using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartInventoryApi.Data;
using SmartInventoryApi.DTOs;
using SmartInventoryApi.Models;

namespace SmartInventoryApi.Controllers;

[ApiController]
[Route("api/products")]
[Authorize]
public class ProductsController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public ProductsController(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    // Display all products
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var products = await _context.Products.ToListAsync();

        return Ok(_mapper.Map<List<ProductDto>>(products));
    }

    // Find a product
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        return Ok(_mapper.Map<ProductDto>(product));
    }

    // Add a product
    [HttpPost]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Create(ProductDto dto)
    {
        var product = _mapper.Map<Product>(dto);

        _context.Products.Add(product);

        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById),
            new { id = product.Id },
            _mapper.Map<ProductDto>(product));
    }

    // Update a product
    [HttpPut("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Update(int id, ProductDto dto)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        _mapper.Map(dto, product);

        await _context.SaveChangesAsync();

        return Ok(_mapper.Map<ProductDto>(product));
    }

    // Delete a product
    [HttpDelete("{id}")]
    [Authorize(Roles = "Manager")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _context.Products.FindAsync(id);

        if (product == null)
        {
            return NotFound("Product not found.");
        }

        if (await _context.Sales.AnyAsync(s => s.ProductId == id)
            || await _context.PurchaseOrders.AnyAsync(p => p.ProductId == id))
        {
            return Conflict("Product has existing transaction records.");
        }

        _context.Products.Remove(product);

        await _context.SaveChangesAsync();

        return Ok(new { message = "Product deleted successfully." });
    }
}
