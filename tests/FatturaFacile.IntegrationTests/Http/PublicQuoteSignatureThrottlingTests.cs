// <copyright file="PublicQuoteSignatureThrottlingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PublicQuoteSignatureThrottlingTests(CpqTestSupport.ThrottledFactory factory) : IClassFixture<CpqTestSupport.ThrottledFactory>
{
    [Fact]
    public async Task PublicRoutes_AreRateLimitedPerClientAddress()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var path = CpqTestSupport.PublicPath("unknown-token");

        using var first = await anonymous.GetAtAsync(path);
        using var second = await anonymous.GetAtAsync(path);
        using var third = await anonymous.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }
}
