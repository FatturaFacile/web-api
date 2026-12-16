// <copyright file="ControllingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The cost centers, jobs, analytical ledger and working capital ratios of the controlling module.</summary>
/// <param name="factory">The API host.</param>
public sealed class ControllingTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Centers = "/api/v1/controlling/cost-centers";
    private const string Jobs = "/api/v1/controlling/jobs";
    private const string Ledger = "/api/v1/controlling/analytical-ledger";
    private const string Kpis = "/api/v1/analytics/financial-kpis";

    [Fact]
    public async Task CostCenters_AreManaged_AndKeptAsATree()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlCenters");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var root = await Create(client, Centers, new { code = "R", name = "Root", center_type = "production" });
        var child = await Create(client, Centers, new { code = "C", name = "Child", center_type = "commercial", parent_id = root, valid_from = "2027-01-01", valid_to = "2027-12-31" });
        using var duplicate = await client.PostAsJsonAsync(Centers, new { code = "R", name = "Again", center_type = "production" });
        using var invalid = await client.PostAsJsonAsync(Centers, new { code = 1, center_type = "other", parent_id = Guid.NewGuid() });
        using var cycle = await client.PutAsJsonAsync($"{Centers}/{root}", new { code = "R", name = "Root", center_type = "production", parent_id = child });
        using var changed = await client.PutAsJsonAsync($"{Centers}/{child}", new { code = "C", name = "Sales", center_type = "commercial", is_active = false });
        using var shown = await client.GetAtAsync($"{Centers}/{child}");
        using var list = await client.GetAtAsync(Centers);
        using var withChildren = await client.DeleteAtAsync($"{Centers}/{root}");
        using var deleted = await client.DeleteAtAsync($"{Centers}/{child}");
        using var missing = await client.GetAtAsync($"{Centers}/{child}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cycle.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal("Sales", Text((await shown.ReadJsonAsync()).GetProperty("data"), "name"));
        Assert.Equal(2, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, withChildren.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Jobs_Ledger_Tree_AndProfitAndLoss_AreConsistent()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlJobs");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var center = await Create(client, Centers, new { code = "P", name = "Plant", center_type = "production" });
        var job = await Create(client, Jobs, new { code = "J1", name = "Order", status = "in_progress", customer_id = world.Supplier, cost_center_id = center, contract_value = 1000, estimated_cost_budget = 600, start_date = "2027-01-01", end_date = "2027-06-30" });

        _ = await Create(client, Ledger, new { posting_date = "2027-03-01", nature_type = "revenue", cost_center_id = center, job_id = job, amount = 500 });
        _ = await Create(client, Ledger, new { posting_date = "2027-03-02", nature_type = "direct_labor", cost_center_id = center, job_id = job, amount = 200, quantity = 8, account_code = "4000", description = "Work" });
        _ = await Create(client, Ledger, new { posting_date = "2027-04-02", nature_type = "direct_material", job_id = job, amount = 100 });
        using var badEntry = await client.PostAsJsonAsync(Ledger, new { nature_type = "gift", cost_center_id = Guid.NewGuid(), job_id = Guid.NewGuid() });
        using var all = await client.GetAtAsync(Ledger);
        using var filtered = await client.GetAtAsync($"{Ledger}?date_from=2027-03-01&date_to=2027-03-31&fiscal_year=2027&fiscal_month=3&job_id={job}&cost_center_id={center}&nature_type=direct_labor&source_type=manual_analytical");
        using var badFilter = await client.GetAtAsync($"{Ledger}?fiscal_month=13&date_from=x&job_id=x&nature_type=x");
        using var pnl = await client.GetAtAsync($"{Jobs}/{job}/pnl");
        using var tree = await client.GetAtAsync($"{Centers}?view=tree&fiscal_year=2027");
        using var badTree = await client.GetAtAsync($"{Centers}?view=tree");
        using var jobs = await client.GetAtAsync($"{Jobs}?status=in_progress&cost_center_id={center}");
        using var badJobs = await client.GetAtAsync($"{Jobs}?status=x");
        using var changed = await client.PutAsJsonAsync($"{Jobs}/{job}", new { code = "J1", name = "Order 2", status = "completed" });
        using var badJob = await client.PostAsJsonAsync(Jobs, new { code = "J1", customer_id = Guid.NewGuid(), cost_center_id = Guid.NewGuid(), contract_value = -1 });
        using var shown = await client.GetAtAsync($"{Jobs}/{job}");
        using var deleted = await client.DeleteAtAsync($"{Jobs}/{job}");
        using var missingPnl = await client.GetAtAsync($"{Jobs}/{job}/pnl");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badEntry.StatusCode);
        Assert.Equal(3, (await all.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
        var figures = (await pnl.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((500m, 300m, 200m, 8m), (Number(figures, "invoiced_to_date"), Number(figures, "actual_cost"), Number(figures, "actual_margin"), Number(figures, "labor_hours")));
        var node = (await tree.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal(300m, Number(node.GetProperty("rollup"), "net_result"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badTree.StatusCode);
        Assert.Equal(1, (await jobs.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badJobs.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badJob.StatusCode);
        Assert.Equal("completed", Text((await shown.ReadJsonAsync()).GetProperty("data"), "status"));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPnl.StatusCode);
    }

    [Fact]
    public async Task Snapshots_AreEnteredByHand_ReplacedPerDate_AndReportedAsRatios()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlKpis");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var empty = await client.GetAtAsync(Kpis);
        using var january = await client.PostAsJsonAsync($"{Kpis}/snapshots", Manual("2027-01-31", 100));
        using var february = await client.PostAsJsonAsync($"{Kpis}/snapshots", Manual("2027-02-28", 200));
        using var replaced = await client.PostAsJsonAsync($"{Kpis}/snapshots", Manual("2027-02-28", 300));
        using var invalid = await client.PostAsJsonAsync($"{Kpis}/snapshots", new { mode = "manual" });
        using var report = await client.GetAtAsync($"{Kpis}?as_of=2027-12-31&months=6");
        using var badQuery = await client.GetAtAsync($"{Kpis}?months=40&as_of=x");

        Assert.Equal(JsonValueKind.Null, (await empty.ReadJsonAsync()).GetProperty("data").GetProperty("current").ValueKind);
        Assert.Equal(HttpStatusCode.Created, january.StatusCode);
        Assert.Equal(HttpStatusCode.Created, february.StatusCode);
        Assert.Equal(HttpStatusCode.Created, replaced.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        var data = (await report.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(2, data.GetProperty("history").GetArrayLength());
        Assert.Equal(300m, Number(data.GetProperty("current"), "accounts_receivable"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badQuery.StatusCode);
    }

    [Fact]
    public async Task Snapshot_IsComputedFromTheBooks()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlBooks");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var invoice = new Invoice(world.Supplier, "CTL-1", InvoiceTypes.Standard, today, "CHF");
            invoice.AssignTenant(world.Tenant);
            invoice.SetTotals(100m, 0m, 100m, 0m, 100m);
            invoice.Issue(DateTime.UtcNow, null);
            var bill = new PassiveInvoice(world.Supplier, "CTL-B1", today);
            bill.AssignTenant(world.Tenant);
            bill.SetAmounts(40m, 40m, 0m, 0m, 0m, 0m);
            var account = new BankAccount("Books bank", "CH9300762011623852957");
            account.AssignTenant(world.Tenant);
            var movement = new StockMovement(null, StockMovement.In, 3m);
            movement.AssignTenant(world.Tenant);
            movement.Document(5m, null, null, null);
            var fact = new SalesMarginFact { PostingDate = today, FiscalYear = today.Year, FiscalMonth = today.Month, DirectCogsAmount = 12m };
            fact.AssignTenant(world.Tenant);
            context.AddRange(invoice, bill, account, movement, fact);
            return await context.SaveChangesAsync();
        });

        using var computed = await client.PostAsJsonAsync($"{Kpis}/snapshots", new { snapshot_date = today.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) });

        Assert.Equal(HttpStatusCode.Created, computed.StatusCode);
        var data = (await computed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((100m, 40m, 15m, 75m), (Number(data, "accounts_receivable_balance"), Number(data, "accounts_payable_balance"), Number(data, "inventory_valuation_balance"), Number(data, "net_working_capital")));
    }

    private static object Manual(string date, int receivables) =>
        new { snapshot_date = date, mode = "manual", accounts_receivable_balance = receivables, accounts_payable_balance = 50, inventory_valuation_balance = 25, credit_sales_period = 1000, cogs_period = 500 };

    private static async Task<string> Create(HttpClient client, string path, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id().ToString()!;
    }

    private static string? Text(JsonElement element, string name) => element.GetProperty(name).GetString();

    private static decimal Number(JsonElement element, string name) => element.GetProperty(name).GetDecimal();
}
