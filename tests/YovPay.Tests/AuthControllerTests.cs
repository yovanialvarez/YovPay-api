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

public class AuthControllerTests : IClassFixture<WebApplicationFactory<YovPay.Api.Program>>
{
    private readonly HttpClient _client;
    private readonly WebApplicationFactory<YovPay.Api.Program> _factory;

    public AuthControllerTests(WebApplicationFactory<YovPay.Api.Program> factory)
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
                    options.UseInMemoryDatabase("TestDb");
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

    [Fact]
    public async Task Token_WithValidCredentials_ReturnsToken()
    {
        // Arrange
        var request = new AuthRequest
        {
            Username = "merchant1",
            Password = "secret123"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/auth/token", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var authResponse = await response.Content.ReadFromJsonAsync<AuthResponse>();
        authResponse.Should().NotBeNull();
        authResponse.Token.Should().NotBeNullOrEmpty();
        authResponse.ExpiresAt.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task Token_WithInvalidCredentials_ReturnsUnauthorized()
    {
        // Arrange
        var request = new AuthRequest
        {
            Username = "invalid",
            Password = "invalid"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/auth/token", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}