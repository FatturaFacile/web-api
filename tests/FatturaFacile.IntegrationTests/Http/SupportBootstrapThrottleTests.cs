// <copyright file="SupportBootstrapThrottleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The rate limit of the support account bootstrap.
/// </summary>
/// <param name="factory">The API host, which allows two requests per minute.</param>
public sealed class SupportBootstrapThrottleTests(SupportBootstrapThrottledApiFactory factory) : IClassFixture<SupportBootstrapThrottledApiFactory>
{
    [Fact]
    public async Task Bootstrap_IsLimitedPerClientAddress()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 3; i++)
        {
            using var response = await client.GetAsync(new Uri("/api/v1/system/bootstrap-support", UriKind.Relative));
            statuses.Add(response.StatusCode);
        }

        Assert.Equal([HttpStatusCode.Forbidden, HttpStatusCode.Forbidden, HttpStatusCode.TooManyRequests], statuses);
    }
}
