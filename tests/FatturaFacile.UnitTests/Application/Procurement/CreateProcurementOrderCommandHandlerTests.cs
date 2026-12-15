// <copyright file="CreateProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using static FatturaFacile.UnitTests.TestDoubles.ProcurementOrderFixtures;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class CreateProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_CreatesTheDraftOrderAndPresentsIt()
    {
        var supplier = _harness.AddOrderableSupplier();

        var dto = await _harness.Send(new CreateProcurementOrderCommand(NewOrder(supplier.Id, Line(2m, 5m))));

        Assert.Equal(("PO-2026-0001", "draft", "10.00", "2.20", "12.20"), (dto.PoNumber, dto.Status, dto.NetAmount, dto.TaxAmount, dto.TotalAmount));
        Assert.Equal(supplier.Id, dto.Supplier!.Id);
        Assert.Single(dto.Lines);
        Assert.Single(_harness.Repository<PurchaseOrder>().Items);
        Assert.Equal("created", Assert.Single(_harness.Events).Name);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_AnIneligibleSupplierStopsBeforeSaving()
    {
        var supplier = _harness.AddSupplier();
        _harness.UnlinkContact(supplier);

        await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new CreateProcurementOrderCommand(NewOrder(supplier.Id, Line(1m, 1m)))));

        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }
}
