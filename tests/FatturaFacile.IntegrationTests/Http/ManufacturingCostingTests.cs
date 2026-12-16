// <copyright file="ManufacturingCostingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The standard cost versions and co-product rules of manufacturing costing.</summary>
/// <param name="factory">The API host.</param>
public sealed class ManufacturingCostingTests(CostingFactory factory) : IClassFixture<CostingFactory>
{
    private const string Versions = "/api/v1/manufacturing/costing/rollup-versions";
    private const string Rules = "/api/v1/manufacturing/costing/co-product-rules";

    [Fact]
    public async Task Versions_AreCalculated_Frozen_AndArchived()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfcVersions");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, producer) = await factory.AddMemberAsync(world.Tenant, "mfc-producer", "production");
        using var production = await factory.CreateBearerClientAsync(producer);

        using var invalid = await client.PostAsJsonAsync(Versions, new { code = "bad code", fiscal_year = 1999, effective_from = "2027-02-01", effective_to = "2027-01-01", valuation_standard = "x", currency_code = "E", item_ids = new[] { "x" } });
        using var unknownItem = await client.PostAsJsonAsync(Versions, Body("V0", 2027, [Guid.NewGuid().ToString()]));
        using var wrongType = await client.PostAsJsonAsync(Versions, new { code = 1 });
        var first = await Create(client, "V1", 2027);
        using var taken = await client.PostAsJsonAsync(Versions, Body("V1", 2027, []));
        var id = first.Id();
        using var recalculated = await client.PutAsJsonAsync($"{Versions}/{id}", Body("V1", 2027, [factory.Structure.Finished.Id.ToString()]));
        using var shown = await client.GetAtAsync($"{Versions}/{id}");
        using var list = await client.GetAtAsync($"{Versions}?fiscal_year=2027&status=simulated");
        using var badList = await client.GetAtAsync($"{Versions}?status=x");
        using var items = await client.GetAtAsync($"{Versions}/{id}/items?search=fg");
        using var tree = await client.GetAtAsync($"{Versions}/{id}/tree");
        using var badTree = await client.GetAtAsync($"{Versions}/{id}/tree?root_item_id=x");
        using var early = await client.PostAsJsonAsync($"{Versions}/{id}/archive", new { });
        using var forbidden = await production.PostAsJsonAsync($"{Versions}/{id}/freeze", new { });
        using var frozen = await client.PostAsJsonAsync($"{Versions}/{id}/freeze", new { });
        using var again = await client.PostAsJsonAsync($"{Versions}/{id}/freeze", new { });
        using var changed = await client.PutAsJsonAsync($"{Versions}/{id}", Body("V1", 2027, []));
        using var kept = await client.DeleteAtAsync($"{Versions}/{id}");
        var second = (await Create(client, "V2", 2027)).Id();
        using var clash = await client.PostAsJsonAsync($"{Versions}/{second}/freeze", new { });
        using var deleted = await client.DeleteAtAsync($"{Versions}/{second}");
        using var missing = await client.GetAtAsync($"{Versions}/{second}");
        using var archived = await client.PostAsJsonAsync($"{Versions}/{id}/archive", new { });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknownItem.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal((HttpStatusCode.OK, HttpStatusCode.OK), (recalculated.StatusCode, shown.StatusCode));
        var version = (await shown.ReadJsonAsync()).GetProperty("data");

        // Two units of steel at 10 plus half an hour of labor at 60.
        Assert.Equal(50m, version.GetProperty("total_standard_value").GetDecimal());
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badList.StatusCode);
        Assert.Equal(1, (await items.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(3, (await tree.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTree.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, frozen.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, again.StatusCode);
        Assert.Contains("V1", (await again.ReadJsonAsync()).GetProperty("detail").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.Conflict, changed.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, kept.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, clash.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal("archived", (await archived.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Contains(factory.Structure.Published, p => p.ItemId == factory.Structure.Finished.Id && p.Total == 50m);
    }

    [Fact]
    public async Task Rules_AreSaved_Changed_Deleted_AndShapeTheRollup()
    {
        var world = await factory.SeedPurchasesWorldAsync("MfcRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var bom = factory.Structure.BomId;
        var offcut = factory.Structure.Offcut.Id;
        object Rule(decimal share) => new { bom_id = bom, product_item_id = offcut, product_type = "co_product", allocation_method = "fixed_percentage", output_ratio_qty = 1, fixed_percentage = share };

        using var invalid = await client.PostAsJsonAsync(Rules, new { bom_id = Guid.NewGuid(), product_item_id = Guid.NewGuid(), allocation_method = "fixed_percentage", output_ratio_qty = 0 });
        using var created = await client.PostAsJsonAsync(Rules, Rule(10));
        using var replaced = await client.PostAsJsonAsync(Rules, Rule(20));
        var id = (await created.ReadJsonAsync()).GetProperty("data").Id();
        using var list = await client.GetAtAsync($"{Rules}?bom_id={bom}");
        using var badList = await client.GetAtAsync($"{Rules}?bom_id=x");
        var version = (await Create(client, "R1", 2031)).Id();
        using var shown = await client.GetAtAsync($"{Versions}/{version}");
        using var changed = await client.PutAsJsonAsync($"{Rules}/{id}", new { product_type = "by_product", allocation_method = "net_realizable_value", output_ratio_qty = 1, unit_sales_price = 5, is_active = false });
        using var badChange = await client.PutAsJsonAsync($"{Rules}/{id}", new { product_type = "x" });
        using var unknown = await client.PutAsJsonAsync($"{Rules}/{Guid.NewGuid()}", new { product_type = "by_product", allocation_method = "physical_quantity", output_ratio_qty = 1 });
        using var deleted = await client.DeleteAtAsync($"{Rules}/{id}");
        using var gone = await client.DeleteAtAsync($"{Rules}/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal((HttpStatusCode.Created, HttpStatusCode.Created), (created.StatusCode, replaced.StatusCode));
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badList.StatusCode);

        // The main product keeps 80% of 50, the co-product takes the other 20%.
        Assert.Equal(40m, (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("total_standard_value").GetDecimal());
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badChange.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
    }

    private static object Body(string code, int year, string[] items) => new
    {
        code,
        name = "Standard " + code,
        fiscal_year = year,
        effective_from = new DateOnly(year, 1, 1),
        valuation_standard = "swiss_co_fer17",
        item_ids = items,
    };

    private static async Task<JsonElement> Create(HttpClient client, string code, int year)
    {
        using var response = await client.PostAsJsonAsync(Versions, Body(code, year, []));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
