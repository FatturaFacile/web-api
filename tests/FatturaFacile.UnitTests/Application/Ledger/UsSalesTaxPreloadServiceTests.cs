// <copyright file="UsSalesTaxPreloadServiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.UsTax;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class UsSalesTaxPreloadServiceTests
{
    private readonly InMemoryRepository<UsTaxJurisdiction> _jurisdictions = new();
    private readonly InMemoryRepository<UsTaxRate> _rates = new();

    [Fact]
    public async Task PreloadAsync_WithoutStatesLoadsTheWholeCatalog()
    {
        var result = await Service().PreloadAsync(null, CancellationToken.None);

        Assert.Equal(UsSalesTaxRateCatalog.States.Count, result.Created.Count);
        Assert.Empty(result.Skipped);
        Assert.Equal(UsSalesTaxRateCatalog.States.Count, _jurisdictions.Items.Count);
        Assert.Equal(UsSalesTaxRateCatalog.States.Count, _rates.Items.Count);
    }

    [Fact]
    public async Task PreloadAsync_CreatesTheJurisdictionAndTheCatalogRate()
    {
        var result = await Service().PreloadAsync(["TX", "TX"], CancellationToken.None);

        var jurisdiction = Assert.Single(_jurisdictions.Items);
        var rate = Assert.Single(_rates.Items);
        Assert.Equal(["TX"], result.Created);
        Assert.Equal(("US-TX", "Texas state sales tax", "TX", "state"), (jurisdiction.Code, jurisdiction.Name, jurisdiction.State, jurisdiction.Level));
        Assert.Equal((jurisdiction.Id, 6.25m, UsSalesTaxRateCatalog.EffectiveFrom, null, true), (rate.JurisdictionId, rate.RatePercent, rate.EffectiveFrom, rate.EffectiveTo, rate.AppliesToShipping));
    }

    [Fact]
    public async Task PreloadAsync_SkipsAStateThatHasAStateJurisdiction()
    {
        _jurisdictions.Items.Add(new UsTaxJurisdiction("MINE", "Mine", "CA", "state"));
        _jurisdictions.Items.Add(new UsTaxJurisdiction("K", "Kern", "NY", "county", county: "Kern"));

        var result = await Service().PreloadAsync(["NY", "CA"], CancellationToken.None);

        Assert.Equal(["NY"], result.Created);
        Assert.Equal(["CA"], result.Skipped);
        Assert.Equal(3, _jurisdictions.Items.Count);
        _ = Assert.Single(_rates.Items);
    }

    private UsSalesTaxPreloadService Service() => new(_jurisdictions, _rates);
}
