namespace YovPay.Api.DTOs;

public class PaymentResponse
{
    public Guid Id { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
}