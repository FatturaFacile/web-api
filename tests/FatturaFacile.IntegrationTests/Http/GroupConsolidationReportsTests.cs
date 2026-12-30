// <copyright file="GroupConsolidationReportsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using System.Xml.Linq;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.GroupConsolidationTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the lots, goodwill, worksheet, statements, exports and finalization right of the group consolidation.</summary>
/// <param name="factory">The application.</param>
public sealed class GroupConsolidationReportsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    /// <summary>The reconciliation works on the inputs; the worksheet, the statements and the exports need a run.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Reports_PresentTheRun()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcRep");
        using var http = client;
        var (path, holding, subsidiary) = await CreatePerimeterAsync(client, world.Parent, withRates: false);

        var noRates = await CodeAsync(() => client.GetAtAsync(path + "/reconciliation"));
        var early = await CodeAsync(() => client.GetAtAsync(path + "/matrix"), HttpStatusCode.Conflict);
        var earlyStatements = await CodeAsync(() => client.GetAtAsync(path + "/statements"), HttpStatusCode.Conflict);
        var earlyExport = await CodeAsync(() => client.GetAtAsync(path + "/export/xlsx"), HttpStatusCode.Conflict);
        await SaveRatesAsync(client, path);
        await ImportAsync(client, holding, subsidiary);
        var reconciliation = await DataAsync(() => client.GetAtAsync(path + "/reconciliation"));
        _ = await DataAsync(() => client.PostJsonAsync(path + "/execute", new { }));

        var matrix = await DataAsync(() => client.GetAtAsync(path + "/matrix"));
        var cta = await DataAsync(() => client.GetAtAsync($"{path}/matrix/cell?account_code=3300&column=n_{subsidiary}"));
        var goodwill = await DataAsync(() => client.GetAtAsync(path + "/matrix/cell?account_code=1700&column=final"));
        var aggregate = await DataAsync(() => client.GetAtAsync(path + "/matrix/cell?account_code=1000&column=aggregate"));
        var invalid = await CodeAsync(() => client.GetAtAsync(path + "/matrix/cell?account_code=1000&column=nope"));
        using var missing = await client.GetAtAsync(path + "/matrix/cell");
        var statements = await DataAsync(() => client.GetAtAsync(path + "/statements"));
        using var xlsx = await client.GetAtAsync(path + "/export/xlsx");
        using var xbrl = await client.GetAtAsync(path + "/export/xbrl");
        using var unknown = await client.GetAtAsync($"{Root}/perimeters/{Guid.NewGuid()}/matrix");

        Assert.Equal("rates_incomplete", noRates);
        Assert.Equal("consolidation_not_executed", early);
        Assert.Equal("consolidation_not_executed", earlyStatements);
        Assert.Equal("consolidation_not_executed", earlyExport);
        Assert.Equal(1, reconciliation.GetProperty("summary").GetProperty("pairs").GetInt32());
        Assert.Equal("ic_receivable", reconciliation.GetProperty("pairs")[0].GetProperty("kind").GetString());
        Assert.Equal(8, matrix.GetProperty("columns").GetArrayLength());
        foreach (var row in matrix.GetProperty("rows").EnumerateArray())
        {
            var cells = row.GetProperty("cells");
            var sum = new[] { "aggregate", "gaap", "phase_1", "phase_2", "phase_3" }.Sum(k => Amount(cells.GetProperty(k)));
            Assert.Equal(sum, Amount(cells.GetProperty("final")));
        }

        Assert.Equal("cta", cta.GetProperty("translation").GetProperty("rate_type_applied").GetString());
        Assert.NotEqual(0, goodwill.GetProperty("entries").GetArrayLength());
        Assert.Equal(0, aggregate.GetProperty("entries").GetArrayLength());
        Assert.Equal("column_invalid", invalid);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True(statements.GetProperty("balance_sheet").GetProperty("is_balanced").GetBoolean());
        Assert.True(statements.GetProperty("cash_flow").GetProperty("available").GetBoolean());
        Assert.Equal(5, statements.GetProperty("equity_changes").GetProperty("rows").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
        Assert.Equal("consolidation--R-1-2026.xlsx", xlsx.Content.Headers.ContentDisposition!.FileName!.Trim('"'));
        var workbook = await xlsx.Content.ReadAsByteArrayAsync();
        Assert.Equal("PK"u8.ToArray(), workbook[..2]);
        Assert.Equal(HttpStatusCode.OK, xbrl.StatusCode);
        var document = XDocument.Parse(await xbrl.Content.ReadAsStringAsync());
        Assert.NotEmpty(document.Descendants(XName.Get("TotalAssets", "urn:fatturafacile:consolidation:1")));
        Assert.NotEmpty(document.Descendants(XName.Get("Account_1000", "urn:fatturafacile:consolidation:1")));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    /// <summary>Lots are recorded, calculated, imported from the ledger, changed and removed.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Lots_AreMaintained()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcLot");
        using var http = client;
        var (path, holding, subsidiary) = await CreatePerimeterAsync(client, world.Parent, world.Member);
        var lots = path + "/inventory-eliminations";

        var stock = await DataAsync(() => client.PostJsonAsync(lots, Stock(subsidiary, holding)), HttpStatusCode.Created);
        var lot = $"{Root}/inventory-eliminations/{stock.GetProperty("id").GetString()}";
        var sameNode = await CodeAsync(() => client.PostJsonAsync(lots, Stock(holding, holding)));
        var noMargin = await CodeAsync(() => client.PostJsonAsync(lots, new { kind = "fixed_asset", seller_node_id = holding, buyer_node_id = subsidiary, item_reference = "Press", remaining_value = 100 }));
        using var empty = await client.PostJsonAsync(lots, new { });
        var asset = await DataAsync(
            () => client.PostJsonAsync(lots, new { kind = "fixed_asset", seller_node_id = holding, buyer_node_id = subsidiary, item_reference = "Press", remaining_value = 100, seller_carrying_value = 60, useful_life_years = 4, years_elapsed = 1 }),
            HttpStatusCode.Created);
        var calculated = await DataAsync(() => client.PostJsonAsync(lots + "/calculate", new { }));
        var changed = await DataAsync(() => client.PutJsonAsync(lot, new { remaining_quantity = 4 }));
        _ = await client.AddConsolidationMemberAsync(world.Group, world.Parent);
        _ = await client.AddTransactionAsync(world.Group, world.Parent, world.Member);
        var imported = await DataAsync(() => client.PostJsonAsync(lots + "/import-sources", new { }), HttpStatusCode.Created);
        var again = await DataAsync(() => client.PostJsonAsync(lots + "/import-sources", new { }), HttpStatusCode.Created);
        var listed = await DataAsync(() => client.GetAtAsync(lots));
        using var deleted = await client.DeleteAtAsync($"{Root}/inventory-eliminations/{asset.GetProperty("id").GetString()}");
        var gone = await CodeAsync(() => client.DeleteAtAsync($"{Root}/inventory-eliminations/{Guid.NewGuid()}"), HttpStatusCode.NotFound);

        await ImportAsync(client, holding, subsidiary);
        _ = await DataAsync(() => client.PostJsonAsync(path + "/execute", new { }));
        var cell = await DataAsync(() => client.GetAtAsync(path + "/matrix/cell?account_code=1200&column=phase_2"));
        _ = await DataAsync(() => client.PostJsonAsync(path + "/finalize", new { force = true }));
        var frozen = await CodeAsync(() => client.PostJsonAsync(lots, Stock(subsidiary, holding)));
        var frozenDelete = await CodeAsync(() => client.DeleteAtAsync(lot));

        Assert.Equal("50.0000", stock.GetProperty("remaining_value").GetString());
        Assert.Equal("20.0000", stock.GetProperty("upi_amount").GetString());
        Assert.Equal("Holding", stock.GetProperty("buyer_name").GetString());
        Assert.Equal("lot_nodes_invalid", sameNode);
        Assert.Equal("lot_margin_missing", noMargin);
        Assert.True((await empty.ReadJsonAsync()).HasError("item_reference"));
        Assert.Equal("40.0000", asset.GetProperty("upi_amount").GetString());
        Assert.Equal("10.0000", asset.GetProperty("depreciation_adjustment").GetString());
        Assert.Equal("7.5000", asset.GetProperty("dta_amount").GetString());
        Assert.Equal(2, calculated.GetProperty("items").GetArrayLength());
        Assert.Equal("60.0000", calculated.GetProperty("totals").GetProperty("upi").GetString());
        Assert.Equal("20.0000", calculated.GetProperty("totals").GetProperty("inventory_upi").GetString());
        Assert.Equal("8.0000", changed.GetProperty("upi_amount").GetString());
        Assert.Equal(1, imported.GetArrayLength());
        Assert.Equal("intercompany", imported[0].GetProperty("source").GetString());
        Assert.Equal(0, again.GetArrayLength());
        Assert.Equal(3, listed.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("lot_not_found", gone);
        Assert.Contains(cell.GetProperty("entries").EnumerateArray(), e => e.GetProperty("source_detail").ValueKind == JsonValueKind.Object);
        Assert.Equal("perimeter_finalized", frozen);
        Assert.Equal("perimeter_finalized", frozenDelete);
    }

    /// <summary>A write-down is recorded, booked by the next run and shown in the schedule.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Goodwill_CanBeImpaired()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcGw");
        using var http = client;
        var (path, holding, subsidiary) = await CreatePerimeterAsync(client, world.Parent);
        await ImportAsync(client, holding, subsidiary);
        var impairments = $"{path}/goodwill/{subsidiary}/impairments";

        var notPositive = await CodeAsync(() => client.PostJsonAsync(impairments, new { amount = 0, reason = "test" }));
        var future = await CodeAsync(() => client.PostJsonAsync(impairments, new { amount = 1, reason = "test", fiscal_year = 2027 }));
        var parent = await CodeAsync(() => client.PostJsonAsync($"{path}/goodwill/{holding}/impairments", new { amount = 1, reason = "test" }));
        using var empty = await client.PostJsonAsync(impairments, new { });
        var recorded = await DataAsync(() => client.PostJsonAsync(impairments, new { amount = "10", reason = "Market" }), HttpStatusCode.Created);
        var none = await DataAsync(() => client.GetAtAsync(path + "/goodwill"));
        _ = await DataAsync(() => client.PostJsonAsync(path + "/execute", new { }));
        var schedules = await DataAsync(() => client.GetAtAsync(path + "/goodwill"));

        Assert.Equal("impairment_amount_invalid", notPositive);
        Assert.Equal("impairment_year_invalid", future);
        Assert.Equal("node_not_found", parent);
        Assert.True((await empty.ReadJsonAsync()).HasError("reason"));
        Assert.Equal("10.0000", recorded.GetProperty("impairment").GetString());
        Assert.Equal(2026, recorded.GetProperty("fiscal_year").GetInt32());
        Assert.Equal(0, none.GetArrayLength());
        var rows = schedules[0].GetProperty("rows");
        var last = rows[rows.GetArrayLength() - 1];
        Assert.Equal("goodwill", schedules[0].GetProperty("kind").GetString());
        Assert.Equal("10.0000", last.GetProperty("impairment").GetString());
        Assert.Equal("Market", last.GetProperty("impairment_reason").GetString());
    }

    /// <summary>Finalizing and reopening need the finalize right, also when asked together with a run.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Finalizing_NeedsItsOwnRight()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("GcFin");
        using var http = client;
        var (path, holding, subsidiary) = await CreatePerimeterAsync(client, world.Parent);
        await ImportAsync(client, holding, subsidiary);
        using var writer = await factory.CreateBearerClientAsync(await AddUserAsync(world.Parent, TenantRoles.Member, "group_consolidation.write"));
        // Read-only roles cannot write at all, so the approver is a member who reads and finalizes
        using var approver = await factory.CreateBearerClientAsync(await AddUserAsync(world.Parent, TenantRoles.Member, "group_consolidation.read", "group_consolidation.finalize"));

        using var together = await writer.PostJsonAsync(path + "/execute", new { finalize = true });
        _ = await DataAsync(() => writer.PostJsonAsync(path + "/execute", new { }));
        using var finalize = await writer.PostJsonAsync(path + "/finalize", new { force = true });
        var finalized = await DataAsync(() => approver.PostJsonAsync(path + "/finalize", new { force = true }));
        using var reopen = await writer.PostJsonAsync(path + "/reopen", new { });
        var reopened = await DataAsync(() => approver.PostJsonAsync(path + "/reopen", new { }));

        Assert.Equal(HttpStatusCode.Forbidden, together.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, finalize.StatusCode);
        Assert.Equal("finalized", finalized.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, reopen.StatusCode);
        Assert.Equal("eliminated", reopened.GetProperty("status").GetString());
    }

    private static decimal Amount(JsonElement value) => decimal.Parse(value.GetString()!, System.Globalization.CultureInfo.InvariantCulture);

    private static object Stock(Guid seller, Guid buyer) => new
    {
        kind = "inventory",
        seller_node_id = seller,
        buyer_node_id = buyer,
        item_reference = "Widget",
        remaining_quantity = 10,
        unit_transfer_price = 5,
        remaining_value = (decimal?)null,
        seller_margin_pct = 40,
    };

    private Task<string> AddUserAsync(Guid tenant, string role, params string[] permissions) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var user = await TestData.AddUserAsync(ctx, $"gc-{Guid.NewGuid():N}@api.test", activeTenantId: tenant);
            _ = await TestData.AddMembershipAsync(ctx, tenant, user.Id, role, permissions);
            return user.Email!;
        });
}
