using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;

namespace YovPay.Tests;

public class HealthControllerTests : IClassFixture<WebApplicationFactory<YovPay.Api.Program>>
{
    private readonly HttpClient _client;

    public HealthControllerTests(WebApplicationFactory<YovPay.Api.Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ReturnsHealthyStatus()
    {
        // Act
        var response = await _client.GetAsync("/health");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        var content = await response.Content.ReadAsStringAsync();
        var json = System.Text.Json.JsonDocument.Parse(content);
        var root = json.RootElement;

        root.GetProperty("status").GetString().Should().Be("healthy");
        root.GetProperty("timestamp").GetString().Should().NotBeNullOrEmpty();
    }
}