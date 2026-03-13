using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;
using YovPay.Api.Data;
using YovPay.Api.DTOs;
using YovPay.Api.Models;
using BCrypt.Net;

namespace YovPay.Tests;

public class PaymentsControllerTests : IClassFixture<WebApplicationFactory<YovPay.Api.Program>>
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<YovPay.Api.Program> _factory;

    public PaymentsControllerTests(WebApplicationFactory<YovPay.Api.Program> factory)
    {
        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureServices(services =>
            {
                var descriptor = services.SingleOrDefault(d => d.ServiceType == typeof(DbContextOptions<YovPayContext>));
                if (descriptor != null)
                {
                    services.Remove(descriptor);
                }

                services.AddDbContext<YovPayContext>(options =>
                {
                    options.UseInMemoryDatabase("TestDbPayments");
                });
            });
        });

        _client = _factory.CreateClient();

        // Seed test data
        using var scope = _factory.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<YovPayContext>();
        context.Database.EnsureCreated();
        if (!context.Users.Any())
        {
            context.Users.AddRange(
                new User { Id = Guid.NewGuid(), Username = "merchant1", Password = BCrypt.Net.BCrypt.HashPassword("secret123"), Role = UserRole.Merchant },
                new User { Id = Guid.NewGuid(), Username = "admin", Password = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = UserRole.Admin }
            );
            context.SaveChanges();
        }
    }

    private async Task<string> GetAuthToken()
    {
        var loginRequest = new AuthRequest { Username = "merchant1", Password = "secret123" };
        var response = await _client.PostAsJsonAsync("/auth/token", loginRequest);
        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        return authResponse!.Token;
    }

    [Fact]
    public async Task CreatePayment_WithValidData_Returns201()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var request = new PaymentRequest
        {
            IdempotencyKey = Guid.NewGuid().ToString(),
            Amount = 100.00m,
            Currency = "USD",
            Description = "Test payment"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var paymentResponse = await response.Content.ReadFromJsonAsync<PaymentResponse>();
        paymentResponse.Should().NotBeNull();
        paymentResponse.Amount.Should().Be(100.00m);
        paymentResponse.Currency.Should().Be("USD");
        paymentResponse.Status.Should().BeOneOf("Approved", "Declined");
    }

    [Fact]
    public async Task CreatePayment_WithDuplicateIdempotencyKey_Returns200()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var idempotencyKey = Guid.NewGuid().ToString();
        var request = new PaymentRequest
        {
            IdempotencyKey = idempotencyKey,
            Amount = 50.00m,
            Currency = "EUR"
        };

        // Act - First request
        var response1 = await _client.PostAsJsonAsync("/payments", request);
        response1.StatusCode.Should().Be(HttpStatusCode.Created);

        // Act - Second request with same key
        var response2 = await _client.PostAsJsonAsync("/payments", request);

        // Assert
        response2.StatusCode.Should().Be(HttpStatusCode.OK);

        var payment1 = await response1.Content.ReadFromJsonAsync<PaymentResponse>();
        var payment2 = await response2.Content.ReadFromJsonAsync<PaymentResponse>();
        payment1.Id.Should().Be(payment2.Id);
    }

    [Fact]
    public async Task CreatePayment_WithNegativeAmount_Returns400()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var request = new PaymentRequest
        {
            IdempotencyKey = Guid.NewGuid().ToString(),
            Amount = -10.00m,
            Currency = "USD"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task CreatePayment_WithInvalidCurrency_Returns400()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var request = new PaymentRequest
        {
            IdempotencyKey = Guid.NewGuid().ToString(),
            Amount = 100.00m,
            Currency = "invalid"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetPayment_WithValidId_Returns200()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        var createRequest = new PaymentRequest
        {
            IdempotencyKey = Guid.NewGuid().ToString(),
            Amount = 75.00m,
            Currency = "GBP"
        };
        var createResponse = await _client.PostAsJsonAsync("/payments", createRequest);
        var createdPayment = await createResponse.Content.ReadFromJsonAsync<PaymentResponse>();

        // Act
        var getResponse = await _client.GetAsync($"/payments/{createdPayment.Id}");

        // Assert
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        var payment = await getResponse.Content.ReadFromJsonAsync<PaymentResponse>();
        payment.Id.Should().Be(createdPayment.Id);
        payment.Amount.Should().Be(75.00m);
    }

    [Fact]
    public async Task GetPayment_WithInvalidId_Returns404()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync($"/payments/{Guid.NewGuid()}");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetPayments_Returns200()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Act
        var response = await _client.GetAsync("/payments?page=1&pageSize=10");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task RefundPayment_WithApprovedPayment_Returns200()
    {
        // Arrange
        var token = await GetAuthToken();
        _client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // Create a payment (assuming it gets approved)
        var createRequest = new PaymentRequest
        {
            IdempotencyKey = Guid.NewGuid().ToString(),
            Amount = 200.00m,
            Currency = "USD"
        };
        var createResponse = await _client.PostAsJsonAsync("/payments", createRequest);
        var createdPayment = await createResponse.Content.ReadFromJsonAsync<PaymentResponse>();

        // Act
        var refundResponse = await _client.PostAsync($"/payments/{createdPayment.Id}/refund", null);

        // Assert - This might fail if the payment was declined, but for test purposes
        if (createdPayment.Status == "Approved")
        {
            refundResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }
        else
        {
            refundResponse.StatusCode.Should().Be(HttpStatusCode.UnprocessableEntity);
        }
    }

    [Fact]
    public async Task CreatePayment_WithoutAuth_Returns401()
    {
        // Arrange
        var request = new PaymentRequest
        {
            IdempotencyKey = Guid.NewGuid().ToString(),
            Amount = 100.00m,
            Currency = "USD"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/payments", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}