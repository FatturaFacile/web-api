// <copyright file="SupplierCatalogAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierCatalogAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Require_ReturnsTheEntryAndFailsForAMissingOne()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        var access = _harness.Service<SupplierCatalogAccess>();

        var found = await access.RequireAsync(catalog.Id, CancellationToken.None);

        Assert.Same(catalog, found);
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => access.RequireAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal("supplier_catalog_not_found", error.Code);
    }

    [Fact]
    public async Task PricesOf_ReturnsOnlyThePricesOfTheEntry()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id, "A");
        var other = _harness.AddCatalog(supplier.Id, "B");
        _ = _harness.AddPrice(catalog.Id, 5m);
        _ = _harness.AddPrice(other.Id, 6m);
        var access = _harness.Service<SupplierCatalogAccess>();

        var prices = await access.PricesOfAsync(catalog.Id, CancellationToken.None);

        Assert.Equal(5m, Assert.Single(prices).UnitPrice);
    }

    [Fact]
    public async Task Present_MapsTheEntryWithItsPrices()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        _ = _harness.AddPrice(catalog.Id, 5m);
        var access = _harness.Service<SupplierCatalogAccess>();

        var dto = await access.PresentAsync(catalog, CancellationToken.None);

        Assert.Single(dto.Prices);
        await Assert.ThrowsAsync<ArgumentNullException>(() => access.PresentAsync(null!, CancellationToken.None));
    }
}
