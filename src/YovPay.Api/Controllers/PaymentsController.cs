using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using YovPay.Api.DTOs;
using YovPay.Api.Services;

namespace YovPay.Api.Controllers;

[Authorize]
[ApiController]
[Route("payments")]
public class PaymentsController : ControllerBase
{
    private readonly PaymentService _paymentService;

    public PaymentsController(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost]
    public IActionResult CreatePayment([FromBody] PaymentRequest request)
    {
        try
        {
            var result = _paymentService.CreatePayment(request);
            var statusCode = result.IsNew ? 201 : 200;
            return StatusCode(statusCode, result.Response);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = new { code = "INVALID_REQUEST", message = ex.Message } });
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetPayment(Guid id)
    {
        var payment = _paymentService.GetPayment(id);
        if (payment == null)
        {
            return NotFound(new { error = new { code = "PAYMENT_NOT_FOUND", message = "Pago no encontrado." } });
        }
        return Ok(payment);
    }

    [HttpGet]
    public IActionResult GetPayments([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1 || pageSize > 100)
        {
            return BadRequest(new { error = new { code = "INVALID_REQUEST", message = "Parámetros de paginación inválidos." } });
        }

        var payments = _paymentService.GetPayments(page, pageSize);
        return Ok(payments);
    }

    [HttpPost("{id}/refund")]
    public IActionResult RefundPayment(Guid id)
    {
        var success = _paymentService.RefundPayment(id);
        if (!success)
        {
            return UnprocessableEntity(new { error = new { code = "PAYMENT_NOT_REFUNDABLE", message = "El pago no puede reembolsarse." } });
        }
        return Ok(new { message = "Reembolso procesado exitosamente." });
    }
}