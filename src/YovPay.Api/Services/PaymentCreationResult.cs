using YovPay.Api.DTOs;

namespace YovPay.Api.Services;

public class PaymentCreationResult
{
    public PaymentResponse Response { get; set; } = new();
    public bool IsNew { get; set; }
}