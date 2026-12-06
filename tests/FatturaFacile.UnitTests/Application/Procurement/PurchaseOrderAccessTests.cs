// <copyright file="PurchaseOrderAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderAccessTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Require_ReturnsTheOrderAndFailsForAMissingOne()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        var access = _harness.Service<PurchaseOrderAccess>();

        var found = await access.RequireAsync(order.Id, CancellationToken.None);

        Assert.Same(order, found);
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => access.RequireAsync(Guid.NewGuid(), CancellationToken.None));
        Assert.Equal("purchase_order_not_found", error.Code);
    }
}
