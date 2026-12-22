// <copyright file="IntrastatPeriodicityTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Intrastat;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The periodicity advice of INTRASTAT, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class IntrastatPeriodicityTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Periodicity = IntrastatTestSupport.Root + "/periodicity";

    /// <summary>Without declarations the quarterly periodicity is advised, and the four quarters before are listed oldest first.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periodicity_AdvisesQuarterlyWithoutDeclarations()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriodicityEmpty");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Periodicity + "?year=2026&quarter=2");

        var data = await response.IntrastatDataAsync();
        Assert.Equal("T", data.GetProperty("recommended_periodicity").GetString());
        Assert.Equal("below_threshold", data.GetProperty("reason").GetString());
        Assert.Equal(50000, data.GetProperty("threshold_eur").GetInt64());
        Assert.Equal(2026, data.GetProperty("year").GetInt32());
        Assert.Equal(2, data.GetProperty("quarter").GetInt32());
        var quarters = data.GetProperty("quarters").EnumerateArray().Select(q => (q.GetProperty("year").GetInt32(), q.GetProperty("quarter").GetInt32(), q.GetProperty("total_eur").GetInt64())).ToArray();
        Assert.Equal([(2025, 2, 0L), (2025, 3, 0L), (2025, 4, 0L), (2026, 1, 0L)], quarters);
    }

    /// <summary>The sales of the four quarters before decide: corrections with a negative sign lower a quarter, and only the sales of the company count.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periodicity_AdvisesMonthlyWhenAQuarterReachedTheThreshold()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriodicitySales");
        var monthly = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Year, d.Periodicity, d.Period, d.ReferenceNumber) = (2025, IntrastatPeriodicities.Monthly, 5, 1));
        _ = await factory.AddLineRowAsync(world.Tenant, monthly, l => (l.Section, l.AmountEur) = (IntrastatSections.Goods, 30000));
        _ = await factory.AddLineRowAsync(world.Tenant, monthly, l => (l.Section, l.LineNumber, l.AmountEur) = (IntrastatSections.Services, 1, 30000));
        var quarterly = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Year, d.Periodicity, d.Period, d.ReferenceNumber) = (2025, IntrastatPeriodicities.Quarterly, 4, 2));
        _ = await factory.AddLineRowAsync(world.Tenant, quarterly, l => l.AmountEur = 10000);
        var purchases = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Flow, d.Year, d.Period, d.ReferenceNumber) = (IntrastatFlows.Purchases, 2025, 2, 3));
        _ = await factory.AddLineRowAsync(world.Tenant, purchases, l => l.AmountEur = 900000);
        var old = await factory.AddDeclarationRowAsync(world.Tenant, d => (d.Year, d.Period, d.ReferenceNumber) = (2024, 12, 4));
        _ = await factory.AddLineRowAsync(world.Tenant, old, l => l.AmountEur = 900000);
        var foreign = await factory.AddDeclarationRowAsync(world.Foreign, d => (d.Year, d.Period, d.ReferenceNumber) = (2025, 5, 5));
        _ = await factory.AddLineRowAsync(world.Foreign, foreign, l => l.AmountEur = 900000);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var exceeded = await client.GetAtAsync(Periodicity + "?year=2026&quarter=1");
        _ = await factory.AddLineRowAsync(world.Tenant, monthly, l => (l.Section, l.LineNumber, l.AmountEur, l.Sign) = (IntrastatSections.GoodsCorrections, 1, 20000, "-"));
        using var corrected = await client.GetAtAsync(Periodicity + "?year=2026&quarter=1");

        var first = await exceeded.IntrastatDataAsync();
        Assert.Equal("M", first.GetProperty("recommended_periodicity").GetString());
        Assert.Equal("threshold_exceeded", first.GetProperty("reason").GetString());
        var totals = first.GetProperty("quarters").EnumerateArray().Select(q => q.GetProperty("total_eur").GetInt64()).ToArray();
        Assert.Equal([0L, 60000L, 0L, 10000L], totals);
        var second = await corrected.IntrastatDataAsync();
        Assert.Equal("T", second.GetProperty("recommended_periodicity").GetString());
        Assert.Equal(40000, second.GetProperty("quarters")[1].GetProperty("total_eur").GetInt64());
    }

    /// <summary>The year and the quarter are required and have a range.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Periodicity_ValidatesTheQuery()
    {
        var world = await factory.SeedInvoicingWorldAsync("IntrastatPeriodicityQuery");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.GetAtAsync(Periodicity);
        using var outOfRange = await client.GetAtAsync(Periodicity + "?year=2009&quarter=5");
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
