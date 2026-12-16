// <copyright file="ManufacturingMasterDataTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The items, work centers and bills of materials of manufacturing.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingMasterDataTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Items = "/api/v1/manufacturing/items";
    private const string Centers = "/api/v1/manufacturing/work-centers";
    private const string Boms = "/api/v1/manufacturing/boms";

    [Fact]
    public async Task Items_AreCreated_Listed_AndChanged()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgItems");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PostAsJsonAsync(Items, new { item_type = "x", min_lot_size = 5, max_lot_size = 2, lead_time_days = 9999, stock_item_id = Guid.NewGuid(), default_warehouse_id = Guid.NewGuid() });
        using var wrongType = await client.PostAsJsonAsync(Items, new { item_code = 1 });
        var item = await Create(client, Items, ItemBody("IT-1", "raw_material", 4m));
        using var taken = await client.PostAsJsonAsync(Items, ItemBody("IT-1", "raw_material", 1m));
        var id = item.Id();
        using var changed = await client.PutAsJsonAsync($"{Items}/{id}", new { name = "Renamed", procurement_type = "make", is_active = false, stock_item_id = (Guid?)null });
        using var badChange = await client.PutAsJsonAsync($"{Items}/{id}", new { item_type = "x" });
        using var shown = await client.GetAtAsync($"{Items}/{id}");
        using var list = await client.GetAtAsync($"{Items}?search=renam&item_type=raw_material&active=false");
        using var missing = await client.GetAtAsync($"{Items}/{Guid.NewGuid()}");
        using var unknown = await client.PutAsJsonAsync($"{Items}/{Guid.NewGuid()}", new { name = "x" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal("buy", item.GetProperty("procurement_type").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChange.StatusCode);
        Assert.Equal("make", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("procurement_type").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task WorkCenters_KeepAConsistentHierarchy()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgCenters");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await client.PostAsJsonAsync(Centers, new { efficiency_rate = 0, currency_code = "E", parallel_capacity_units = 0, warehouse_id = Guid.NewGuid(), cost_center_id = Guid.NewGuid(), parent_work_center_id = Guid.NewGuid(), alternate_work_center_ids = new[] { "x" } });
        var parent = (await Create(client, Centers, new { work_center_code = "WC-1", name = "Parent", hourly_cost_rate = 30, currency_code = "chf" })).Id();
        var child = (await Create(client, Centers, new { work_center_code = "WC-2", name = "Child", parent_work_center_id = parent, alternate_work_center_ids = new[] { parent } })).Id();
        using var taken = await client.PostAsJsonAsync(Centers, new { work_center_code = "WC-1", name = "Again" });
        using var circular = await client.PutAsJsonAsync($"{Centers}/{parent}", new { parent_work_center_id = child });
        using var mutual = await client.PutAsJsonAsync($"{Centers}/{parent}", new { alternate_work_center_ids = new[] { child } });
        using var changed = await client.PutAsJsonAsync($"{Centers}/{child}", new { status = "maintenance", quality_target_percent = 99, alternate_work_center_ids = Array.Empty<string>() });
        using var shown = await client.GetAtAsync($"{Centers}/{child}");
        using var list = await client.GetAtAsync($"{Centers}?status=maintenance");
        using var missing = await client.GetAtAsync($"{Centers}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, circular.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, mutual.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("maintenance", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Boms_AreReleased_Revised_Exploded_AndFeedTheCostRollup()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfgBoms");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, memberEmail) = await factory.AddMemberAsync(world.Tenant, "mfg-member", "member");
        using var member = await factory.CreateBearerClientAsync(memberEmail);
        var raw = (await Create(client, Items, ItemBody("RM", "raw_material", 4m))).Id();
        var other = (await Create(client, Items, ItemBody("RM2", "raw_material", 1m))).Id();
        var part = (await Create(client, Items, ItemBody("SF", "subassembly", 0m))).Id();
        var good = (await Create(client, Items, ItemBody("FG", "finished_good", 0m))).Id();

        using var invalid = await client.PostAsJsonAsync(Boms, new { mfg_item_id = Guid.NewGuid(), name = "x", base_quantity = 0, components = new[] { new { component_item_id = Guid.NewGuid(), quantity_per = 0 } } });
        using var empty = await client.PostAsJsonAsync(Boms, new { mfg_item_id = good, name = "x" });
        var partBom = (await Create(client, Boms, BomBody(part, raw, 2m, "2027-01-01"))).Id();
        var goodBom = (await Create(client, Boms, BomBody(good, part, 3m, "2027-01-01"))).Id();
        using var duplicate = await client.PostAsJsonAsync(Boms, BomBody(good, part, 3m, "2027-01-01"));
        using var recursive = await client.PostAsJsonAsync(Boms, BomBody(raw, good, 1m, "2027-01-01"));
        using var forbidden = await member.PostAsJsonAsync($"{Boms}/{partBom}/activate", new { });
        using var releasedPart = await client.PostAsJsonAsync($"{Boms}/{partBom}/activate", new { });
        using var released = await client.PostAsJsonAsync($"{Boms}/{goodBom}/activate", new { });
        using var again = await client.PostAsJsonAsync($"{Boms}/{goodBom}/activate", new { });
        using var frozen = await client.PutAsJsonAsync($"{Boms}/{goodBom}", new { name = "y" });
        using var explosion = await client.GetAtAsync($"{Boms}/{goodBom}/explode?quantity=2&date=2027-02-01");
        using var badExplosion = await client.GetAtAsync($"{Boms}/{goodBom}/explode?quantity=0&date=x");

        using var rollup = await client.PostAsJsonAsync("/api/v1/manufacturing/costing/rollup-versions", new { code = "M1", name = "M1", fiscal_year = 2027, effective_from = "2027-02-01", valuation_standard = "swiss_co_fer17", item_ids = new[] { good } });

        using var badRevision = await client.PostAsJsonAsync($"{Boms}/{goodBom}/revise", new { reason = "r", components = new[] { new { action = "remove", component_item_id = other } } });
        using var revision = await client.PostAsJsonAsync($"{Boms}/{goodBom}/revise", new { reason = "r", effective_from = "2027-03-01", components = new object[] { new { action = "add", component_item_id = other, quantity_per = 1 }, new { action = "update", component_item_id = part, quantity_per = 5 } } });
        var draft = (await revision.ReadJsonAsync()).GetProperty("data").Id();
        using var prohibited = await client.PutAsJsonAsync($"{Boms}/{draft}", new { revision = "Z" });
        using var updated = await client.PutAsJsonAsync($"{Boms}/{draft}", new { name = "Second", components = new[] { new { component_item_id = raw, quantity_per = 1, substitute_item_ids = new[] { other } } } });
        using var second = await client.PostAsJsonAsync($"{Boms}/{draft}/activate", new { });
        using var previous = await client.GetAtAsync($"{Boms}/{goodBom}");
        using var list = await client.GetAtAsync($"{Boms}?mfg_item_id={good}&status=active&search=fg");
        using var badList = await client.GetAtAsync($"{Boms}?mfg_item_id=x");
        using var missing = await client.GetAtAsync($"{Boms}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, recursive.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (releasedPart.StatusCode, released.StatusCode));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);

        // Two finished goods need 6 subassemblies, which need 12 raw units.
        var rows = (await explosion.ReadJsonAsync()).GetProperty("data").GetProperty("rows");
        Assert.Equal(12m, rows[1].GetProperty("effective_quantity").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badExplosion.StatusCode);

        // 3 x (2 x 4) = 24.
        Assert.Equal(24m, (await rollup.ReadJsonAsync()).GetProperty("data").GetProperty("total_standard_value").GetDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRevision.StatusCode);
        Assert.Equal(HttpStatusCode.Created, revision.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, prohibited.StatusCode);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("superseded", (await previous.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badList.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    private static object ItemBody(string code, string type, decimal cost) => new
    {
        item_code = code,
        name = "Item " + code,
        item_type = type,
        standard_cost = cost,
    };

    private static object BomBody(string item, string component, decimal quantity, string from) => new
    {
        mfg_item_id = item,
        name = "Bill",
        effective_from = from,
        components = new[] { new { component_item_id = component, quantity_per = quantity } },
    };

    private static async Task<JsonElement> Create(HttpClient client, string url, object body)
    {
        using var response = await client.PostAsJsonAsync(url, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
