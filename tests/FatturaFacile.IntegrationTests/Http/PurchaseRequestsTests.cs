// <copyright file="PurchaseRequestsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PurchaseRequestsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = PurchasesTestSupport.RequestsRoot;

    [Fact]
    public async Task Index_ListsTheRequestsWithGridSupport()
    {
        var world = await factory.SeedPurchasesWorldAsync("Requests");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.AddRequestAsync(world.Tenant, world.Owner, "PR-1");
        _ = await factory.AddRequestAsync(world.Tenant, world.Owner, "PR-2");

        using var all = await client.GetAtAsync(Root);
        using var filtered = await client.GetAtAsync(Root + "?filter[request_number][]=PR-2");
        using var sorted = await client.GetAtAsync(Root + "?sort_by=request_number&sort_dir=asc");
        using var values = await client.GetAtAsync(Root + "?grid_values=department");
        var allBody = await all.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, allBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal("Operations", allBody.GetProperty("data")[0].GetProperty("department").GetString());
        Assert.Equal(120m, allBody.GetProperty("data")[0].GetProperty("total_estimated").AsDecimal());
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["PR-1", "PR-2"], (await sorted.ReadJsonAsync()).Strings("request_number"));
        Assert.Equal("department", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }
}
