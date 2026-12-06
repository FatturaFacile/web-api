// <copyright file="PurchaseSuggestionGeneratorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Application.Procurement.Suggestions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.PurchaseSuggestionFixtures;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseSuggestionGeneratorTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();
    private readonly Supplier _alpha;
    private readonly Supplier _beta;
    private readonly SupplierCatalog _dear;
    private readonly SupplierCatalog _cheap;

    public PurchaseSuggestionGeneratorTests()
    {
        _alpha = _harness.AddSupplier("A", "Alpha");
        _beta = _harness.AddSupplier("B", "Beta");
        _dear = _harness.AddCatalog(_alpha.Id, "A-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(_dear.Id, 5m);
        _cheap = _harness.AddCatalog(_beta.Id, "B-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(_cheap.Id, 4m);
    }

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Generate_OffersTheCheapestSupplierWhenNoneIsPreferred()
    {
        var created = await Generator(Demand("n1", "SKU-1", 10m)).GenerateAsync(ProcurementHarness.DefaultToday, CancellationToken.None);

        var suggestion = Assert.Single(created);
        Assert.Equal(_beta.Id, suggestion.SupplierId);
        Assert.Equal(_cheap.Id, suggestion.SupplierCatalogId);
        Assert.Equal(4m, suggestion.UnitPrice);
        Assert.Equal((_harness.Tenant, "n1", "KG", PurchaseSuggestionSources.Mrp), (suggestion.TenantId, suggestion.SourceId, suggestion.Uom, suggestion.Source));
        Assert.Contains(suggestion, _harness.Repository<PurchaseSuggestion>().Added);
    }

    [Fact]
    public async Task Generate_ThePreferredSupplierWinsOverThePrice()
    {
        var created = await Generator(Demand("n1", "SKU-1", 10m, _alpha.Id)).GenerateAsync(ProcurementHarness.DefaultToday, CancellationToken.None);

        Assert.Equal(_alpha.Id, Assert.Single(created).SupplierId);
    }

    [Fact]
    public async Task Generate_APreferredSupplierWithoutAnOfferFallsBackToTheFirstOffer()
    {
        var created = await Generator(Demand("n1", "SKU-1", 10m, Guid.NewGuid())).GenerateAsync(ProcurementHarness.DefaultToday, CancellationToken.None);

        Assert.Equal(_beta.Id, Assert.Single(created).SupplierId);
    }

    [Fact]
    public async Task Generate_ADemandWithoutAnyOfferIsStillSuggestedWithoutASupplier()
    {
        var created = await Generator(Demand("n1", "UNKNOWN", 3m)).GenerateAsync(ProcurementHarness.DefaultToday, CancellationToken.None);

        var suggestion = Assert.Single(created);
        Assert.Null(suggestion.SupplierId);
        Assert.Null(suggestion.UnitPrice);
    }

    [Fact]
    public async Task Generate_SkipsDemandThatAlreadyHasAnOpenSuggestionOrNoQuantity()
    {
        _ = _harness.AddSuggestion("existing");
        var existing = _harness.Repository<PurchaseSuggestion>().Items.Single();
        existing.SetDemand("n1", null, null, "PCE", null);
        var demand = new[]
        {
            Demand("n1", "SKU-1", 10m) with { Source = PurchaseSuggestionSources.ReorderRule },
            Demand("n2", "SKU-1", 0m),
            Demand("n3", "SKU-1", -1m),
        };

        var created = await Generator(demand).GenerateAsync(ProcurementHarness.DefaultToday, CancellationToken.None);

        Assert.Empty(created);
    }

    [Fact]
    public async Task Generate_ADismissedSuggestionDoesNotBlockANewOne()
    {
        var old = _harness.AddSuggestion("old");
        old.SetDemand("n1", null, null, "PCE", null);
        old.Dismiss();

        var created = await Generator(Demand("n1", "SKU-1", 10m) with { Source = PurchaseSuggestionSources.ReorderRule }).GenerateAsync(ProcurementHarness.DefaultToday, CancellationToken.None);

        Assert.Single(created);
    }

    private PurchaseSuggestionGenerator Generator(params PurchaseDemand[] demand) =>
        new(new StubPurchaseDemandSource(demand), _harness.Service<SupplierOfferFinder>(), _harness.Repository<PurchaseSuggestion>(), _harness.TenantProvider.Object);
}
