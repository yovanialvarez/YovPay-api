using BCrypt.Net;
using YovPay.Api.Data;
using YovPay.Api.DTOs;
using YovPay.Api.Models;

namespace YovPay.Api.Services;

public class AuthService
{
    private readonly YovPayContext _context;
    private readonly JwtService _jwtService;

    public AuthService(YovPayContext context, JwtService jwtService)
    {
        _context = context;
        _jwtService = jwtService;
    }

    public AuthResponse? Authenticate(AuthRequest request)
    {
        var user = _context.Users.FirstOrDefault(u => u.Username == request.Username);
        if (user == null || !BCrypt.Net.BCrypt.Verify(request.Password, user.Password))
        {
            return null;
        }

        var token = _jwtService.GenerateToken(user);
        return new AuthResponse
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddHours(1).ToString("O")
        };
    }
}