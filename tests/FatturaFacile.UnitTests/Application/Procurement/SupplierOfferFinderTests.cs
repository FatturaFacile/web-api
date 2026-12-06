// <copyright file="SupplierOfferFinderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierOfferFinderTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Find_ReturnsTheValidOffersOfTheActiveEntriesCheapestFirst()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var beta = _harness.AddSupplier("B", "Beta");
        var dear = _harness.AddCatalog(alpha.Id, "A-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(dear.Id, 5m);
        var cheap = _harness.AddCatalog(beta.Id, "B-1", "Bolt", c =>
        {
            c.SetInternalSku("SKU-1");
            c.SetLeadTimeDays(7);
            c.SetMinimumOrderQuantity(5m);
        });
        _ = _harness.AddPrice(cheap.Id, 4m, minQuantity: 5m);
        _ = _harness.AddPrice(cheap.Id, 3m, minQuantity: 50m);

        var offers = await _harness.Service<SupplierOfferFinder>().FindAsync("SKU-1", 10m, Today, CancellationToken.None);

        Assert.Equal([cheap.Id, dear.Id], offers.Select(o => o.SupplierCatalogId));
        Assert.Equal([4m, 5m], offers.Select(o => o.UnitPrice));
        Assert.Equal((beta.Id, "EUR", 7, 5m), (offers[0].SupplierId, offers[0].Currency, offers[0].LeadTimeDays, offers[0].MinQuantity));
    }

    [Fact]
    public async Task Find_SkipsInactiveEntriesOtherSkusAndEntriesWithoutAPriceValidToday()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var inactive = _harness.AddCatalog(alpha.Id, "A-1", "Bolt", c =>
        {
            c.SetInternalSku("SKU-1");
            c.SetActive(false);
        });
        _ = _harness.AddPrice(inactive.Id, 1m);
        var other = _harness.AddCatalog(alpha.Id, "A-2", "Nut", c => c.SetInternalSku("SKU-2"));
        _ = _harness.AddPrice(other.Id, 1m);
        var expired = _harness.AddCatalog(alpha.Id, "A-3", "Washer", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(expired.Id, 1m, "2026-01-01", "2026-06-30");
        var future = _harness.AddCatalog(alpha.Id, "A-4", "Screw", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(future.Id, 1m, "2027-01-01");

        var offers = await _harness.Service<SupplierOfferFinder>().FindAsync("SKU-1", 1m, Today, CancellationToken.None);

        Assert.Empty(offers);
    }

    [Fact]
    public void ToDto_FormatsThePriceAndTheMinimumWithFourDecimals()
    {
        var supplier = Guid.NewGuid();
        var entry = Guid.NewGuid();

        var dto = SupplierOfferFinder.ToDto(new SupplierOffer(supplier, entry, 12.5m, "CHF", 3, 2m));

        Assert.Equal(new SupplierOfferDto(supplier, entry, "12.5000", "CHF", 3, "2.0000"), dto);
    }

    [Fact]
    public void ToDto_RejectsAMissingOffer() =>
        Assert.Throws<ArgumentNullException>(() => SupplierOfferFinder.ToDto(null!));

    [Fact]
    public async Task Find_RejectsAMissingSku() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Service<SupplierOfferFinder>().FindAsync(null!, 1m, Today, CancellationToken.None));
}
