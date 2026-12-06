// <copyright file="ListSupplierOffersQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSupplierOffersQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ComparesTheOffersForTheQuantityOfTheRequest()
    {
        var alpha = _harness.AddSupplier("A", "Alpha");
        var entry = _harness.AddCatalog(alpha.Id, "A-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(entry.Id, 5m);
        _ = _harness.AddPrice(entry.Id, 4m, minQuantity: 10m);
        var beta = _harness.AddSupplier("B", "Beta");
        var other = _harness.AddCatalog(beta.Id, "B-1", "Bolt", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddPrice(other.Id, 4.5m);

        var small = await _harness.Send(new ListSupplierOffersQuery(" SKU-1 ", "1"));
        var large = await _harness.Send(new ListSupplierOffersQuery("SKU-1", "10.5"));
        var defaulted = await _harness.Send(new ListSupplierOffersQuery("SKU-1", null));

        Assert.Equal(["4.5000", "5.0000"], small.Select(o => o.UnitPrice));
        Assert.Equal(["4.0000", "4.5000"], large.Select(o => o.UnitPrice));
        Assert.Equal(["4.5000", "5.0000"], defaulted.Select(o => o.UnitPrice));
    }

    [Fact]
    public async Task Handle_AnUnknownSkuHasNoOffers() =>
        Assert.Empty(await _harness.Send(new ListSupplierOffersQuery("NOPE", null)));

    [Fact]
    public Task Handle_RejectsAMissingRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListSupplierOffersQuery, IReadOnlyList<SupplierOfferDto>>().Handle(null!, CancellationToken.None));
}
