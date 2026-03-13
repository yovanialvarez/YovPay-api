using Microsoft.AspNetCore.Mvc;
using YovPay.Api.DTOs;
using YovPay.Api.Services;

namespace YovPay.Api.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("token")]
    public IActionResult Token([FromBody] AuthRequest request)
    {
        var response = _authService.Authenticate(request);
        if (response == null)
        {
            return Unauthorized(new { error = new { code = "UNAUTHORIZED", message = "Credenciales inválidas" } });
        }

        return Ok(response);
    }
}