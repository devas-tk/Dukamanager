using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace DukaManager.Api.Tests;

public sealed class RequestCorrelationTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public RequestCorrelationTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Valid_client_correlation_id_is_returned()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add("X-Correlation-ID", "client-request_123");

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("X-Correlation-ID", out var values));
        Assert.Equal("client-request_123", Assert.Single(values));
    }

    [Fact]
    public async Task Invalid_client_correlation_id_is_replaced()
    {
        var invalidId = new string('x', 65);
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add("X-Correlation-ID", invalidId);

        using var response = await _client.SendAsync(request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.TryGetValues("X-Correlation-ID", out var values));
        var returnedId = Assert.Single(values);
        Assert.NotEqual(invalidId, returnedId);
        Assert.InRange(returnedId.Length, 1, 64);
    }
}
