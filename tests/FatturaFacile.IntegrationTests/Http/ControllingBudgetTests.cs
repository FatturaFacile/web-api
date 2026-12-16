// <copyright file="ControllingBudgetTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The budgets and the variance analysis of the controlling module.</summary>
/// <param name="factory">The API host.</param>
public sealed class ControllingBudgetTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Budgets = "/api/v1/budgets";
    private const string Centers = "/api/v1/controlling/cost-centers";
    private const string Ledger = "/api/v1/controlling/analytical-ledger";
    private const string Variance = "/api/v1/analytics/variance";

    [Fact]
    public async Task Plans_AreManaged_AndMoveThroughTheWorkflow()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlBudgets");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, producer) = await factory.AddMemberAsync(world.Tenant, "ctl-budget-production", "production");
        using var production = await factory.CreateBearerClientAsync(producer);
        var plan = await Create(client, Budgets, new { code = "B27", name = "Budget 2027", fiscal_year = 2027, currency_code = "chf" });

        using var invalid = await client.PostAsJsonAsync(Budgets, new { code = "B27", fiscal_year = 1999, plan_type = "x", currency_code = "E", cutoff_month = 13 });
        using var lines = await client.PutAsJsonAsync($"{Budgets}/{plan}/lines/bulk", new { lines = new object[] { new { nature_type = "revenue", annual_total = 1200, target_quantity = 12, country_code = "ch" }, new { nature_type = "opex", month_01 = 10, month_02 = 20 }, new { nature_type = "direct_labor", annual_total = 100, distribution_driver = "custom_weights", weights = new[] { 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 } } } });
        using var noLines = await client.PutAsJsonAsync($"{Budgets}/{plan}/lines/bulk", new { lines = Array.Empty<object>() });
        using var badLines = await client.PutAsJsonAsync($"{Budgets}/{plan}/lines/bulk", new { lines = new object[] { new { cost_center_id = Guid.NewGuid(), job_id = Guid.NewGuid(), weights = new[] { 1 }, month_03 = "x" } } });
        using var noAmounts = await client.PutAsJsonAsync($"{Budgets}/{plan}/lines/bulk", new { lines = new[] { new { nature_type = "opex" } } });
        using var strange = await client.PutAsJsonAsync($"{Budgets}/{plan}/lines/bulk", new { lines = new[] { new { id = Guid.NewGuid(), annual_total = 1 } } });
        using var changed = await client.PutAsJsonAsync($"{Budgets}/{plan}", new { code = "B27", name = "Renamed", fiscal_year = 2027, notes = "n" });
        using var clone = await client.PostAsJsonAsync($"{Budgets}/{plan}/clone", new { code = "B27-UP", name = "Uplift", uplift_percent = 10 });
        using var list = await client.GetAtAsync($"{Budgets}?fiscal_year=2027&plan_type=annual_budget&status=draft");
        using var badList = await client.GetAtAsync($"{Budgets}?status=x");
        using var early = await client.PostAsJsonAsync($"{Budgets}/{plan}/approve", new { });
        using var submitted = await client.PostAsJsonAsync($"{Budgets}/{plan}/submit", new { });
        using var frozen = await client.PutAsJsonAsync($"{Budgets}/{plan}", new { code = "B27", name = "No", fiscal_year = 2027 });
        using var frozenLines = await client.PutAsJsonAsync($"{Budgets}/{plan}/lines/bulk", new { lines = new[] { new { nature_type = "opex", annual_total = 1 } } });
        using var forbidden = await production.PostAsJsonAsync($"{Budgets}/{plan}/approve", new { });
        using var approved = await client.PostAsJsonAsync($"{Budgets}/{plan}/approve", new { });
        using var kept = await client.DeleteAtAsync($"{Budgets}/{plan}");
        using var locked = await client.PostAsJsonAsync($"{Budgets}/{plan}/lock", new { });
        using var shown = await client.GetAtAsync($"{Budgets}/{plan}");
        var copy = (await clone.ReadJsonAsync()).GetProperty("data");
        using var deleted = await client.DeleteAtAsync($"{Budgets}/{copy.Id()}");
        using var missing = await client.GetAtAsync($"{Budgets}/{copy.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.OK, lines.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noLines.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLines.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noAmounts.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, strange.StatusCode);
        Assert.Equal(HttpStatusCode.OK, changed.StatusCode);
        Assert.Equal((HttpStatusCode.Created, 3), (clone.StatusCode, copy.GetProperty("lines_count").GetInt32()));
        Assert.Equal(2, copy.GetProperty("version_number").GetInt32());
        Assert.Equal(2, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badList.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, early.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozen.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, frozenLines.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, approved.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, kept.StatusCode);
        Assert.Equal(HttpStatusCode.OK, locked.StatusCode);
        var detail = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("locked", "CHF", "Renamed"), (detail.GetProperty("status").GetString(), detail.GetProperty("currency_code").GetString(), detail.GetProperty("name").GetString()));
        var byNature = detail.GetProperty("lines").EnumerateArray().ToDictionary(l => l.GetProperty("nature_type").GetString()!, StringComparer.Ordinal);
        Assert.Equal(100m, Number(byNature["revenue"], "month_01"));
        Assert.Equal(50m, Number(byNature["direct_labor"], "month_02"));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Actuals_SeedThePlan_Forecast_Vary_AndGiveTheMarginBaseline()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlVariance");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var center = await Create(client, Centers, new { code = "P", name = "Plant", center_type = "production" });
        await Post(client, "2026-01-15", "revenue", center, 1000, 10);
        await Post(client, "2026-02-15", "opex", null, 300, 0);
        await Post(client, "2027-01-15", "revenue", center, 1500, 15);
        await Post(client, "2027-01-20", "direct_material", center, 400, 0);

        using var seeded = await client.PostAsJsonAsync($"{Budgets}/seed-from-prior-year", new { code = "S27", name = "Seeded", fiscal_year = 2027, uplift_percent = 10 });
        using var badSeed = await client.PostAsJsonAsync($"{Budgets}/seed-from-prior-year", new { code = "S27" });
        var budget = (await seeded.ReadJsonAsync()).GetProperty("data").Id();
        using var forecasted = await client.PostAsJsonAsync($"{Budgets}/{budget}/generate-rolling-forecast", new { cutoff_month = 1 });
        using var taken = await client.PostAsJsonAsync($"{Budgets}/{budget}/generate-rolling-forecast", new { cutoff_month = 1 });
        using var badForecast = await client.PostAsJsonAsync($"{Budgets}/{budget}/generate-rolling-forecast", new { cutoff_month = 13, method = "x" });
        var forecast = (await forecasted.ReadJsonAsync()).GetProperty("data");
        var line = forecast.GetProperty("lines").EnumerateArray().First(l => string.Equals(l.GetProperty("nature_type").GetString(), "revenue", StringComparison.Ordinal));
        using var closed = await client.PutAsJsonAsync($"{Budgets}/{forecast.Id()}/lines/bulk", new { lines = new[] { new { id = line.Id(), month_01 = 1 } } });
        using var overridden = await client.PostAsJsonAsync($"{Budgets}/{budget}/generate-rolling-forecast", new { cutoff_month = 2, method = "budget", code = "RF2", overrides = new Dictionary<string, object> { [budget] = new { x = 1 }, ["junk"] = 1 } });

        using var variance = await client.GetAtAsync($"{Variance}?budget_id={budget}&month=1&fiscal_year=2027");
        using var eac = await client.GetAtAsync($"{Variance}?budget_id={budget}&forecast_id={forecast.Id()}&period_mode=full_year_eac&group_by=cost_center");
        using var open = await client.GetAtAsync($"{Variance}?budget_id={budget}&period_mode=full_year_eac&group_by=geography&month=1");
        using var waterfall = await client.GetAtAsync($"{Variance}/waterfall?budget_id={budget}&month=1&period_mode=monthly");
        using var waterfallEac = await client.GetAtAsync($"{Variance}/waterfall?budget_id={budget}&forecast_id={forecast.Id()}&period_mode=full_year_eac");
        using var noBudget = await client.GetAtAsync($"{Variance}/waterfall");
        using var unknown = await client.GetAtAsync($"{Variance}?budget_id={Guid.NewGuid()}&group_by=x");
        using var baseline = await client.GetAtAsync("/api/v1/analytics/margins/summary?date_from=2027-01-01&date_to=2027-12-31&compare_mode=active_budget");

        Assert.Equal(HttpStatusCode.Created, seeded.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badSeed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, forecasted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, taken.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badForecast.StatusCode);
        Assert.Equal(1500m, Number(line, "month_01"));
        Assert.Equal(1500m, Number(line, "month_12"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, closed.StatusCode);
        Assert.Equal(HttpStatusCode.Created, overridden.StatusCode);
        var report = (await variance.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1100m, Number(report.GetProperty("totals"), "actual_margin"));
        Assert.Equal(1100m, Number(report.GetProperty("totals"), "budget_margin"));
        Assert.Equal(HttpStatusCode.OK, eac.StatusCode);
        Assert.Equal(HttpStatusCode.OK, open.StatusCode);
        var steps = (await waterfall.ReadJsonAsync()).GetProperty("data").GetProperty("steps");
        Assert.Equal(6, steps.GetArrayLength());
        Assert.Equal(1100m, Number(steps[5], "value"));
        Assert.Equal(Number(steps[5], "value"), steps.EnumerateArray().Take(5).Sum(s => Number(s, "value")));
        Assert.Equal(HttpStatusCode.OK, waterfallEac.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noBudget.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        var summary = (await baseline.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(1100m, Number(summary.GetProperty("baseline"), "net_revenue"));
        Assert.Equal(770m, Number(summary.GetProperty("baseline"), "margin"));
    }

    private static async Task<string> Create(HttpClient client, string path, object body)
    {
        using var response = await client.PostAsJsonAsync(path, body);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task Post(HttpClient client, string date, string nature, string? center, decimal amount, decimal quantity) =>
        _ = await Create(client, Ledger, new { posting_date = date, nature_type = nature, cost_center_id = center, amount, quantity });

    private static decimal Number(JsonElement element, string name) => element.GetProperty(name).GetDecimal();
}
