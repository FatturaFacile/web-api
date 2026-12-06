// <copyright file="DropshipmentStoreTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipmentStoreTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task FindExistingAsync_FindsTheDropshipmentOfTheSalesOrderAndTheSupplier()
    {
        var (dropship, sales, supplier) = Seed();

        var found = await Store().FindExistingAsync(sales, supplier, CancellationToken.None);

        Assert.Same(dropship, found);
    }

    [Fact]
    public async Task FindExistingAsync_AnotherSupplierOrSalesOrderHasNone()
    {
        var (_, sales, supplier) = Seed();

        Assert.Null(await Store().FindExistingAsync(sales, Guid.NewGuid(), CancellationToken.None));
        Assert.Null(await Store().FindExistingAsync(Guid.NewGuid(), supplier, CancellationToken.None));
    }

    [Fact]
    public async Task FindExistingAsync_ACancelledOrderDoesNotCount()
    {
        var (_, sales, supplier) = Seed(PurchaseOrderStatus.Cancelled);

        Assert.Null(await Store().FindExistingAsync(sales, supplier, CancellationToken.None));
    }

    [Fact]
    public async Task FindExistingAsync_AnOrderWithoutItsDropshipmentIsNotFound()
    {
        var (_, sales, supplier) = Seed();
        _harness.Repository<PurchaseOrderDropship>().Items.Clear();

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => Store().FindExistingAsync(sales, supplier, CancellationToken.None));

        Assert.Equal(DropshipmentErrors.DropshipmentNotFound, error.Code);
    }

    [Fact]
    public async Task AddAsync_AddsTheDropshipment()
    {
        var dropship = new PurchaseOrderDropship(Guid.NewGuid(), null, "A", "B", "C", "D", "CH");

        await Store().AddAsync(dropship, CancellationToken.None);

        Assert.Contains(dropship, _harness.Repository<PurchaseOrderDropship>().Items);
    }

    private DropshipmentStore Store() => _harness.Service<DropshipmentStore>();

    private (PurchaseOrderDropship Dropship, Guid Sales, Guid Supplier) Seed(string status = PurchaseOrderStatus.Sent)
    {
        var (dropship, order, _) = _harness.AddDropshipment(status);
        var sales = Guid.NewGuid();
        order.LinkDropship(sales);
        return (dropship, sales, order.SupplierId);
    }
}
