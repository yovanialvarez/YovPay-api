using System.ComponentModel.DataAnnotations;

namespace YovPay.Api.Models;

public enum UserRole
{
    Admin,
    Merchant
}

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty; // Hashed
    public UserRole Role { get; set; }
}