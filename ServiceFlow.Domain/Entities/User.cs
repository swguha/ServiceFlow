using System.ComponentModel.DataAnnotations;

namespace ServiceFlow.Domain.Entities;

public class User
{
    [Key]
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "Customer";

    // Refresh Token Properties
    public string? RefreshToken { get; set; }
    public DateTime? RefreshTokenExpiryTime { get; set; }

    [Timestamp]
    public uint Version { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}