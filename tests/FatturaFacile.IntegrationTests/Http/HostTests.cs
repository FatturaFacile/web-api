// <copyright file="HostTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class HostTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Theory]
    [InlineData("/health/live")]
    [InlineData("/health/ready")]
    public async Task Health_ReportsHealthyAsJson(string path)
    {
        using var client = factory.CreateHttpsClient();

        using var response = await client.GetAsync(new Uri(path, UriKind.Relative));
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Healthy", body.GetProperty("status").GetString());
        Assert.True(body.GetProperty("checks").GetArrayLength() > 0);
    }

    [Fact]
    public async Task Responses_CarrySecurityHeadersAndTheCorrelationId()
    {
        using var client = factory.CreateHttpsClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/health/live");
        request.Headers.Add("X-Correlation-Id", "abc-123");

        using var response = await client.SendAsync(request);
        using var generated = await client.GetAsync(new Uri("/health/live", UriKind.Relative));

        Assert.Equal("abc-123", response.Headers.GetValues("X-Correlation-Id").Single());
        Assert.Equal(32, generated.Headers.GetValues("X-Correlation-Id").Single().Length);
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());
        Assert.Equal("DENY", response.Headers.GetValues("X-Frame-Options").Single());
    }

    [Fact]
    public async Task Translations_ReturnTheBundleOfALocale()
    {
        using var client = factory.CreateHttpsClient();

        using var response = await client.GetAsync(new Uri("/api/v1/translations/de-CH?group=http", UriKind.Relative));
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal("de-CH", body.GetProperty("data").GetProperty("locale").GetString());
        Assert.True(body.GetProperty("data").GetProperty("translations").TryGetProperty("http.status_404", out _));
    }

    [Theory]
    [InlineData("X-Language-Code", "de", "de-CH")]
    [InlineData("Accept-Language", "fr-CH", "fr-CH")]
    public async Task Problems_AreLocalizedFromTheRequestLanguage(string header, string value, string locale)
    {
        using var client = factory.CreateHttpsClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/translations/xx");
        request.Headers.Add(header, value);
        using var bundleResponse = await client.GetAsync(new Uri($"/api/v1/translations/{locale}?group=problems", UriKind.Relative));
        var expected = (await bundleResponse.ReadJsonAsync()).GetProperty("data").GetProperty("translations").GetProperty("problems.validation_failed").GetString();

        using var response = await client.SendAsync(request);
        var problem = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType!.MediaType);
        Assert.Equal("validation_failed", problem.GetProperty("code").GetString());
        Assert.Equal(expected, problem.GetProperty("detail").GetString());
        Assert.False(problem.GetProperty("success").GetBoolean());
        Assert.True(problem.GetProperty("errors").TryGetProperty("locale", out _));
    }

    [Fact]
    public async Task UnknownRoutes_ReturnProblemDetails()
    {
        using var client = factory.CreateHttpsClient();

        using var response = await client.GetAsync(new Uri("/api/v1/does-not-exist", UriKind.Relative));

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Cors_AllowsTheConfiguredOriginWithCredentials()
    {
        using var client = factory.CreateHttpsClient();
        using var request = new HttpRequestMessage(HttpMethod.Options, "/api/v1/companies");
        request.Headers.Add("Origin", "https://spa.test");
        request.Headers.Add("Access-Control-Request-Method", "POST");
        request.Headers.Add("Access-Control-Request-Headers", "x-xsrf-token,content-type");

        using var response = await client.SendAsync(request);

        Assert.Equal("https://spa.test", response.Headers.GetValues("Access-Control-Allow-Origin").Single());
        Assert.Equal("true", response.Headers.GetValues("Access-Control-Allow-Credentials").Single());
    }
}
