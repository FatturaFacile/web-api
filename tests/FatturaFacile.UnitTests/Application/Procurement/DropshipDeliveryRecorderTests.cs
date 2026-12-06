// <copyright file="DropshipDeliveryRecorderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipDeliveryRecorderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RecordAsync_BooksTheOpenQuantityOfEveryLineWhenNoLineIsGiven()
    {
        var (dropship, order, line) = _harness.AddDropshipment();

        await Record(dropship, order, new DropshipDeliveryInput());

        Assert.Equal((10m, true), (line.QuantityReceived, line.IsClosed));
        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
        Assert.Equal((DropshipStatuses.Delivered, true, "DSB-" + order.PoNumber), (dropship.Status, dropship.BillingAuthorized, dropship.BillingAuthorizationReference));
        Assert.Equal(["in", "out"], _harness.Repository<PurchaseOrderVirtualStockMovement>().Items.Select(m => m.Direction).Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task RecordAsync_AuthorizesTheBillingOfTheSalesOrder()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        await Record(dropship, order, new DropshipDeliveryInput());

        var sales = Assert.Single(_harness.Repository<SalesOrder>().Items);
        Assert.Equal(("DSB-" + order.PoNumber, _harness.Now), (sales.BillingAuthorizationReference, sales.BillingAuthorizedAt));
    }

    [Fact]
    public async Task RecordAsync_ADropshipmentWithoutASalesOrderStillBooksTheGoods()
    {
        var (dropship, order, line) = _harness.AddDropshipment(withSalesOrder: false);

        await Record(dropship, order, new DropshipDeliveryInput());

        Assert.Equal(10m, line.QuantityReceived);
        Assert.True(dropship.BillingAuthorized);
        Assert.Empty(_harness.Repository<SalesOrder>().Items);
    }

    [Fact]
    public async Task RecordAsync_APartialDeliveryLeavesTheOrderPartiallyReceived()
    {
        var (dropship, order, line) = _harness.AddDropshipment();

        await Record(dropship, order, Of((line.Id, 4m)));

        Assert.Equal((4m, false), (line.QuantityReceived, line.IsClosed));
        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
        Assert.Equal(DropshipStatuses.PartiallyDelivered, dropship.Status);
    }

    [Fact]
    public async Task RecordAsync_UsesTheDeliveryMomentAndTheReferencesOfTheNotice()
    {
        var (dropship, order, _) = _harness.AddDropshipment();
        var deliveredAt = new DateTime(2026, 12, 3, 8, 0, 0, DateTimeKind.Utc);

        await Record(dropship, order, new DropshipDeliveryInput { DeliveredAt = deliveredAt, DeliveryProofReference = "POD-9", SupplierShipmentReference = "SHIP-9" });

        Assert.Equal((deliveredAt, "POD-9", "SHIP-9"), (dropship.DeliveredAt, dropship.DeliveryProofReference, dropship.SupplierShipmentReference));
        Assert.All(_harness.Repository<PurchaseOrderVirtualStockMovement>().Items, m => Assert.Equal(deliveredAt, m.MovedAt));
    }

    [Fact]
    public async Task RecordAsync_RefusesALineOfAnotherOrder()
    {
        var (dropship, order, _) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(dropship, order, Of((Guid.NewGuid(), 1m))));

        Assert.Equal(["lines"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<PurchaseOrderVirtualStockMovement>().Items);
    }

    [Fact]
    public async Task RecordAsync_RefusesAQuantityBeyondTheOpenQuantity()
    {
        var (dropship, order, line) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(dropship, order, Of((line.Id, 10.0001m))));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task RecordAsync_RefusesADeliveryWhenNothingIsOpen()
    {
        var (dropship, order, line) = _harness.AddDropshipment();
        line.RecordReceived(10m, 10m, true);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(dropship, order, new DropshipDeliveryInput()));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task RecordAsync_ALineWithoutAQuantityDeliversNothing()
    {
        var (dropship, order, line) = _harness.AddDropshipment();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(dropship, order, Of((line.Id, null))));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task RecordAsync_RefusesMissingArguments()
    {
        var (dropship, order, _) = _harness.AddDropshipment();
        var recorder = _harness.Service<DropshipDeliveryRecorder>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(null!, order, new DropshipDeliveryInput(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(dropship, null!, new DropshipDeliveryInput(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(dropship, order, null!, CancellationToken.None));
    }

    private static DropshipDeliveryInput Of(params (Guid Line, decimal? Quantity)[] lines) =>
        new() { Lines = [.. lines.Select(l => new DropshipDeliveryLineInput { PurchaseOrderLineId = l.Line, QuantityDelivered = l.Quantity })] };

    private Task Record(PurchaseOrderDropship dropship, PurchaseOrder order, DropshipDeliveryInput input) =>
        _harness.Service<DropshipDeliveryRecorder>().RecordAsync(dropship, order, input, CancellationToken.None);
}
