// <copyright file="ProcurementLandedCostsAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementLandedCostTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementLandedCostsAccessTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Anonymous_RequestsAreRejectedWith401()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        var reads = await SendReadsAsync(anonymous, Guid.NewGuid());
        var writes = await SendWritesAsync(anonymous, Guid.NewGuid());

        Assert.Equal(2, reads.Length);
        Assert.Equal(3, writes.Length);
        Assert.All(reads.Concat(writes), status => Assert.Equal(HttpStatusCode.Unauthorized, status));
    }

    [Fact]
    public async Task DeniedUser_IsRejectedWith403OnEveryEndpoint()
    {
        var world = await factory.SeedProcurementWorldAsync("LcDenied");
        var target = await SeedAsync(world.Tenant);
        var cost = await factory.AddLandedCostAsync(world.Tenant, target);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);

        var reads = await SendReadsAsync(denied, cost);
        var writes = await SendWritesAsync(denied, cost);

        Assert.All(reads.Concat(writes), status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("draft", (await factory.LandedCostStateAsync(cost)).Status);
    }

    [Fact]
    public async Task ReadOnlyUser_CanReadButNotWrite()
    {
        var world = await factory.SeedProcurementWorldAsync("LcReader");
        var target = await SeedAsync(world.Tenant);
        var cost = await factory.AddLandedCostAsync(world.Tenant, target);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var reads = await SendReadsAsync(reader, cost);
        var writes = await SendWritesAsync(reader, cost);

        Assert.All(reads, status => Assert.Equal(HttpStatusCode.OK, status));
        Assert.All(writes, status => Assert.Equal(HttpStatusCode.Forbidden, status));
        Assert.Equal("draft", (await factory.LandedCostStateAsync(cost)).Status);
        Assert.Equal((0m, 0m), await factory.ReceiptLandedCostAsync(target.Receipt, target.Line));
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419OnEveryWrite()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        var writes = await SendWritesAsync(client, Guid.NewGuid());

        Assert.Equal(3, writes.Length);
        Assert.All(writes, status => Assert.Equal(419, (int)status));
    }

    [Fact]
    public async Task LandedCostsOfAnotherTenant_AreInvisibleAndUntouchable()
    {
        var world = await factory.SeedProcurementWorldAsync("LcTenancy");
        var foreignWorld = await factory.SeedProcurementWorldAsync("LcForeign");
        var foreignTarget = await SeedAsync(foreignWorld.Tenant);
        var foreignCost = await factory.AddLandedCostAsync(foreignWorld.Tenant, foreignTarget);
        _ = await factory.AddLandedCostAsync(world.Tenant, await SeedAsync(world.Tenant));
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await http.GetAtAsync($"{LandedCostsRoot}/{foreignCost}");
        using var post = await http.PostAsJsonAsync($"{LandedCostsRoot}/{foreignCost}/post", new { });
        using var cancel = await http.PostAsJsonAsync($"{LandedCostsRoot}/{foreignCost}/cancel", new { });
        var list = await http.ReadDataAsync(LandedCostsRoot);

        Assert.All(new[] { show, post, cancel }, response => Assert.Equal(HttpStatusCode.NotFound, response.StatusCode));
        Assert.Equal(1, list.GetArrayLength());
        Assert.DoesNotContain(list.EnumerateArray(), row => string.Equals(row.Id(), foreignCost.ToString(), StringComparison.Ordinal));
        Assert.Equal("draft", (await factory.LandedCostStateAsync(foreignCost)).Status);
        Assert.Equal((0m, 0m), await factory.ReceiptLandedCostAsync(foreignTarget.Receipt, foreignTarget.Line));
    }

    private static async Task<HttpStatusCode[]> SendReadsAsync(HttpClient client, Guid cost)
    {
        var responses = new[]
        {
            await client.GetAtAsync(LandedCostsRoot),
            await client.GetAtAsync($"{LandedCostsRoot}/{cost}"),
        };
        return Statuses(responses);
    }

    private static async Task<HttpStatusCode[]> SendWritesAsync(HttpClient client, Guid cost)
    {
        var responses = new[]
        {
            await client.PostAsJsonAsync(LandedCostsRoot, CostBody([Guid.NewGuid()])),
            await client.PostAsJsonAsync($"{LandedCostsRoot}/{cost}/post", new { }),
            await client.PostAsJsonAsync($"{LandedCostsRoot}/{cost}/cancel", new { }),
        };
        return Statuses(responses);
    }

    private static HttpStatusCode[] Statuses(HttpResponseMessage[] responses)
    {
        var statuses = responses.Select(response => response.StatusCode).ToArray();
        foreach (var response in responses)
        {
            response.Dispose();
        }

        return statuses;
    }

    private async Task<SeededReceipt> SeedAsync(Guid tenant)
    {
        var supplier = await factory.AddSupplierAsync(tenant, "SUP-" + Guid.NewGuid().ToString("N")[..6]);
        var order = await factory.AddProcurementOrderAsync(tenant, supplier, PurchaseOrderStatus.Sent);
        return await factory.AddReceiptAsync(tenant, order);
    }
}
