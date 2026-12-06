// <copyright file="RecordDropshipmentDeliveryCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RecordDropshipmentDeliveryCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_DeliversTheOpenQuantityOfEveryLineAndAuthorizesTheBilling()
    {
        var (dropship, order, line) = _harness.AddDropshipment();

        var dto = await Deliver(dropship.Id, new DropshipDeliveryInput { DeliveryProofReference = "POD-1", SupplierShipmentReference = "SHIP-1" });

        Assert.Equal(("delivered", true, "DSB-" + order.PoNumber, "POD-1", "SHIP-1", _harness.Now), (dto.Status, dto.BillingAuthorized, dto.BillingAuthorizationReference, dto.DeliveryProofReference, dto.SupplierShipmentReference, dto.DeliveredAt));
        Assert.Equal(_harness.Now, dto.BillingAuthorizedAt);
        Assert.Equal(10m, line.QuantityReceived);
        Assert.True(line.IsClosed);
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_BooksTheGoodsInAndOutOfTheVirtualWarehouse()
    {
        var (dropship, _, line) = _harness.AddDropshipment();

        var dto = await Deliver(dropship.Id);

        Assert.Equal(2, dto.VirtualStockMovements!.Count);
        Assert.Equal(["in", "out"], dto.VirtualStockMovements.Select(m => m.Direction).Order(StringComparer.Ordinal));
        Assert.All(dto.VirtualStockMovements, m => Assert.Equal((line.Id, "10.0000", "PCE", "5.000000", "50.00"), (m.PurchaseOrderLineId, m.QuantityBase, m.BaseUom, m.UnitCostBase, m.ValuedAmount)));
        Assert.All(_harness.Repository<PurchaseOrderVirtualStockMovement>().Items, m => Assert.Equal(_harness.Tenant, m.TenantId));
    }

    [Fact]
    public async Task Handle_ValuesTheGoodsInTheBaseUnitAtTheRateOfTheOrder()
    {
        var (dropship, order, line) = _harness.AddDropshipment();
        order.SetExchange(2m, null, null);
        line.ApplyTerms(new PurchaseOrderLineTerms
        {
            Uom = "BOX",
            BaseUom = "PCE",
            UomConversionFactor = 10m,
            QuantityBaseOrdered = 100m,
            UnitPrice = 5m,
            TaxRate = 22m,
            LineNetAmount = 50m,
            LineTaxAmount = 11m,
            LineTotalAmount = 61m,
        });

        var dto = await Deliver(dropship.Id, Of((line.Id, 4m)));

        Assert.All(dto.VirtualStockMovements!, m => Assert.Equal(("40.0000", "1.000000", "40.00"), (m.QuantityBase, m.UnitCostBase, m.ValuedAmount)));
        Assert.Equal((4m, 40m, false), (line.QuantityReceived, line.QuantityBaseReceived, line.IsClosed));
    }

    [Fact]
    public async Task Handle_APartialDeliveryThenTheRestCompletesTheOrder()
    {
        var (dropship, order, line) = _harness.AddDropshipment();

        var first = await Deliver(dropship.Id, Of((line.Id, 4m)));
        var second = await Deliver(dropship.Id, Of((line.Id, 6m)));

        Assert.Equal(("partially_delivered", true), (first.Status, first.BillingAuthorized));
        Assert.Equal(("delivered", first.BillingAuthorizationReference, first.BillingAuthorizedAt), (second.Status, second.BillingAuthorizationReference, second.BillingAuthorizedAt));
        Assert.Equal(4, second.VirtualStockMovements!.Count);
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public async Task Handle_APartialDeliveryLeavesTheOrderPartiallyReceived()
    {
        var (dropship, order, line) = _harness.AddDropshipment();

        _ = await Deliver(dropship.Id, Of((line.Id, 4m)));

        Assert.Equal((PurchaseOrderStatus.PartiallyReceived, 4m, false), (order.Status, line.QuantityReceived, line.IsClosed));
    }

    [Fact]
    public async Task Handle_TheGivenMomentDatesTheDeliveryAndTheMovements()
    {
        var (dropship, _, _) = _harness.AddDropshipment();
        var moment = new DateTime(2026, 12, 5, 0, 0, 0, DateTimeKind.Utc);

        var dto = await Deliver(dropship.Id, new DropshipDeliveryInput { DeliveredAt = moment });

        Assert.Equal(moment, dto.DeliveredAt);
        Assert.All(dto.VirtualStockMovements!, m => Assert.Equal(moment, m.MovedAt));
    }

    [Fact]
    public async Task Handle_OnlyTheGivenLinesAreDelivered()
    {
        var (dropship, order, first) = _harness.AddDropshipment();
        var second = _harness.AddFulfilmentLine(order, 3m, 2m);

        var dto = await Deliver(dropship.Id, Of((first.Id, 10m), (second.Id, null)));

        Assert.Equal(("partially_delivered", 0m, 10m), (dto.Status, second.QuantityReceived, first.QuantityReceived));
        Assert.Equal(2, dto.VirtualStockMovements!.Count);
    }

    [Fact]
    public async Task Handle_AuthorizesTheInvoicingOfTheSalesOrder()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        var dto = await Deliver(dropship.Id);

        var sales = _harness.Repository<SalesOrder>().Items.Single();
        Assert.Equal((_harness.Now, dto.BillingAuthorizationReference), (sales.BillingAuthorizedAt, sales.BillingAuthorizationReference));
        Assert.Equal("DSB-" + order.PoNumber, sales.BillingAuthorizationReference);
    }

    [Fact]
    public async Task Handle_WorksForADropshipmentWithoutASalesOrder()
    {
        var (dropship, _, _) = _harness.AddDropshipment(withSalesOrder: false);

        var dto = await Deliver(dropship.Id);

        Assert.Equal(("delivered", null), (dto.Status, dto.SalesOrderId));
    }

    [Fact]
    public async Task Handle_WorksWhenTheSalesOrderWasRemoved()
    {
        var (dropship, _, _) = _harness.AddDropshipment();
        _harness.Repository<SalesOrder>().Items.Clear();

        var dto = await Deliver(dropship.Id);

        Assert.Equal("delivered", dto.Status);
    }

    [Fact]
    public async Task Handle_JournalsTheDelivery()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        _ = await Deliver(dropship.Id);

        var (_, _, name, payload) = Assert.Single(_harness.Events);
        Assert.Equal("dropship_delivered", name);
        Assert.Equal((true, "DSB-" + order.PoNumber, 1), (payload!["complete"], payload!["reference"], payload!["lines"]));
    }

    [Fact]
    public async Task Handle_RefusesAQuantityBeyondTheOpenQuantity()
    {
        var (dropship, _, line) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Deliver(dropship.Id, Of((line.Id, 10.0001m))));

        Assert.Equal(["lines"], error.Errors.Keys);
        Assert.Equal(0m, line.QuantityReceived);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_RefusesALineOfAnotherOrder()
    {
        var (dropship, _, _) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Deliver(dropship.Id, Of((Guid.NewGuid(), 1m))));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_RefusesADeliveryWhenNothingIsOpen()
    {
        var (dropship, _, line) = _harness.AddDropshipment();
        line.RecordReceived(10m, 10m, true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Deliver(dropship.Id));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_ALineGivenWithoutAQuantityDeliversNothing()
    {
        var (dropship, _, line) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Deliver(dropship.Id, Of((line.Id, null))));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    [InlineData(PurchaseOrderStatus.Received)]
    public async Task Handle_IsForbiddenWhenTheOrderIsNotWithTheSupplier(string status)
    {
        var (dropship, _, line) = _harness.AddDropshipment(status);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => Deliver(dropship.Id));

        Assert.Equal("purchase_order_not_dispatchable", error.Code);
        Assert.Equal(0m, line.QuantityReceived);
    }

    [Fact]
    public async Task Handle_AnUnknownDropshipmentIsNotFound() =>
        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Deliver(Guid.NewGuid()));

    [Fact]
    public async Task Handle_RefusesAMissingRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<RecordDropshipmentDeliveryCommand, DropshipmentDto>().Handle(null!, CancellationToken.None));

    private static DropshipDeliveryInput Of(params (Guid Line, decimal? Quantity)[] lines) => new()
    {
        Lines = [.. lines.Select(l => new DropshipDeliveryLineInput { PurchaseOrderLineId = l.Line, QuantityDelivered = l.Quantity })],
    };

    private Task<DropshipmentDto> Deliver(Guid id, DropshipDeliveryInput? delivery = null) =>
        _harness.Send(new RecordDropshipmentDeliveryCommand(id, delivery ?? new DropshipDeliveryInput()));
}
