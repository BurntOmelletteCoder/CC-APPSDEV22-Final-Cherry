using System.ComponentModel.DataAnnotations;

namespace SmartInventoryApi.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = "";

    [Required]
    [EmailAddress]
    public string Email { get; set; } = "";

    [Required]
    public string PasswordHash { get; set; } = "";

    public string Role { get; set; } = "Staff";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}