// <copyright file="AgentCommissionsLedgerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsLedgerTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Ledger = AgentCommissionsTestSupport.Root + "/ledger";

    [Fact]
    public async Task TheLedger_IsListedNewestFirst_WithTheTotalsOfTheWholeSelection()
    {
        var (_, sales, _) = await SeedAsync("LedgerList");
        using var guard = sales;

        using var response = await sales.GetAtAsync(Ledger);
        var body = await response.ReadJsonAsync();
        var rows = body.GetProperty("data").EnumerateArray().ToList();
        var meta = body.GetProperty("meta");
        var totals = meta.GetProperty("totals");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(["L-002", "L-001", "L-003"], rows.Select(r => r.GetProperty("invoice_number").GetString()));
        Assert.Equal(["Bruno", "Anna", "Carla"], rows.Select(r => r.GetProperty("agent_name").GetString()));
        Assert.Equal(["30.00", "55.00", "30.00"], rows.Select(r => r.GetProperty("commission_amount").GetString()));
        Assert.Equal(["eligible", "eligible", "pending_collection"], rows.Select(r => r.GetProperty("status").GetString()));
        Assert.False(rows[0].TryGetProperty("movements", out _));
        Assert.Equal(1, meta.GetProperty("current_page").GetInt32());
        Assert.Equal(1, meta.GetProperty("last_page").GetInt32());
        Assert.Equal(25, meta.GetProperty("per_page").GetInt32());
        Assert.Equal(3, meta.GetProperty("total").GetInt32());
        Assert.Equal("115.00", totals.GetProperty("commission").GetString());
        Assert.Equal("85.00", totals.GetProperty("eligible").GetString());
        Assert.Equal("0.00", totals.GetProperty("settled").GetString());
        Assert.Equal("30.00", totals.GetProperty("blocked").GetString());
    }

    [Fact]
    public async Task TheLedger_IsFilteredAndSearched()
    {
        var (_, sales, annaProfile) = await SeedAsync("LedgerFilter");
        using var guard = sales;

        var byAgent = await Numbers(sales, $"?agent_profile_id={annaProfile}");
        var byBasis = await Numbers(sales, "?accrual_basis=collected");
        var byStatus = await Numbers(sales, "?status=pending_collection");
        var byPeriod = await Numbers(sales, "?from=2026-03-01&to=2026-03-31");
        var fromOnly = await Numbers(sales, "?from=2026-04-01");
        var toOnly = await Numbers(sales, "?to=2026-02-28");
        var bySearch = await Numbers(sales, "?search=L-002");
        var blank = await Numbers(sales, "?search=&status=&accrual_basis=&from=&to=&agent_profile_id=");
        using var nothing = await sales.GetAtAsync(Ledger + "?search=zzzzzz");
        var empty = await nothing.ReadJsonAsync();

        Assert.Equal(["L-001"], byAgent);
        Assert.Equal(["L-003"], byBasis);
        Assert.Equal(["L-003"], byStatus);
        Assert.Equal(["L-001"], byPeriod);
        Assert.Equal(["L-002"], fromOnly);
        Assert.Equal(["L-003"], toOnly);
        Assert.Equal(["L-002"], bySearch);
        Assert.Equal(3, blank.Length);
        Assert.Empty(empty.GetProperty("data").EnumerateArray());
        Assert.Equal(1, empty.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal("0.00", empty.GetProperty("meta").GetProperty("totals").GetProperty("commission").GetString());
    }

    [Fact]
    public async Task TheLedger_IsPaged()
    {
        var (_, sales, _) = await SeedAsync("LedgerPaging");
        using var guard = sales;

        using var firstPage = await sales.GetAtAsync(Ledger + "?per_page=2");
        using var secondPage = await sales.GetAtAsync(Ledger + "?per_page=2&page=2");
        using var beyond = await sales.GetAtAsync(Ledger + "?per_page=2&page=9");
        var first = await firstPage.ReadJsonAsync();
        var second = await secondPage.ReadJsonAsync();
        var last = await beyond.ReadJsonAsync();

        Assert.Equal(2, first.GetProperty("data").GetArrayLength());
        Assert.Equal(2, first.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal(3, first.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, second.GetProperty("data").GetArrayLength());
        Assert.Equal(2, second.GetProperty("meta").GetProperty("current_page").GetInt32());
        Assert.Equal("115.00", second.GetProperty("meta").GetProperty("totals").GetProperty("commission").GetString());
        Assert.Equal(0, last.GetProperty("data").GetArrayLength());
        Assert.Equal(9, last.GetProperty("meta").GetProperty("current_page").GetInt32());
    }

    [Fact]
    public async Task TheFilters_AreValidated()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("LedgerValidation");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);

        using var bad = await sales.GetAtAsync(Ledger + "?agent_profile_id=x&accrual_basis=y&from=junk&to=junk&per_page=500&search=" + new string('x', 61) + "&status=" + new string('s', 31));
        using var text = await sales.GetAtAsync(Ledger + "?per_page=abc");
        using var zero = await sales.GetAtAsync(Ledger + "?per_page=0");
        var body = await bad.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
        foreach (var key in new[] { "agent_profile_id", "accrual_basis", "from", "to", "per_page", "search", "status" })
        {
            Assert.True(body.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, text.StatusCode);
        Assert.True((await text.ReadJsonAsync()).HasError("per_page"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
    }

    [Fact]
    public async Task AnEntry_IsShownWithItsMovements_AndWhatIsSettled()
    {
        var (world, sales, _) = await SeedAsync("LedgerShow");
        using var guard = sales;
        var entry = (await factory.LedgerOfAsync(world.Tenant)).Single(e => e.CommissionAmount == 55.00m);
        await factory.SettleEntryAsync(entry.Id, 20m);

        using var response = await sales.GetAtAsync($"{Ledger}/{entry.Id}");
        var shown = (await response.ReadJsonAsync()).GetProperty("data");
        using var list = await sales.GetAtAsync(Ledger);
        var totals = (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("totals");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(entry.Id.ToString(), shown.Id());
        Assert.Equal("L-001", shown.GetProperty("invoice_number").GetString());
        Assert.Equal("2026-03-10", shown.GetProperty("invoice_date").GetString());
        Assert.Equal("1000.00", shown.GetProperty("base_amount").GetString());
        Assert.Equal("5.5000", shown.GetProperty("rate").GetString());
        Assert.Equal("55.00", shown.GetProperty("effective_amount").GetString());
        Assert.Equal("20.00", shown.GetProperty("settled_amount").GetString());
        Assert.Equal("35.00", shown.GetProperty("payable_amount").GetString());
        Assert.Equal("0.00", shown.GetProperty("blocked_amount").GetString());
        Assert.Equal("CHF", shown.GetProperty("currency").GetString());
        Assert.Equal("invoiced", shown.GetProperty("accrual_basis").GetString());
        var movement = Assert.Single(shown.GetProperty("movements").EnumerateArray());
        Assert.Equal("accrual", movement.GetProperty("kind").GetString());
        Assert.Equal("55.00", movement.GetProperty("amount").GetString());
        Assert.Equal("2026-03-10", movement.GetProperty("occurred_on").GetString());
        Assert.Equal("20.00", totals.GetProperty("settled").GetString());
    }

    [Fact]
    public async Task AnEntryOfAnotherCompany_IsNotFound_AndTheLedgerIsPerCompany()
    {
        var (world, sales, _) = await SeedAsync("LedgerTenant");
        using var guard = sales;
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var entry = (await factory.LedgerOfAsync(world.Tenant))[0];

        using var theirs = await foreign.GetAtAsync($"{Ledger}/{entry.Id}");
        using var missing = await sales.GetAtAsync($"{Ledger}/{Guid.CreateVersion7()}");
        using var theirList = await foreign.GetAtAsync(Ledger);

        Assert.Equal(HttpStatusCode.NotFound, theirs.StatusCode);
        Assert.Equal("agent_commissions_entry_not_found", await theirs.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(0, (await theirList.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task TheLedger_IsReadableByTheReadRolesOnly()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("LedgerAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (_, settleOnly) = await factory.AddMemberAsync(world.Tenant, "settle", "member", "agent_commissions.settle");
        using var settle = await factory.CreateBearerClientAsync(settleOnly);

        using var byReader = await reader.GetAtAsync(Ledger);
        using var bySettle = await settle.GetAtAsync(Ledger);

        Assert.Equal(HttpStatusCode.OK, byReader.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, bySettle.StatusCode);
        Assert.Equal("module_access_denied", await bySettle.ProblemCodeAsync());
    }

    private static async Task<string[]> Numbers(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync(Ledger + query);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.ReadJsonAsync();
        return [.. body.GetProperty("data").EnumerateArray().Select(r => r.GetProperty("invoice_number").GetString()!)];
    }

    private async Task<(AgentCommissionsWorld World, HttpClient Sales, Guid AnnaProfile)> SeedAsync(string label)
    {
        var world = await factory.SeedAgentCommissionsWorldAsync(label);
        var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var customer = Guid.Parse(await sales.CreateCustomerAsync());
        var anna = await sales.CreateAgentAsync(world.Anna, ("default_rate", 5.5));
        _ = await sales.CreateAgentAsync(world.Bruno, ("fiscal_regime", "none"));
        _ = await sales.CreateAgentAsync(world.Carla, ("fiscal_regime", "none"), ("accrual_basis", "collected"));
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Anna, new DateOnly(2026, 3, 10), [1000m], new AgentInvoiceOptions { Number = "L-001" });
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Bruno, new DateOnly(2026, 4, 20), [400m], new AgentInvoiceOptions { Number = "L-002" });
        _ = await factory.SeedAgentInvoiceAsync(world.Tenant, customer, world.Carla, new DateOnly(2026, 2, 10), [1000m], new AgentInvoiceOptions { Number = "L-003" });
        using var sync = await sales.PostAsJsonAsync(AgentCommissionsTestSupport.Root + "/sync", new { from = "2026-01-01", to = "2026-12-31" });
        Assert.Equal(HttpStatusCode.OK, sync.StatusCode);
        Assert.All(await factory.LedgerOfAsync(world.Tenant), e => Assert.NotEqual(string.Empty, e.Status));
        return (world, sales, Guid.Parse(anna.Id()));
    }
}
