// <copyright file="UsSalesTaxRateResolverTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsSalesTaxRateResolverTests
{
    private static readonly DateOnly Day = new(2026, 3, 10);
    private readonly InMemoryRepository<UsTaxJurisdiction> _jurisdictions = new();
    private readonly InMemoryRepository<UsTaxRate> _rates = new();

    [Fact]
    public async Task ResolveAsync_ReturnsTheStateOnly_WhenNothingElseMatches()
    {
        var state = AddJurisdiction("US-CA", "CA", "state");
        _ = AddJurisdiction("US-NY", "NY", "state");
        _ = AddJurisdiction("CT", "CA", "county", county: "Kern");
        _ = AddRate(state, 7.25m);

        var result = await Resolver().ResolveAsync("CA", Day, null, null, null, CancellationToken.None);

        Assert.Equal(["US-CA"], result.Select(r => r.Jurisdiction.Code));
    }

    [Fact]
    public async Task ResolveAsync_OrdersStateCountyCitySpecialThenCode()
    {
        var special = AddJurisdiction("Z", "CA", "special", zipPrefix: "93");
        var cityB = AddJurisdiction("CB", "CA", "city", city: "Bakersfield");
        var cityA = AddJurisdiction("CA1", "CA", "city", city: "Bakersfield");
        var county = AddJurisdiction("K", "CA", "county", county: "Kern");
        var state = AddJurisdiction("S", "CA", "state");
        foreach (var j in new[] { special, cityB, cityA, county, state })
        {
            _ = AddRate(j, 1m);
        }

        var result = await Resolver().ResolveAsync("CA", Day, "kern", "BAKERSFIELD", "93301", CancellationToken.None);

        Assert.Equal(["S", "K", "CA1", "CB", "Z"], result.Select(r => r.Jurisdiction.Code));
    }

    [Fact]
    public async Task ResolveAsync_SkipsInactiveJurisdictionsAndOthersOfThePlace()
    {
        var inactive = AddJurisdiction("S", "CA", "state");
        inactive.Revise("S", "S", null, null, null, isActive: false);
        _ = AddRate(inactive, 5m);
        var otherCounty = AddJurisdiction("K", "CA", "county", county: "Fresno");
        _ = AddRate(otherCounty, 1m);

        var result = await Resolver().ResolveAsync("CA", Day, "Kern", null, null, CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ResolveAsync_UsesTheRateInForceAndTheLatestStart()
    {
        var state = AddJurisdiction("S", "CA", "state");
        _ = AddRate(state, 1m, new DateOnly(2025, 1, 1), new DateOnly(2025, 12, 31));
        _ = AddRate(state, 2m, new DateOnly(2026, 1, 1));
        var latest = AddRate(state, 3m, new DateOnly(2026, 2, 1));
        _ = AddRate(state, 4m, new DateOnly(2026, 6, 1));

        var result = await Resolver().ResolveAsync("CA", Day, null, null, null, CancellationToken.None);

        Assert.Equal(latest.Id, Assert.Single(result).Rate.Id);
    }

    [Fact]
    public async Task ResolveAsync_LeavesOutAJurisdictionWithoutARateInForce()
    {
        var state = AddJurisdiction("S", "CA", "state");
        _ = AddRate(state, 1m, new DateOnly(2027, 1, 1));
        var county = AddJurisdiction("K", "CA", "county", county: "Kern");
        _ = AddRate(county, 1m);

        var result = await Resolver().ResolveAsync("CA", Day, "Kern", null, null, CancellationToken.None);

        Assert.Equal(["K"], result.Select(r => r.Jurisdiction.Code));
    }

    [Fact]
    public async Task ResolveAsync_ReturnsNothingForAStateWithoutJurisdictions()
    {
        var result = await Resolver().ResolveAsync("TX", Day, null, null, null, CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public Task ResolveAsync_RejectsABlankState() =>
        Assert.ThrowsAnyAsync<ArgumentException>(() => Resolver().ResolveAsync(" ", Day, null, null, null, CancellationToken.None));

    private UsSalesTaxRateResolver Resolver() => new(_jurisdictions, _rates);

    private UsTaxJurisdiction AddJurisdiction(string code, string state, string level, string? county = null, string? city = null, string? zipPrefix = null)
    {
        var jurisdiction = new UsTaxJurisdiction(code, code, state, level, county, city, zipPrefix);
        _jurisdictions.Items.Add(jurisdiction);
        return jurisdiction;
    }

    private UsTaxRate AddRate(UsTaxJurisdiction jurisdiction, decimal percent, DateOnly? from = null, DateOnly? to = null)
    {
        var rate = new UsTaxRate(jurisdiction.Id, percent, from ?? new DateOnly(2020, 1, 1), to, appliesToShipping: false);
        _rates.Items.Add(rate);
        return rate;
    }
}
