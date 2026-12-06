// <copyright file="ListSupplierCatalogsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Catalogs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListSupplierCatalogsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsByNameWithThePricesOfEachEntry()
    {
        var supplier = _harness.AddSupplier();
        var beta = _harness.AddCatalog(supplier.Id, "B", "Beta");
        _ = _harness.AddCatalog(supplier.Id, "A", "Alpha");
        _ = _harness.AddPrice(beta.Id, 3m);

        var result = await _harness.Send(new ListSupplierCatalogsQuery(GridRequest.Default));

        Assert.Equal(["Alpha", "Beta"], result.Page!.Items.Select(c => c.Name));
        Assert.Empty(result.Page.Items[0].Prices);
        Assert.Single(result.Page.Items[1].Prices);
    }

    [Fact]
    public async Task Handle_FiltersBySupplierAndInternalSku()
    {
        var one = _harness.AddSupplier("S-1", "One");
        var two = _harness.AddSupplier("S-2", "Two");
        _ = _harness.AddCatalog(one.Id, "A", "Alpha", c => c.SetInternalSku("SKU-1"));
        _ = _harness.AddCatalog(two.Id, "B", "Beta", c => c.SetInternalSku("SKU-2"));

        var bySupplier = await _harness.Send(new ListSupplierCatalogsQuery(GridRequest.Default, SupplierId: two.Id.ToString()));
        var bySku = await _harness.Send(new ListSupplierCatalogsQuery(GridRequest.Default, InternalSku: " SKU-1 "));
        var invalid = await _harness.Send(new ListSupplierCatalogsQuery(GridRequest.Default, SupplierId: "not-a-guid"));
        var blank = await _harness.Send(new ListSupplierCatalogsQuery(GridRequest.Default, SupplierId: " ", InternalSku: " "));

        Assert.Equal(["Beta"], bySupplier.Page!.Items.Select(c => c.Name));
        Assert.Equal(["Alpha"], bySku.Page!.Items.Select(c => c.Name));
        Assert.Empty(invalid.Page!.Items);
        Assert.Equal(2, blank.Page!.Items.Count);
    }

    [Fact]
    public async Task Handle_AnEmptyListLoadsNoPrices()
    {
        var result = await _harness.Send(new ListSupplierCatalogsQuery(GridRequest.Default));

        Assert.Empty(result.Page!.Items);
    }
}
