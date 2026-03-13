using Microsoft.EntityFrameworkCore;
using YovPay.Api.Models;
using BCrypt.Net;

namespace YovPay.Api.Data;

public class YovPayContext : DbContext
{
    public YovPayContext(DbContextOptions<YovPayContext> options) : base(options) { }

    public DbSet<Payment> Payments { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Configuraciones adicionales si es necesario
        modelBuilder.Entity<Payment>()
            .HasIndex(p => p.IdempotencyKey)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();

        // Seed data
        modelBuilder.Entity<User>().HasData(
            new User
            {
                Id = Guid.NewGuid(),
                Username = "admin",
                Password = BCrypt.Net.BCrypt.HashPassword("admin123"),
                Role = UserRole.Admin
            },
            new User
            {
                Id = Guid.NewGuid(),
                Username = "merchant1",
                Password = BCrypt.Net.BCrypt.HashPassword("secret123"),
                Role = UserRole.Merchant
            }
        );
    }
}