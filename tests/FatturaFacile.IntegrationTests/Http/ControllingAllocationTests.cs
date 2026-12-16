// <copyright file="ControllingAllocationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The overhead allocation rules and runs of the controlling module.</summary>
/// <param name="factory">The API host.</param>
public sealed class ControllingAllocationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Centers = "/api/v1/controlling/cost-centers";
    private const string Ledger = "/api/v1/controlling/analytical-ledger";
    private const string Rules = "/api/v1/controlling/allocation-rules";
    private const string Runs = "/api/v1/controlling/allocations";

    [Fact]
    public async Task Rules_AreManaged_AndValidated()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var source = await Create(client, Centers, new { code = "S", name = "Service", center_type = "auxiliary_service" });
        var target = await Create(client, Centers, new { code = "T", name = "Target", center_type = "production" });
        var rule = await Create(client, Rules, new { name = "Services", source_cost_center_id = source, driver_type = "fixed_percentage", recipients = new[] { new { type = "cost_center", id = target, weight = 100 } } });

        using var invalid = await client.PostAsJsonAsync(Rules, new { driver_type = "x", step_order = 100, recipients = new object[] { new { type = "x", weight = -1 }, new { type = "job", id = Guid.NewGuid() }, new { type = "cost_center", id = Guid.NewGuid() } } });
        using var itself = await client.PostAsJsonAsync(Rules, new { name = "Self", source_cost_center_id = source, driver_type = "headcount", recipients = new[] { new { type = "cost_center", id = source } } });
        using var wrongTypes = await client.PostAsJsonAsync(Rules, new { name = 1, recipients = "x" });
        using var changed = await client.PutAsJsonAsync($"{Rules}/{rule}", new { name = "Renamed", source_cost_center_id = source, driver_type = "headcount", step_order = 2, is_active = false, recipients = new[] { new { type = "cost_center", id = target, weight = 3 } } });
        using var list = await client.GetAtAsync(Rules);
        using var deleted = await client.DeleteAtAsync($"{Rules}/{rule}");
        using var missing = await client.DeleteAtAsync($"{Rules}/{rule}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, itself.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        var row = (await list.ReadJsonAsync()).GetProperty("data")[0];
        Assert.Equal("Renamed", row.GetProperty("name").GetString());
        Assert.Equal(3m, row.GetProperty("recipients")[0].GetProperty("weight").GetDecimal());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Runs_ArePreviewed_Posted_Reversed_AndReservedToTheRunners()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlRuns");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, producer) = await factory.AddMemberAsync(world.Tenant, "ctl-production", "production");
        using var production = await factory.CreateBearerClientAsync(producer);
        var source = await Create(client, Centers, new { code = "S", name = "Service", center_type = "auxiliary_service" });
        var target = await Create(client, Centers, new { code = "T", name = "Target", center_type = "production" });
        _ = await Create(client, Ledger, new { posting_date = "2027-03-10", nature_type = "opex", cost_center_id = source, amount = 90 });
        _ = await Create(client, Rules, new { name = "Services", source_cost_center_id = source, driver_type = "fixed_percentage", recipients = new[] { new { type = "cost_center", id = target, weight = 1 } } });
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            var fact = new SalesMarginFact { PostingDate = new DateOnly(2027, 3, 5), FiscalYear = 2027, FiscalMonth = 3, CostCenterId = Guid.Parse(target), NetRevenue = 500m, SecondContributionMargin = 200m };
            fact.AssignTenant(world.Tenant);
            _ = context.Add(fact);
            return await context.SaveChangesAsync();
        });
        var march = new { fiscal_year = 2027, fiscal_month = 3 };

        using var invalid = await client.PostAsJsonAsync($"{Runs}/preview", new { fiscal_month = 13 });
        using var preview = await client.PostAsJsonAsync($"{Runs}/preview", march);
        using var forbidden = await production.PostAsJsonAsync($"{Runs}/execute", march);
        using var nothing = await client.PostAsJsonAsync($"{Runs}/execute", new { fiscal_year = 2027, fiscal_month = 4 });
        using var executed = await client.PostAsJsonAsync($"{Runs}/execute", march);
        using var again = await client.PostAsJsonAsync($"{Runs}/execute", march);
        var run = (await executed.ReadJsonAsync()).GetProperty("data").Id();
        using var margins = await client.GetAtAsync("/api/v1/analytics/margins/summary?date_from=2027-03-01&date_to=2027-03-31&margin_tier=full_industrial");
        using var reversedByProduction = await production.PostAsJsonAsync($"{Runs}/{run}/reverse", new { });
        using var reversed = await client.PostAsJsonAsync($"{Runs}/{run}/reverse", new { });
        using var twice = await client.PostAsJsonAsync($"{Runs}/{run}/reverse", new { });
        using var unknown = await client.PostAsJsonAsync($"{Runs}/{Guid.NewGuid()}/reverse", new { });
        using var runs = await client.GetAtAsync(Runs);
        using var entries = await client.GetAtAsync($"{Ledger}?allocation_run_id={run}");
        using var afterwards = await client.GetAtAsync("/api/v1/analytics/margins/summary?date_from=2027-03-01&date_to=2027-03-31");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(90m, Number((await preview.ReadJsonAsync()).GetProperty("data"), "total_allocated"));
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, nothing.StatusCode);
        Assert.Equal(HttpStatusCode.Created, executed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal(110m, Number((await margins.ReadJsonAsync()).GetProperty("data").GetProperty("totals"), "margin"));
        Assert.Equal(HttpStatusCode.Forbidden, reversedByProduction.StatusCode);
        Assert.Equal(HttpStatusCode.OK, reversed.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("reversed", (await runs.ReadJsonAsync()).GetProperty("data")[0].GetProperty("status").GetString());
        Assert.Equal(4, (await entries.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0m, Number((await afterwards.ReadJsonAsync()).GetProperty("data").GetProperty("totals"), "allocated_overheads"));
    }

    private static async Task<string> Create(HttpClient client, string path, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static decimal Number(JsonElement element, string name) => element.GetProperty(name).GetDecimal();
}
