// <copyright file="IntrastatPeriodicityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The periodicity advice of INTRASTAT, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatPeriodicityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Periodicity = IntrastatTestSupport.Root + "/periodicity";

    /// <summary>Without invoices the sales are quarterly and no purchases list is needed; the four quarters before are listed oldest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periodicity_AdvisesQuarterlyWithoutInvoices()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriodicityEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Periodicity + "?year=2026&quarter=2");

        var data = await response.IntrastatDataAsync();
        Assert.Equal(["2025-Q2", "2025-Q3", "2025-Q4", "2026-Q1"], data.GetProperty("quarters_measured").EnumerateArray().Select(q => q.GetString()));
        Assert.Equal("T", data.GetProperty("sales_goods").GetProperty("periodicity").GetString());
        Assert.Equal(50_000, data.GetProperty("sales_goods").GetProperty("quarterly_ceiling").GetInt64());
        Assert.False(data.GetProperty("purchases_goods").GetProperty("monthly_list_required").GetBoolean());
        Assert.Equal(2_000_000, data.GetProperty("purchases_goods").GetProperty("monthly_threshold").GetInt64());
        Assert.Equal(2025, data.GetProperty("annual_flows_above_20_million").GetProperty("year").GetInt32());
    }

    /// <summary>A quarter above the ceiling makes the sales of goods monthly; rows that cannot be told apart are returned apart.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periodicity_AdvisesMonthlyAboveTheCeiling()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriodicitySales");
        var german = await factory.AddPartnerAsync(world.Tenant, "Berlin GmbH", "DE", "DE123456789");
        _ = await factory.AddSalesInvoiceAsync(world.Tenant, german, "INV-1", new DateOnly(2025, 8, 5), [new("Laptops", 120_000m, "84713000"), new("Advice", 700m)]);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Periodicity + "?year=2026&quarter=1");

        var data = await response.IntrastatDataAsync();
        var goods = data.GetProperty("sales_goods");
        Assert.Equal("M", goods.GetProperty("periodicity").GetString());
        Assert.True(goods.GetProperty("statistical_data_required").GetBoolean());
        Assert.Equal([0L, 0L, 120_000L, 0L], goods.GetProperty("quarterly_totals").EnumerateArray().Select(q => q.GetProperty("total_eur").GetInt64()));
        Assert.Equal("T", data.GetProperty("sales_services").GetProperty("periodicity").GetString());
        Assert.Equal(700, data.GetProperty("unclassified_totals").GetProperty("sales").GetInt64());
    }

    /// <summary>The year and the quarter are required and have a range.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periodicity_ValidatesTheQuery()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriodicityQuery");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync(Periodicity);
        using var outOfRange = await client.GetAtAsync(Periodicity + "?year=2021&quarter=5");
        using var tooLate = await client.GetAtAsync(Periodicity + "?year=2100&quarter=0");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        var missingBody = await missing.ReadJsonAsync();
        Assert.True(missingBody.HasError("year"));
        Assert.True(missingBody.HasError("quarter"));
        var rangeBody = await outOfRange.ReadJsonAsync();
        Assert.True(rangeBody.HasError("year"));
        Assert.True(rangeBody.HasError("quarter"));
        Assert.True((await tooLate.ReadJsonAsync()).HasError("year"));
    }

    /// <summary>The advice needs a session and the module.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periodicity_IsProtected()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriodicityAccess");
        var deniedEmail = await factory.AddIntrastatDeniedMemberAsync(world.Tenant);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Periodicity + "?year=2026&quarter=1");
        using var forbidden = await denied.GetAtAsync(Periodicity + "?year=2026&quarter=1");
        using var read = await reader.GetAtAsync(Periodicity + "?year=2026&quarter=1");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, read.StatusCode);
    }
}
