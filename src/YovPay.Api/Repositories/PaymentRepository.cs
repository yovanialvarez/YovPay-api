using YovPay.Api.Data;
using YovPay.Api.Models;

namespace YovPay.Api.Repositories;

public class PaymentRepository
{
    private readonly YovPayContext _context;

    public PaymentRepository(YovPayContext context)
    {
        _context = context;
    }

    public Payment? GetById(Guid id)
    {
        return _context.Payments.Find(id);
    }

    public Payment? GetByIdempotencyKey(string key)
    {
        return _context.Payments.FirstOrDefault(p => p.IdempotencyKey == key);
    }

    public IEnumerable<Payment> GetAll(int page = 1, int pageSize = 10)
    {
        return _context.Payments
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();
    }

    public void Add(Payment payment)
    {
        _context.Payments.Add(payment);
        _context.SaveChanges();
    }

    public void Update(Payment payment)
    {
        _context.Payments.Update(payment);
        _context.SaveChanges();
    }
}