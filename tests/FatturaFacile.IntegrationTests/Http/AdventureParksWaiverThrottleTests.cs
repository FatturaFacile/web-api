// <copyright file="AdventureParksWaiverThrottleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdventureParksWaiverThrottleTests(AdventureParksThrottledFactory factory) : IClassFixture<AdventureParksThrottledFactory>
{
    [Fact]
    public async Task ThePublicRoutes_AreThrottledPerClient()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        const string root = AdventureParksTestSupport.Root + "/public";

        using var first = await client.GetAtAsync(root + "/waiver/ABC");
        using var second = await client.GetAtAsync(root + "/size-recommendation?height_cm=170&weight_kg=70");
        using var third = await client.PostAsJsonAsync(root + "/waiver/ABC/sign", new { });

        Assert.Equal(HttpStatusCode.NotFound, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }
}
