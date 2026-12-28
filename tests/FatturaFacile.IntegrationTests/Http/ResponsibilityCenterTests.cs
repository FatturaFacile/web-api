// <copyright file="ResponsibilityCenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Responsibility centers, internal transfers and profit and loss, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ResponsibilityCenterTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/responsibility-centers";
    private const string Transfers = Root + "/internal-transfers";
    private const string Period = "?from=2026-01-01&to=2026-12-31";

    /// <summary>A hierarchy is registered, changed, listed and emptied.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Centers_AreManaged()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("RcCrud");
        using var http = client;
        var costCenter = await CostCenterAsync(world.Parent);

        var root = await CreateAsync(client, new { code = "R", name = "Root", center_type = "INVESTMENT", invested_capital = "1000.00", analytical_cost_center_id = costCenter });
        var child = await CreateAsync(client, new { code = "C", name = "Child", center_type = "COST", parent_id = root, currency = "EUR" });
        using var duplicate = await client.PostJsonAsync(Root, new { code = "R", name = "Again", center_type = "COST" });
        using var linked = await client.PostJsonAsync(Root, new { code = "L", name = "Linked", center_type = "COST", analytical_cost_center_id = costCenter });
        using var unknown = await client.PostJsonAsync(Root, new { code = "U", name = "U", center_type = "COST", company_id = Guid.NewGuid() });
        using var orphan = await client.PostJsonAsync(Root, new { code = "O", name = "O", center_type = "COST", parent_id = Guid.NewGuid() });
        using var window = await client.PostJsonAsync(Root, new { code = "W", name = "W", center_type = "COST", valid_from = "2026-02-01", valid_to = "2026-01-01" });
        using var self = await client.PutJsonAsync($"{Root}/{root}", new { parent_id = root });
        using var cycle = await client.PutJsonAsync($"{Root}/{root}", new { parent_id = child });
        var changed = await DataAsync(await client.PutJsonAsync($"{Root}/{child}", new { manager_name = "Ada", is_active = false }));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/{child}"));
        var tree = await DataAsync(await client.GetAtAsync(Root + "/tree"));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}?q=chi&center_type=COST&is_active=false&parent_id={root}"));
        var lookups = await DataAsync(await client.GetAtAsync(Root + "/dictionary"));
        using var withChildren = await client.DeleteAtAsync($"{Root}/{root}");
        using var deleted = await client.DeleteAtAsync($"{Root}/{child}");
        using var gone = await client.GetAtAsync($"{Root}/{child}");

        Assert.Equal("The code has already been taken.", (await duplicate.ReadJsonAsync()).GetProperty("errors").GetProperty("code")[0].GetString());
        Assert.True((await linked.ReadJsonAsync()).HasError("analytical_cost_center_id"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("company_id"));
        Assert.Equal("invalid_parent", await CodeAsync(orphan, HttpStatusCode.UnprocessableEntity));
        Assert.True((await window.ReadJsonAsync()).HasError("valid_to"));
        Assert.Equal("invalid_parent", await CodeAsync(self, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("center_cycle", await CodeAsync(cycle, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("Ada", changed.GetProperty("manager_name").GetString());
        Assert.Equal("EUR", shown.GetProperty("currency").GetString());
        Assert.Equal("C", tree[0].GetProperty("children")[0].GetProperty("code").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(1, lookups.GetProperty("cost_centers").GetArrayLength());
        Assert.Equal(4, lookups.GetProperty("center_types").GetArrayLength());
        Assert.Equal("center_has_children", await CodeAsync(withChildren, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("center_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>Transfers are priced, listed and deleted, and show in the profit and loss with the ledger.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Transfers_FeedTheProfitAndLoss()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("RcPnl");
        using var http = client;
        var costCenter = await CostCenterAsync(world.Parent);
        await PostingAsync(world.Parent, costCenter, "revenue", 500m);
        await PostingAsync(world.Parent, costCenter, "opex", 100m);
        var root = await CreateAsync(client, new { code = "R", name = "Root", center_type = "PROFIT", invested_capital = 1000 });
        var supplier = await CreateAsync(client, new
        {
            code = "S",
            name = "Supplier",
            center_type = "PROFIT",
            parent_id = root,
            analytical_cost_center_id = costCenter,
            internal_transfer_pricing_rule = "COST_PLUS",
            internal_markup_pct = "10.0000",
        });
        var other = await CreateAsync(client, new { code = "T", name = "Taker", center_type = "COST" });

        var recorded = await DataAsync(await client.PostJsonAsync(Transfers, Transfer(supplier, other)), HttpStatusCode.Created);
        using var same = await client.PostJsonAsync(Transfers, Transfer(supplier, supplier));
        using var stranger = await client.PostJsonAsync(Transfers, Transfer(supplier, Guid.NewGuid()));
        using var priceless = await client.PostJsonAsync(
            Transfers,
            new { from_center_id = supplier, to_center_id = other, transfer_date = "2026-03-01", description = "x", unit_cost = 1, pricing_rule = "TRANSFER_PRICE" });
        using var empty = await client.PostJsonAsync(Transfers, new { });
        var listed = await DataAsync(await client.GetAtAsync($"{Transfers}{Period}&center_id={other}"));
        var pnl = await DataAsync(await client.GetAtAsync($"{Root}/{root}/pnl{Period}"));
        var overview = await DataAsync(await client.GetAtAsync($"{Root}/pnl-overview{Period}"));
        using var reversed = await client.GetAtAsync($"{Root}/pnl-overview?from=2026-02-01&to=2026-01-01");
        using var missing = await client.GetAtAsync($"{Root}/{Guid.NewGuid()}/pnl");
        using var inUse = await client.DeleteAtAsync($"{Root}/{other}");
        var route = $"{Transfers}/{recorded.GetProperty("id").GetString()}";
        using var deleted = await client.DeleteAtAsync(route);
        using var gone = await client.DeleteAtAsync(route);

        Assert.Equal("200.00", recorded.GetProperty("standard_cost_amount").GetString());
        Assert.Equal("220.00", recorded.GetProperty("amount").GetString());
        Assert.Equal("S", recorded.GetProperty("from_center_code").GetString());
        Assert.Equal("same_center_transfer", await CodeAsync(same, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("center_not_found", await CodeAsync(stranger, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("transfer_price_required", await CodeAsync(priceless, HttpStatusCode.UnprocessableEntity));
        Assert.True((await empty.ReadJsonAsync()).HasError("from_center_id"));
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("620.00", pnl.GetProperty("scorecard").GetProperty("ebit").GetString());
        Assert.Equal(62m, pnl.GetProperty("scorecard").GetProperty("roce_pct").GetDecimal());
        Assert.Equal("S", pnl.GetProperty("children")[0].GetProperty("center").GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, overview[2].GetProperty("scorecard").GetProperty("roce_pct").ValueKind);
        Assert.True((await reversed.ReadJsonAsync()).HasError("to"));
        Assert.Equal("center_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
        Assert.Equal("center_has_transfers", await CodeAsync(inUse, HttpStatusCode.UnprocessableEntity));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("internal_transfer_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>A reader sees the centers and cannot write.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reader_CannotWrite()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("RcRead");
        using var http = client;
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var read = await reader.GetAtAsync(Root);
        using var write = await reader.PostJsonAsync(Root, new { code = "R", name = "R", center_type = "COST" });

        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    private static object Transfer(Guid from, Guid to) => new
    {
        from_center_id = from,
        to_center_id = to,
        transfer_date = "2026-03-01",
        description = "IT support",
        quantity = 2,
        unit_cost = 100,
    };

    private static async Task<Guid> CreateAsync(HttpClient client, object body) =>
        (await DataAsync(await client.PostJsonAsync(Root, body), HttpStatusCode.Created)).GetProperty("id").GetGuid();

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private Task<Guid> CostCenterAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var center = new ControllingCostCenter { Code = "CC-" + Guid.NewGuid().ToString("N")[..6], Name = "Operations" };
            center.AssignTenant(tenant);
            _ = context.Set<ControllingCostCenter>().Add(center);
            _ = await context.SaveChangesAsync();
            return center.Id;
        });

    private Task<Guid> PostingAsync(Guid tenant, Guid costCenter, string nature, decimal amount) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var entry = new ControllingLedgerEntry
            {
                PostingDate = new DateOnly(2026, 2, 1),
                FiscalYear = 2026,
                FiscalMonth = 2,
                NatureType = nature,
                CostCenterId = costCenter,
                Amount = amount,
            };
            entry.AssignTenant(tenant);
            _ = context.Set<ControllingLedgerEntry>().Add(entry);
            _ = await context.SaveChangesAsync();
            return entry.Id;
        });
}
