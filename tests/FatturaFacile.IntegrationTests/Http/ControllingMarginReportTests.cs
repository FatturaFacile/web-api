// <copyright file="ControllingMarginReportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The margin reports of the controlling module.</summary>
/// <param name="factory">The API host.</param>
public sealed class ControllingMarginReportTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Margins = "/api/v1/analytics/margins";
    private const string Year = "date_from=2027-01-01&date_to=2027-12-31";

    [Fact]
    public async Task Margins_AreExplored_Crossed_Classified_AndExported()
    {
        var world = await factory.SeedPurchasesWorldAsync("CtlMargins");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var center = new ControllingCostCenter { Code = "R", Name = "Root" };
        center.AssignTenant(world.Tenant);
        var family = new ProductCategory("Tools");
        family.AssignTenant(world.Tenant);
        _ = await factory.InGlobalScopeAsync(async context =>
        {
            context.AddRange(center, family);
            _ = await context.SaveChangesAsync();
            var sold = (Center: (Guid?)center.Id, Family: (Guid?)family.Id, Customer: (Guid?)world.Supplier);
            context.AddRange(
                Fact(world.Tenant, new DateOnly(2027, 2, 1), 800m, 300m, "CH", sold),
                Fact(world.Tenant, new DateOnly(2027, 2, 2), 200m, -20m, "IT", default),
                Fact(world.Tenant, new DateOnly(2026, 2, 1), 400m, 100m, "CH", sold));
            return await context.SaveChangesAsync();
        });

        using var summary = await client.GetAtAsync($"{Margins}/summary?{Year}&compare_mode=prior_year");
        using var budget = await client.GetAtAsync($"{Margins}/summary?{Year}&compare_mode=active_budget");
        using var explore = await client.GetAtAsync($"{Margins}/explore?{Year}&group_by=cost_center&compare_mode=prior_year&sort=net_revenue&direction=asc&per_page=1&page=2");
        using var drilled = await client.GetAtAsync($"{Margins}/explore?{Year}&group_by=geography&drill_path[0][dimension]=geography&drill_path[0][value]=CH");
        using var filtered = await client.GetAtAsync($"{Margins}/explore?{Year}&cost_center_id={center.Id}&group_by=customer");
        using var matrix = await client.GetAtAsync($"{Margins}/matrix?{Year}&measure=net_revenue");
        using var pareto = await client.GetAtAsync($"{Margins}/pareto?{Year}&group_by=product_family");
        using var csv = await client.GetAtAsync($"{Margins}/export?{Year}&group_by=cost_center");
        using var xlsx = await client.GetAtAsync($"{Margins}/export?{Year}&format=xlsx");
        using var invalid = await client.GetAtAsync($"{Margins}/explore?group_by=x&date_from=x");

        var totals = (await summary.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((1000m, 400m), (Number(totals.GetProperty("totals"), "net_revenue"), Number(totals.GetProperty("baseline"), "net_revenue")));
        Assert.Equal(600m, Number(totals.GetProperty("deltas").GetProperty("net_revenue"), "delta"));
        Assert.Equal(0m, Number((await budget.ReadJsonAsync()).GetProperty("data").GetProperty("baseline"), "net_revenue"));
        var page = (await explore.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("R - Root", page.GetProperty("data")[0].GetProperty("label").GetString());
        Assert.Equal(400m, Number(page.GetProperty("data")[0].GetProperty("baseline"), "net_revenue"));
        Assert.Equal(2, page.GetProperty("meta").GetProperty("last_page").GetInt32());
        var geography = (await drilled.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("geography", geography.GetProperty("next_dimensions")[0].GetString());
        Assert.Equal(800m, Number(geography.GetProperty("totals"), "net_revenue"));
        Assert.Equal(1, (await filtered.ReadJsonAsync()).GetProperty("data").GetProperty("data").GetArrayLength());
        Assert.Equal(2, (await matrix.ReadJsonAsync()).GetProperty("data").GetProperty("cells").GetArrayLength());
        var classes = (await pareto.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("Tools", classes.GetProperty("curve")[0].GetProperty("label").GetString());
        Assert.Equal(1, classes.GetProperty("outliers").GetArrayLength());
        Assert.Equal("text/csv", csv.Content.Headers.ContentType!.MediaType);
        Assert.Contains("R - Root", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", xlsx.Content.Headers.ContentType!.MediaType);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    private static SalesMarginFact Fact(Guid tenant, DateOnly date, decimal net, decimal margin, string country, (Guid? Center, Guid? Family, Guid? Customer) sold)
    {
        var fact = new SalesMarginFact
        {
            PostingDate = date,
            FiscalYear = date.Year,
            FiscalMonth = date.Month,
            CostCenterId = sold.Center,
            ProductFamilyId = sold.Family,
            CustomerId = sold.Customer,
            CountryCode = country,
            QuantitySold = 1m,
            GrossRevenue = net,
            NetRevenue = net,
            FirstContributionMargin = margin,
            SecondContributionMargin = margin,
            FullIndustrialMargin = margin,
        };
        fact.AssignTenant(tenant);
        return fact;
    }

    private static decimal Number(JsonElement element, string name) => element.GetProperty(name).GetDecimal();
}
