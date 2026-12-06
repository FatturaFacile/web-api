// <copyright file="GetProcurementOrderQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class GetProcurementOrderQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ReturnsTheOrderWithItsSupplierAndLines()
    {
        var supplier = _harness.AddOrderableSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        _ = _harness.AddOrderLine(order, 2m, 5m);

        var dto = await _harness.Send(new GetProcurementOrderQuery(order.Id));

        Assert.Equal((order.Id, "PO-1", "draft", supplier.Id), (dto.Id, dto.PoNumber, dto.Status, dto.Supplier!.Id));
        Assert.Equal(1, Assert.Single(dto.Lines).LineNumber);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new GetProcurementOrderQuery(Guid.NewGuid())));

        Assert.Equal("purchase_order_not_found", error.Code);
    }
}
