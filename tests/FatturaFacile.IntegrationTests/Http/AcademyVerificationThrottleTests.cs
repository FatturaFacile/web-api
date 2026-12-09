// <copyright file="AcademyVerificationThrottleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AcademyVerificationThrottleTests(AcademyThrottledFactory factory) : IClassFixture<AcademyThrottledFactory>
{
    [Fact]
    public async Task PublicVerification_IsThrottled()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        const string path = AcademyTestSupport.Root + "/certificates/verify/ACA-NONE";

        using var first = await client.GetAtAsync(path);
        using var second = await client.GetAtAsync(path);
        using var third = await client.GetAtAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, first.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, second.StatusCode);
        Assert.Equal(HttpStatusCode.TooManyRequests, third.StatusCode);
    }
}
