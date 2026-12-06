// <copyright file="PublicRfqPortalRateLimitTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PublicRfqPortalRateLimitTests
{
    [Fact]
    public async Task Portal_RejectsExcessRequestsWith429()
    {
        await using var factory = new ThrottledFactory();
        using var client = factory.CreateHttpsClient(handleCookies: false);
        const string token = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";

        using var first = await client.GetAsync(new Uri($"{ProcurementRfqsTestSupport.Portal}/{token}", UriKind.Relative));
        using var second = await client.GetAsync(new Uri($"{ProcurementRfqsTestSupport.Portal}/{token}", UriKind.Relative));
        using var third = await client.GetAsync(new Uri($"{ProcurementRfqsTestSupport.Portal}/{token}", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
        Assert.True(third.Headers.Contains("Retry-After"));
    }

    private sealed class ThrottledFactory : ApiFactory
    {
        protected override void ConfigureSettings(IDictionary<string, string?> settings)
        {
            ArgumentNullException.ThrowIfNull(settings);
            settings["RateLimiting:RfqPortalPermitsPerMinute"] = "2";
        }
    }
}
