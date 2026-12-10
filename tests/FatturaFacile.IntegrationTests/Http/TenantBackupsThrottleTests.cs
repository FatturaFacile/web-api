// <copyright file="TenantBackupsThrottleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>
/// The rate limit of the sensitive system routes.
/// </summary>
/// <param name="factory">The API host, which allows two sensitive requests per minute.</param>
public sealed class TenantBackupsThrottleTests(SystemThrottledApiFactory factory) : IClassFixture<SystemThrottledApiFactory>
{
    private const string Root = "/api/v1/system/backups";

    [Fact]
    public async Task SensitiveRoutes_AreLimitedPerUser_WhileTheReadsAreNot()
    {
        var world = await factory.SeedCatalogWorldAsync("SysThrottle");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var statuses = new List<HttpStatusCode>();
        for (var i = 0; i < 3; i++)
        {
            using var response = await client.PostAsJsonAsync(Root, new { });
            statuses.Add(response.StatusCode);
        }

        using var list = await client.GetAtAsync(Root);
        using var status = await client.GetAtAsync($"{Root}/status");

        Assert.Equal([HttpStatusCode.Accepted, HttpStatusCode.Accepted, HttpStatusCode.TooManyRequests], statuses);
        Assert.Equal(HttpStatusCode.OK, list.StatusCode);
        Assert.Equal(HttpStatusCode.OK, status.StatusCode);
    }
}
