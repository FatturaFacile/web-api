// <copyright file="ChildcareFamilyThrottlingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The rate limit of the childcare family portal.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ChildcareFamilyThrottlingTests(ChildcareFamilyThrottledFactory factory) : IClassFixture<ChildcareFamilyThrottledFactory>
{
    /// <summary>The portal refuses further requests once the minute is used up.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task FamilyPortal_TooManyRequests_Returns429()
    {
        using var client = factory.CreateHttpsClient();

        using var first = await client.GetAtAsync("/api/v1/childcare-family/children");
        using var second = await client.GetAtAsync("/api/v1/childcare-family/children");
        using var third = await client.GetAtAsync("/api/v1/childcare-family/children");

        Assert.Equal(HttpStatusCode.Unauthorized, first.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }
}
