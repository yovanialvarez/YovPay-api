using YovPay.Api.DTOs;
using YovPay.Api.Models;
using YovPay.Api.Repositories;

namespace YovPay.Api.Services;

public class PaymentService
{
    private readonly PaymentRepository _repository;

    public PaymentService(PaymentRepository repository)
    {
        _repository = repository;
    }

    public PaymentCreationResult CreatePayment(PaymentRequest request)
    {
        // Validar monto
        if (request.Amount <= 0)
        {
            throw new ArgumentException("El monto debe ser mayor a 0.", nameof(request.Amount));
        }

        // Validar moneda
        if (string.IsNullOrEmpty(request.Currency) || request.Currency.Length != 3 || !request.Currency.All(char.IsUpper))
        {
            throw new ArgumentException("La moneda debe ser un código ISO 4217 válido de 3 letras mayúsculas.", nameof(request.Currency));
        }

        // Verificar idempotencia
        var existing = _repository.GetByIdempotencyKey(request.IdempotencyKey);
        if (existing != null)
        {
            return new PaymentCreationResult
            {
                Response = new PaymentResponse
                {
                    Id = existing.Id,
                    Status = existing.Status.ToString(),
                    Amount = existing.Amount,
                    Currency = existing.Currency,
                    CreatedAt = existing.CreatedAt.ToString("O")
                },
                IsNew = false
            };
        }

        // Simular aprobación: 90% Approved, 10% Declined
        var status = Random.Shared.Next(100) < 90 ? PaymentStatus.Approved : PaymentStatus.Declined;

        var payment = new Payment
        {
            Id = Guid.NewGuid(),
            IdempotencyKey = request.IdempotencyKey,
            Amount = request.Amount,
            Currency = request.Currency,
            Status = status,
            Description = request.Description,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _repository.Add(payment);

        return new PaymentCreationResult
        {
            Response = new PaymentResponse
            {
                Id = payment.Id,
                Status = payment.Status.ToString(),
                Amount = payment.Amount,
                Currency = payment.Currency,
                CreatedAt = payment.CreatedAt.ToString("O")
            },
            IsNew = true
        };
    }

    public PaymentResponse? GetPayment(Guid id)
    {
        var payment = _repository.GetById(id);
        if (payment == null) return null;

        return new PaymentResponse
        {
            Id = payment.Id,
            Status = payment.Status.ToString(),
            Amount = payment.Amount,
            Currency = payment.Currency,
            CreatedAt = payment.CreatedAt.ToString("O")
        };
    }

    public IEnumerable<PaymentResponse> GetPayments(int page = 1, int pageSize = 10)
    {
        return _repository.GetAll(page, pageSize).Select(p => new PaymentResponse
        {
            Id = p.Id,
            Status = p.Status.ToString(),
            Amount = p.Amount,
            Currency = p.Currency,
            CreatedAt = p.CreatedAt.ToString("O")
        });
    }

    public bool RefundPayment(Guid id)
    {
        var payment = _repository.GetById(id);
        if (payment == null || payment.Status != PaymentStatus.Approved)
        {
            return false;
        }

        payment.Status = PaymentStatus.Refunded;
        payment.UpdatedAt = DateTime.UtcNow;
        _repository.Update(payment);
        return true;
    }
}