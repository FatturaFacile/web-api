// <copyright file="HostVariantTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class HostVariantTests
{
    [Fact]
    public async Task RateLimiter_RejectsExcessAuthenticationAttempts()
    {
        await using var factory = new RateLimitedFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var first = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "nobody@api.test", password = "x" });
        using var second = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "nobody@api.test", password = "x" });
        var problem = await second.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, first.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, second.StatusCode);
        Assert.Equal("too_many_requests", problem.GetProperty("code").GetString());
        Assert.True(second.Headers.Contains("Retry-After"));
    }

    [Fact]
    public async Task Development_ExposesTheOpenApiDocument()
    {
        await using var factory = new DevelopmentFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAsync(new Uri("/openapi/v1.json", UriKind.Relative));
        var document = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(document.GetProperty("paths").TryGetProperty("/api/v1/companies", out _));
    }

    [Fact]
    public async Task Registration_CanBeEnabled()
    {
        await using var factory = new RegistrationFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync("/api/v1/auth/register", IamAccessSupport.RegistrationBody("new@api.test"));

        // The registration is taken in charge: the address is verified by e-mail
        Assert.Equal(HttpStatusCode.Accepted, response.StatusCode);
    }

    private sealed class RateLimitedFactory : ApiFactory
    {
        protected override void ConfigureSettings(IDictionary<string, string?> settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            settings["RateLimiting:AuthPermitsPerMinute"] = "1";
        }
    }

    private sealed class DevelopmentFactory : ApiFactory
    {
        protected override string EnvironmentName => "Development";
    }

    private sealed class RegistrationFactory : ApiFactory
    {
        protected override void ConfigureSettings(IDictionary<string, string?> settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            settings["Auth:AllowRegistration"] = "true";
        }
    }
}
