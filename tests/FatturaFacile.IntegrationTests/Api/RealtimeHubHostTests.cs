// <copyright file="RealtimeHubHostTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Api;

public sealed class RealtimeHubHostTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Negotiate_WithoutSession_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient();

        using var response = await client.PostAsync(new Uri("/api/v1/realtime/negotiate?negotiateVersion=1", UriKind.Relative), content: null);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Upgrade_FromAForeignOrigin_IsForbidden()
    {
        using var client = factory.CreateHttpsClient();
        using var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/realtime");
        request.Headers.Add("Origin", "https://evil.example.net");

        using var response = await client.SendAsync(request);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
