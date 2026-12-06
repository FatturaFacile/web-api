// <copyright file="GetSupplierCatalogQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetSupplierCatalogQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheEntryWithItsPrices()
    {
        var supplier = _harness.AddSupplier();
        var catalog = _harness.AddCatalog(supplier.Id);
        _ = _harness.AddPrice(catalog.Id, 5m);
        _ = _harness.AddPrice(catalog.Id, 4m, minQuantity: 10m);

        var dto = await _harness.Send(new GetSupplierCatalogQuery(catalog.Id));

        Assert.Equal(["5.0000", "4.0000"], dto.Prices.Select(p => p.UnitPrice));
    }

    [Fact]
    public async Task Handle_FailsForAMissingEntry() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetSupplierCatalogQuery(Guid.NewGuid())));
}
