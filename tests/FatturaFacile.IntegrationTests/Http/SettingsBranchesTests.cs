// <copyright file="SettingsBranchesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SettingsBranchesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = WarehouseTestSupport.Root;

    [Fact]
    public async Task Index_RequiresAuthentication()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var response = await anonymous.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Index_ListsTheWarehousesOfTheTenantByName_WithTheLaravelMessage()
    {
        var world = await factory.SeedCatalogWorldAsync("Warehouses");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Zurich", primary: true, city: "Zurich", withAddress: true);
        _ = await factory.AddWarehouseAsync(world.Tenant, "Basel", city: "Basel");
        _ = await factory.AddWarehouseAsync(world.Foreign, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Root);
        var body = await response.ReadJsonAsync();
        var rows = body.GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Branches and operational locations", body.GetProperty("message").GetString());
        Assert.Equal(["Basel", "Zurich"], rows.EnumerateArray().Select(r => r.GetProperty("name").GetString()));
        Assert.Equal(2, body.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("address").ValueKind);
        Assert.Equal("Via Roma 1", rows[1].GetProperty("address").GetProperty("street").GetString());
        Assert.True(rows[1].GetProperty("is_primary").GetBoolean());
        Assert.Equal("standard", rows[0].GetProperty("warehouse_type").GetString());
        Assert.Equal("fifo", rows[0].GetProperty("picking_strategy").GetString());
    }

    [Fact]
    public async Task Index_SupportsThePagingFilteringSortingAndValueProtocol()
    {
        var world = await factory.SeedCatalogWorldAsync("WarehouseGrid");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Alpha", primary: true, city: "Lugano");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Beta", city: "Lugano");
        _ = await factory.AddWarehouseAsync(world.Tenant, "Gamma", city: "Bern");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var paged = await client.GetAtAsync(Root + "?per_page=2&page=2");
        using var filtered = await client.GetAtAsync(Root + "?filter[city][]=Lugano&sort_by=name&sort_dir=desc");
        using var like = await client.GetAtAsync(Root + "?filter_like[name]=amm");
        using var state = await client.GetAtAsync(Root + "?filter[primary_state][]=primary");
        using var values = await client.GetAtAsync(Root + "?grid_values=city");

        var pagedBody = await paged.ReadJsonAsync();
        Assert.Equal(["Gamma"], pagedBody.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("name").GetString()));
        Assert.Equal(3, pagedBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(["Beta", "Alpha"], (await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("name").GetString()));
        Assert.Equal(["Gamma"], (await like.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("name").GetString()));
        Assert.Equal(["Alpha"], (await state.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.GetProperty("name").GetString()));
        Assert.Equal(2, (await values.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }
}
