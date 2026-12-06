// <copyright file="GetSupplierCatalogPriceQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSupplierCatalogPriceQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_FindsThePriceOfTheBreakOnTheDay()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        _ = _harness.AddPrice(catalog.Id, 10m, "2026-01-01", "2026-06-30");
        _ = _harness.AddPrice(catalog.Id, 8m, "2026-01-01", "2026-06-30", 100m);

        var small = await _harness.Send(new GetSupplierCatalogPriceQuery(catalog.Id, "5", "2026-03-01"));
        var large = await _harness.Send(new GetSupplierCatalogPriceQuery(catalog.Id, "150.5", "2026-03-01"));
        var expired = await _harness.Send(new GetSupplierCatalogPriceQuery(catalog.Id, "5", "2026-07-01"));

        Assert.Equal(("10.0000", "8.0000"), (small!.UnitPrice, large!.UnitPrice));
        Assert.Null(expired);
    }

    [Fact]
    public async Task Handle_DefaultsToAQuantityOfOneAndToday()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        _ = _harness.AddPrice(catalog.Id, 10m, "2026-01-01", "2026-12-31");
        _ = _harness.AddPrice(catalog.Id, 7m, "2026-01-01", "2026-12-31", 10m);

        var price = await _harness.Send(new GetSupplierCatalogPriceQuery(catalog.Id));
        _harness.Today = TestDays.Of("2027-02-01");
        var later = await _harness.Send(new GetSupplierCatalogPriceQuery(catalog.Id));

        Assert.Equal("10.0000", price!.UnitPrice);
        Assert.Null(later);
    }

    [Fact]
    public async Task Handle_FailsForAMissingEntry() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierCatalogPriceQuery(Guid.NewGuid())));
}
