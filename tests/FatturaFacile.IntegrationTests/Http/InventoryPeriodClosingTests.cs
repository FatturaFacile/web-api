// <copyright file="InventoryPeriodClosingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InventoryPeriodClosingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InventoryTestSupport.Root + "/period-closings";

    [Fact]
    public async Task Close_FreezesTheValuation_PostsTheLedgerDifference_AndShowsTheLines()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = PeriodOf(1);

        using var closed = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        var made = (await closed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1, made.GetArrayLength());
        var closing = made[0];
        Assert.Equal(period, closing.GetProperty("period").GetString());
        Assert.Equal("closed", closing.GetProperty("status").GetString());
        Assert.Equal(1, closing.GetProperty("version").GetInt32());
        Assert.Equal(1, closing.GetProperty("items_count").GetInt32());
        Assert.Equal("500.0000", closing.GetProperty("total_quantity").GetString());
        Assert.Equal("1000.00", closing.GetProperty("total_valuation").GetString());
        Assert.Equal(DateOnly.FromDateTime(MonthEnd(1)).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture), closing.GetProperty("period_end").GetString());
        Assert.StartsWith("WH-", closing.GetProperty("warehouse").GetProperty("code").GetString(), StringComparison.Ordinal);
        var ledger = closing.GetProperty("ledger");
        Assert.Equal("0.00", ledger.GetProperty("inventory_balance").GetString());
        Assert.Equal("1000.00", ledger.GetProperty("adjustment").GetString());
        Assert.Equal(JsonValueKind.String, ledger.GetProperty("journal_entry_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, closing.GetProperty("lines").ValueKind);

        using var shown = await owner.GetAtAsync($"{Root}/{closing.GetProperty("id").GetString()}");
        Assert.Equal(HttpStatusCode.OK, shown.StatusCode);
        var line = (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("lines")[0];
        Assert.StartsWith("SKU-A-", line.GetProperty("sku").GetString(), StringComparison.Ordinal);
        Assert.Equal("Item A", line.GetProperty("name").GetString());
        Assert.Equal("500.0000", line.GetProperty("quantity_on_hand").GetString());
        Assert.Equal("2.0000", line.GetProperty("unit_cost").GetString());
        Assert.Equal("1000.00", line.GetProperty("total_valuation").GetString());
        Assert.False(string.IsNullOrEmpty(line.GetProperty("valuation_method").GetString()));
    }

    [Fact]
    public async Task Close_RefusesAPeriodThatIsClosedAlready_OrThatHasNotEnded()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = PeriodOf(1);
        using var first = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });

        using var again = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });
        using var future = await owner.PostAsJsonAsync(Root, new { period = "2099-12" });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("inventory_period_already_closed", (await again.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, future.StatusCode);

        // As in the legacy service, a month can be closed from its last day on: only before that day is it still running
        var today = DateTime.UtcNow;
        if (today.AddDays(1).Month == today.Month)
        {
            using var running = await owner.PostAsJsonAsync(Root, new { period = PeriodOf(0), warehouse_id = stock.Warehouse });
            Assert.Equal(HttpStatusCode.UnprocessableEntity, running.StatusCode);
            Assert.Equal("inventory_period_not_ended", (await running.ReadJsonAsync()).GetProperty("code").GetString());
        }
    }

    [Fact]
    public async Task Close_ValidatesTheBody()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await owner.PostAsJsonAsync(Root, new { });
        using var malformed = await owner.PostAsJsonAsync(Root, new { period = "2026-13", warehouse_id = Guid.NewGuid() });
        using var typed = await owner.PostAsJsonAsync(Root, new { period = 5, warehouse_id = "nope" });

        foreach (var response in new[] { empty, malformed, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        Assert.True((await empty.ReadJsonAsync()).GetProperty("errors").TryGetProperty("period", out _));
        var errors = (await malformed.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("period", out _));
        Assert.True(errors.TryGetProperty("warehouse_id", out _));
    }

    [Fact]
    public async Task Close_WithoutAWarehouse_ClosesEveryActiveWarehouseOnce_AndReconcilesTheLedgerAtTheEnd()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        _ = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = PeriodOf(1);

        using var all = await owner.PostAsJsonAsync(Root, new { period });
        using var repeated = await owner.PostAsJsonAsync(Root, new { period });
        using var listed = await owner.GetAtAsync($"{Root}?period={period}&status=closed&per_page=10");

        Assert.Equal(HttpStatusCode.Created, all.StatusCode);
        var made = (await all.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, made.GetArrayLength());
        using var reread = await owner.GetAtAsync($"{Root}?period={period}");
        var rows = (await reread.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(2, rows.Count);
        Assert.All(rows, row =>
        {
            Assert.Equal("2000.00", row.GetProperty("ledger").GetProperty("adjustment").GetString());
            Assert.Equal("0.00", row.GetProperty("ledger").GetProperty("inventory_balance").GetString());
        });
        Assert.Single(rows.Select(r => r.GetProperty("ledger").GetProperty("journal_entry_id").GetString()).Distinct());

        Assert.Equal(HttpStatusCode.OK, repeated.StatusCode);
        Assert.Equal(0, (await repeated.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task Close_OfAnEmptyWarehouse_PostsNothing()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var warehouse = await AddWarehouseAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var closed = await owner.PostAsJsonAsync(Root, new { period = PeriodOf(1), warehouse_id = warehouse });

        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);
        var closing = (await closed.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(0, closing.GetProperty("items_count").GetInt32());
        Assert.Equal("0.00", closing.GetProperty("total_valuation").GetString());
        Assert.Equal("0.00", closing.GetProperty("ledger").GetProperty("inventory_balance").GetString());
        Assert.Equal("0.00", closing.GetProperty("ledger").GetProperty("adjustment").GetString());
        Assert.Equal(JsonValueKind.Null, closing.GetProperty("ledger").GetProperty("journal_entry_id").ValueKind);
    }

    [Fact]
    public async Task Close_RefusesToPost_WhenTheLedgerHasNoOpenPeriodForTheDate()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var refused = await owner.PostAsJsonAsync(Root, new { period = PeriodOf(1), warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("inventory_period_ledger_locked", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Reopen_RecordsTheReason_ThenALaterClosingPostsOnlyTheDifference()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = PeriodOf(1);
        using var closed = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });
        var first = (await closed.ReadJsonAsync()).GetProperty("data")[0];
        var id = first.GetProperty("id").GetString();
        var firstJournal = first.GetProperty("ledger").GetProperty("journal_entry_id").GetString();

        using var reopened = await owner.PostAsJsonAsync($"{Root}/{id}/reopen", new { reason = "Late goods receipt" });
        using var reopenedAgain = await owner.PostAsJsonAsync($"{Root}/{id}/reopen", new { reason = "Late goods receipt" });
        using var closedAgain = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.OK, reopened.StatusCode);
        var data = (await reopened.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("reopened", data.GetProperty("status").GetString());
        Assert.Equal("Late goods receipt", data.GetProperty("reopen_reason").GetString());
        Assert.Equal(JsonValueKind.String, data.GetProperty("reopened_at").ValueKind);
        Assert.Equal(JsonValueKind.String, data.GetProperty("reopened_by").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, reopenedAgain.StatusCode);
        Assert.Equal("inventory_period_closing_not_closed", (await reopenedAgain.ReadJsonAsync()).GetProperty("code").GetString());

        Assert.Equal(HttpStatusCode.Created, closedAgain.StatusCode);
        var second = (await closedAgain.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(id, second.GetProperty("id").GetString());
        Assert.Equal(2, second.GetProperty("version").GetInt32());
        Assert.Equal(JsonValueKind.Null, second.GetProperty("reopen_reason").ValueKind);
        Assert.Equal("1000.00", second.GetProperty("ledger").GetProperty("inventory_balance").GetString());
        Assert.Equal("0.00", second.GetProperty("ledger").GetProperty("adjustment").GetString());
        Assert.Equal(firstJournal, second.GetProperty("ledger").GetProperty("journal_entry_id").GetString());
    }

    [Fact]
    public async Task Close_AfterStockLeaves_PostsTheDifferenceToTheLossAccount()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = PeriodOf(1);
        using var closed = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });
        var first = (await closed.ReadJsonAsync()).GetProperty("data")[0];
        using var reopened = await owner.PostAsJsonAsync($"{Root}/{first.GetProperty("id").GetString()}/reopen", new { reason = "Pick not booked" });
        using var generated = await owner.PostAsJsonAsync(InventoryTestSupport.Root + "/pick-lists", new { warehouse_id = stock.Warehouse, items = new[] { new { stock_item_id = stock.ItemA, quantity = 5 } } });
        var list = (await generated.ReadJsonAsync()).GetProperty("data");
        using var picked = await owner.PostAsJsonAsync($"{InventoryTestSupport.Root}/pick-lists/{list.GetProperty("id").GetString()}/lines/{list.GetProperty("lines")[0].GetProperty("id").GetString()}/confirm", new { quantity = 5 });
        Assert.Equal(HttpStatusCode.OK, picked.StatusCode);

        using var closedAgain = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.Created, closedAgain.StatusCode);
        var second = (await closedAgain.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal("990.00", second.GetProperty("total_valuation").GetString());
        Assert.Equal("1000.00", second.GetProperty("ledger").GetProperty("inventory_balance").GetString());
        Assert.Equal("-10.00", second.GetProperty("ledger").GetProperty("adjustment").GetString());
        Assert.NotEqual(first.GetProperty("ledger").GetProperty("journal_entry_id").GetString(), second.GetProperty("ledger").GetProperty("journal_entry_id").GetString());
    }

    [Fact]
    public async Task Reopen_OnlyTheLatestClosedPeriodOfAWarehouse()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(2), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var earlier = await owner.PostAsJsonAsync(Root, new { period = PeriodOf(2), warehouse_id = stock.Warehouse });
        using var later = await owner.PostAsJsonAsync(Root, new { period = PeriodOf(1), warehouse_id = stock.Warehouse });
        var earlierId = (await earlier.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();
        var laterId = (await later.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();

        using var blocked = await owner.PostAsJsonAsync($"{Root}/{earlierId}/reopen", new { reason = "Needs a fix" });
        using var latest = await owner.PostAsJsonAsync($"{Root}/{laterId}/reopen", new { reason = "Needs a fix" });
        using var now = await owner.PostAsJsonAsync($"{Root}/{earlierId}/reopen", new { reason = "Needs a fix" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, blocked.StatusCode);
        Assert.Equal("inventory_period_later_closed", (await blocked.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, latest.StatusCode);
        Assert.Equal(HttpStatusCode.OK, now.StatusCode);
    }

    [Fact]
    public async Task Reopen_ValidatesTheReason_AndReportsUnknownClosings()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var unknown = Guid.NewGuid();

        using var missing = await owner.PostAsJsonAsync($"{Root}/{unknown}/reopen", new { });
        using var short5 = await owner.PostAsJsonAsync($"{Root}/{unknown}/reopen", new { reason = "no" });
        using var tooLong = await owner.PostAsJsonAsync($"{Root}/{unknown}/reopen", new { reason = new string('x', 1001) });
        using var notFound = await owner.PostAsJsonAsync($"{Root}/{unknown}/reopen", new { reason = "A proper reason" });
        using var shown = await owner.GetAtAsync($"{Root}/{unknown}");

        foreach (var response in new[] { missing, short5, tooLong })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).GetProperty("errors").TryGetProperty("reason", out _));
        }

        Assert.Equal(HttpStatusCode.NotFound, notFound.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
    }

    [Fact]
    public async Task List_FiltersByPeriodWarehouseAndStatus_AndValidatesTheFilters()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var period = PeriodOf(1);
        using var closed = await owner.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });
        Assert.Equal(HttpStatusCode.Created, closed.StatusCode);

        using var all = await owner.GetAtAsync(Root);
        using var byPeriod = await owner.GetAtAsync($"{Root}?period={period}");
        using var otherPeriod = await owner.GetAtAsync($"{Root}?period=2000-01");
        using var byWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={stock.Warehouse}");
        using var otherWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id={Guid.NewGuid()}");
        using var reopened = await owner.GetAtAsync($"{Root}?status=reopened");
        using var badPeriod = await owner.GetAtAsync($"{Root}?period=nope");
        using var badStatus = await owner.GetAtAsync($"{Root}?status=weird");
        using var badWarehouse = await owner.GetAtAsync($"{Root}?warehouse_id=nope");

        Assert.Equal(1, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byPeriod.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherPeriod.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await byWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await otherWarehouse.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await reopened.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badPeriod.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badStatus.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badWarehouse.StatusCode);
    }

    [Fact]
    public async Task Permissions_AdminsAndGrantedMembersMayClose_OthersAreRefused()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var stock = await factory.SeedStockAsync(world.Tenant);
        var writer = await factory.AddWriterAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var admin = await factory.CreateBearerClientAsync(stock.AdminEmail);
        using var member = await factory.CreateBearerClientAsync(writer);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        var period = PeriodOf(1);

        using var byMember = await member.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });
        using var byReader = await reader.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });
        using var byAdmin = await admin.PostAsJsonAsync(Root, new { period, warehouse_id = stock.Warehouse });
        var id = (await byAdmin.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();
        using var reopenByMember = await member.PostAsJsonAsync($"{Root}/{id}/reopen", new { reason = "Please reopen" });
        using var listByReader = await reader.GetAtAsync(Root);
        using var listByDenied = await denied.GetAtAsync(Root);
        using var showByMember = await member.GetAtAsync($"{Root}/{id}");

        Assert.Equal(HttpStatusCode.Forbidden, byMember.StatusCode);
        Assert.Equal("inventory_period_close_denied", (await byMember.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Created, byAdmin.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, reopenByMember.StatusCode);
        Assert.Equal("inventory_period_reopen_denied", (await reopenByMember.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, listByReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, listByDenied.StatusCode);
        Assert.Equal(HttpStatusCode.OK, showByMember.StatusCode);
    }

    [Fact]
    public async Task Closings_AreIsolatedPerTenant()
    {
        var world = await factory.SeedInventoryWorldAsync("Period");
        var other = await factory.SeedInventoryWorldAsync("Other");
        var stock = await factory.SeedStockAsync(world.Tenant);
        _ = await factory.SeedPostingLedgerAsync(world.Tenant, YearOf(1), YearOf(1));
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        using var closed = await owner.PostAsJsonAsync(Root, new { period = PeriodOf(1), warehouse_id = stock.Warehouse });
        var id = (await closed.ReadJsonAsync()).GetProperty("data")[0].GetProperty("id").GetString();

        using var shown = await stranger.GetAtAsync($"{Root}/{id}");
        using var reopened = await stranger.PostAsJsonAsync($"{Root}/{id}/reopen", new { reason = "Not mine at all" });
        using var listed = await stranger.GetAtAsync(Root);
        using var crossWarehouse = await stranger.PostAsJsonAsync(Root, new { period = PeriodOf(1), warehouse_id = stock.Warehouse });

        Assert.Equal(HttpStatusCode.NotFound, shown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, reopened.StatusCode);
        Assert.Equal(0, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, crossWarehouse.StatusCode);
    }

    private static DateTime MonthStart(int monthsBack)
    {
        var today = DateTime.UtcNow;
        return new DateTime(today.Year, today.Month, 1, 0, 0, 0, DateTimeKind.Utc).AddMonths(-monthsBack);
    }

    private static DateTime MonthEnd(int monthsBack) => MonthStart(monthsBack).AddMonths(1).AddDays(-1);

    private static string PeriodOf(int monthsBack) => MonthStart(monthsBack).ToString("yyyy-MM", CultureInfo.InvariantCulture);

    private static int YearOf(int monthsBack) => MonthStart(monthsBack).Year;

    private Task<Guid> AddWarehouseAsync(Guid tenantId) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var warehouse = new Warehouse($"EMPTY-{Guid.NewGuid():N}"[..14], "Empty warehouse");
            warehouse.AssignTenant(tenantId);
            _ = ctx.Warehouses.Add(warehouse);
            _ = await ctx.SaveChangesAsync();
            return warehouse.Id;
        });
}
