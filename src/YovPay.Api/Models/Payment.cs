using System.ComponentModel.DataAnnotations;

namespace YovPay.Api.Models;

public enum PaymentStatus
{
    Pending,
    Approved,
    Declined,
    Refunded
}

public class Payment
{
    public Guid Id { get; set; }
    public string IdempotencyKey { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Currency { get; set; } = string.Empty;
    public PaymentStatus Status { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}