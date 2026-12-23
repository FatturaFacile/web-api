// <copyright file="TaxEngineOssReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.TaxEngine;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The OSS / IOSS returns and the cross-border summary, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class TaxEngineOssReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Returns = TaxEngineTestSupport.Root + "/oss-returns";

    /// <summary>A return is compiled, listed, exported, downloaded, submitted and then locked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Return_FollowsItsLifecycle()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxReturn");
        await SetVatNumberAsync(world.Tenant);
        _ = await factory.AddTaxTransactionAsync(world.Tenant, "A-1", new DateOnly(2026, 1, 15), 100m);
        _ = await factory.AddTaxTransactionAsync(world.Tenant, "A-2", new DateOnly(2026, 3, 31), 200m);
        _ = await factory.AddTaxTransactionAsync(world.Tenant, "A-3", new DateOnly(2026, 4, 1), 999m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var request = new { regime_type = "OSS_UNION", quarter_period = "2026-Q1" };

        using var compiled = await client.PostJsonAsync(Returns + "/compile", request);
        using var recompiled = await client.PostJsonAsync(Returns + "/compile", request);
        var data = await recompiled.DataAsync(HttpStatusCode.Created);
        var id = data.Id();
        using var early = await client.PostAtAsync($"{Returns}/{id}/submit");
        using var missingXml = await client.GetAtAsync($"{Returns}/{id}/xml");
        using var listed = await client.GetAtAsync(Returns + "?year=2026&regime_type=OSS_UNION");
        using var shown = await client.GetAtAsync($"{Returns}/{id}");
        using var exported = await client.PostAtAsync($"{Returns}/{id}/export-xml");
        using var xml = await client.GetAtAsync($"{Returns}/{id}/xml");
        using var submitted = await client.PostAtAsync($"{Returns}/{id}/submit");
        using var locked = await client.PostJsonAsync(Returns + "/compile", request);

        Assert.Equal(HttpStatusCode.Created, compiled.StatusCode);
        Assert.Equal("validated", data.GetProperty("status").GetString());
        Assert.Equal(300m, data.GetProperty("total_taxable_base_eur").GetDecimal());
        Assert.Equal(57m, data.GetProperty("total_oss_vat_payable_eur").GetDecimal());
        Assert.Equal(2, data.GetProperty("transaction_count").GetInt32());
        Assert.Equal(1, data.GetProperty("lines").GetArrayLength());
        Assert.Equal(HttpStatusCode.Conflict, early.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingXml.StatusCode);
        var rows = await listed.DataAsync();
        Assert.Equal(id, Assert.Single(rows.EnumerateArray()).Id());
        Assert.Equal(1, (await shown.DataAsync()).GetProperty("lines").GetArrayLength());
        var file = await exported.DataAsync();
        Assert.True(file.GetProperty("xsd_valid").GetBoolean());
        Assert.Equal(file.GetProperty("sha256_checksum").GetString(), Assert.Single(xml.Headers.GetValues("X-Checksum-Sha256")));
        Assert.Contains("<ConsumptionMemberState>DE</ConsumptionMemberState>", await xml.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal("submitted", (await submitted.DataAsync()).GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Conflict, locked.StatusCode);
    }

    /// <summary>An empty quarter gives a draft that cannot be exported; bad input and foreign returns are refused.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Return_EmptyInvalidOrForeign_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxEmpty");
        var other = await factory.SeedInvoicingWorldAsync("TaxForeign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var stranger = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var request = new { regime_type = "IOSS", quarter_period = "2025-Q4" };

        using var compiled = await client.PostJsonAsync(Returns + "/compile", request);
        var id = (await compiled.DataAsync(HttpStatusCode.Created)).Id();
        using var export = await client.PostAtAsync($"{Returns}/{id}/export-xml");
        using var invalid = await client.PostJsonAsync(Returns + "/compile", new { regime_type = "X", quarter_period = "2026-Q9" });
        using var forbidden = await reader.PostJsonAsync(Returns + "/compile", request);
        using var foreign = await stranger.GetAtAsync($"{Returns}/{id}");

        Assert.Equal(HttpStatusCode.Conflict, export.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreign.StatusCode);
    }

    /// <summary>The summary groups revenue by destination and shows the threshold gauges.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Summary_GroupsRevenueByCountry()
    {
        var world = await factory.SeedInvoicingWorldAsync("TaxSummary");
        _ = await factory.AddTaxTransactionAsync(world.Tenant, "S-1", new DateOnly(2026, 2, 1), 6000m);
        _ = await factory.AddTaxTransactionAsync(world.Tenant, "S-2", new DateOnly(2026, 5, 1), 5000m, t => t.ShipToCountry = "FR");
        _ = await factory.AddTaxTransactionAsync(world.Tenant, "S-3", new DateOnly(2026, 2, 2), 50m, t => t.BuyerType = TaxBuyerTypes.Business);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var year = await client.GetAtAsync(TaxEngineTestSupport.Root + "/cross-border/summary?year=2026");
        using var quarter = await client.GetAtAsync(TaxEngineTestSupport.Root + "/cross-border/summary?year=2026&quarter=1");
        using var invalid = await client.GetAtAsync(TaxEngineTestSupport.Root + "/cross-border/summary?quarter=7");

        var all = await year.DataAsync();
        Assert.Equal(2, all.GetProperty("countries").GetArrayLength());
        Assert.Equal(11_050m, all.GetProperty("totals").GetProperty("revenue_eur").GetDecimal());
        Assert.True(all.GetProperty("thresholds").GetProperty("oss").GetProperty("exceeded").GetBoolean());
        var first = await quarter.DataAsync();
        Assert.Equal(6050m, first.GetProperty("totals").GetProperty("revenue_eur").GetDecimal());
        Assert.Equal(50m, first.GetProperty("totals").GetProperty("b2b_revenue_eur").GetDecimal());
        Assert.Equal("2026-03-31", first.GetProperty("period_end").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
    }

    private Task<bool> SetVatNumberAsync(Guid tenant) => factory.InGlobalScopeAsync(async ctx =>
    {
        var row = new TaxEngineSettings { FiscalCountry = "IT", VatIdentificationNumber = "IT01234567890" };
        row.AssignTenant(tenant);
        _ = ctx.Set<TaxEngineSettings>().Add(row);
        _ = await ctx.SaveChangesAsync();
        return true;
    });
}
