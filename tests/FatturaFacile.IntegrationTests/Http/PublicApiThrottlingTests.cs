// <copyright file="PublicApiThrottlingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Integrations;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The request limit of an API key.</summary>
/// <param name="factory">The throttled API.</param>
public sealed class PublicApiThrottlingTests(IntegrationsThrottledFactory factory) : IClassFixture<IntegrationsThrottledFactory>
{
    /// <summary>Over the limit the API answers 429 with "Retry-After".</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task OverTheLimit_Answers429()
    {
        var world = await factory.SeedCatalogWorldAsync("PubRate");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var token = (await owner.CreateKeyAsync(ApiKeyScopes.ClientsRead)).GetProperty("token").GetString();

        for (var call = 0; call < IntegrationsThrottledFactory.Limit; call++)
        {
            using var allowed = await factory.WithKeyAsync(token, $"{IntegrationsTestSupport.Public}/clients");
            Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        }

        using var refused = await factory.WithKeyAsync(token, $"{IntegrationsTestSupport.Public}/clients");

        Assert.Equal(HttpStatusCode.TooManyRequests, refused.StatusCode);
        Assert.NotNull(refused.Headers.RetryAfter);
        Assert.Equal("0", Assert.Single(refused.Headers.GetValues("X-RateLimit-Remaining")));
    }
}
