using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SmartInventoryApi.Data;
using SmartInventoryApi.Models;

namespace SmartInventoryApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize(Roles = "Manager")]
public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    // Display registered users
    [HttpGet]
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.Set<User>()
            .Select(u => new
            {
                u.Id,
                u.FullName,
                u.Email,
                u.Role
            })
            .ToListAsync();

        return Ok(users);
    }

    // Promote staff to manager
    [HttpPut("{id}/promote")]
    public async Task<IActionResult> PromoteUser(int id)
    {
        var user = await _context.Set<User>().FindAsync(id);

        if (user == null)
        {
            return NotFound("User not found.");
        }

        if (user.Role != "Staff")
        {
            return BadRequest("Only Staff can be promoted.");
        }

        user.Role = "Manager";

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User promoted to Manager."
        });
    }
}