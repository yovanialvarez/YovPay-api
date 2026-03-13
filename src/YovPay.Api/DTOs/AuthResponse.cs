namespace YovPay.Api.DTOs;

public class AuthResponse
{
    public string Token { get; set; } = string.Empty;
    public string ExpiresAt { get; set; } = string.Empty;
}