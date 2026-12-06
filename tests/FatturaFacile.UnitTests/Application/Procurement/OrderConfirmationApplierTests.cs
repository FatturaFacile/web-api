// <copyright file="OrderConfirmationApplierTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class OrderConfirmationApplierTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task ApplyAsync_RejectsNullArguments()
    {
        var applier = _harness.Service<OrderConfirmationApplier>();
        var order = _harness.AddFulfilmentOrder();
        var confirmation = _harness.AddConfirmation(order);
        IReadOnlyList<PurchaseOrderConfirmationLine> lines = [];

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => applier.ApplyAsync(null!, confirmation, lines, false, "approved", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => applier.ApplyAsync(order, null!, lines, false, "approved", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => applier.ApplyAsync(order, confirmation, null!, false, "approved", CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => applier.ApplyAsync(order, confirmation, lines, false, null!, CancellationToken.None));
    }

    [Fact]
    public async Task ApplyAsync_CopiesTheConfirmedQuantitiesAndDaysToTheLinesAndThePromisedDayToTheOrder()
    {
        var (order, first, second) = Order();
        var confirmation = Confirmation(order, (first, 10m, 5m, "2026-12-15"), (second, 4m, 5m, "2026-12-18"));

        await Apply(order, confirmation, applyPrice: false, PurchaseOrderStatus.Approved);

        Assert.Equal((10m, (DateOnly?)TestDays.Of("2026-12-15"), (DateOnly?)TestDays.Of("2026-12-15")), (first.QuantityConfirmed, first.ConfirmedDeliveryDate, first.PromisedDeliveryDate));
        Assert.Equal((4m, (DateOnly?)TestDays.Of("2026-12-18")), (second.QuantityConfirmed, second.ConfirmedDeliveryDate));
        Assert.Equal((TestDays.Of("2026-12-18"), (DateOnly?)TestDays.Of("2026-12-18")), (order.DeliveryDueDate, order.PromisedDeliveryDate));
        Assert.Equal(("C-1", (DateTime?)_harness.Now), (order.SupplierConfirmationNumber, order.ConfirmedAt));
    }

    [Fact]
    public async Task ApplyAsync_ThePromisedDayIsTheLatestEvenWhenItComesFirst()
    {
        var (order, first, second) = Order();
        var confirmation = Confirmation(order, (first, 10m, 5m, "2026-12-18"), (second, 4m, 5m, "2026-12-15"));

        await Apply(order, confirmation, applyPrice: false, PurchaseOrderStatus.Approved);

        Assert.Equal(TestDays.Of("2026-12-18"), order.PromisedDeliveryDate);
        Assert.Equal("2026-12-18", Assert.Single(_harness.Events).Payload!["promised_delivery_date"]);
    }

    [Fact]
    public async Task ApplyAsync_WithoutConfirmedDaysTheOrderKeepsItsDueDate()
    {
        var (order, first, second) = Order();
        var confirmation = Confirmation(order, (first, 10m, 5m, null), (second, 4m, 5m, null));

        await Apply(order, confirmation, applyPrice: false, PurchaseOrderStatus.Approved);

        Assert.Null(order.PromisedDeliveryDate);
        Assert.Equal(TestDays.Of("2026-12-20"), order.DeliveryDueDate);
        Assert.Null(first.ConfirmedDeliveryDate);
        Assert.Null(Assert.Single(_harness.Events).Payload!["promised_delivery_date"]);
    }

    [Fact]
    public async Task ApplyAsync_WithThePriceReplacesTheOrderPricesAndRecalculatesTheTotals()
    {
        var (order, first, second) = Order();
        var confirmation = Confirmation(order, (first, 10m, 6m, "2026-12-15"), (second, 4m, 5m, "2026-12-15"));

        await Apply(order, confirmation, applyPrice: true, PurchaseOrderStatus.Approved);

        Assert.Equal((6m, 60m, 13.2m, 73.2m), (first.UnitPrice, first.LineNetAmount, first.LineTaxAmount, first.LineTotalAmount));
        Assert.Equal((5m, 20m), (second.UnitPrice, second.LineNetAmount));
        Assert.Equal((80m, 17.6m, 97.6m), (order.TotalNet, order.TotalTax, order.TotalGross));
        Assert.True((bool)Assert.Single(_harness.Events).Payload!["price_applied"]!);
    }

    [Fact]
    public async Task ApplyAsync_WithoutThePriceTheOrderPricesAndTotalsAreUntouched()
    {
        var (order, first, second) = Order();
        var confirmation = Confirmation(order, (first, 10m, 6m, "2026-12-15"), (second, 4m, 5m, "2026-12-15"));

        await Apply(order, confirmation, applyPrice: false, PurchaseOrderStatus.Approved);

        Assert.Equal((5m, 50m), (first.UnitPrice, first.LineNetAmount));
        Assert.Equal(0m, order.TotalNet);
        Assert.False((bool)Assert.Single(_harness.Events).Payload!["price_applied"]!);
    }

    [Fact]
    public async Task ApplyAsync_WithThePriceButNoPriceDifferenceNothingIsRepriced()
    {
        var (order, first, second) = Order();
        var confirmation = Confirmation(order, (first, 10m, 5m, "2026-12-15"), (second, 4m, 5m, "2026-12-15"));

        await Apply(order, confirmation, applyPrice: true, PurchaseOrderStatus.Approved);

        Assert.Equal(0m, order.TotalNet);
        Assert.False((bool)Assert.Single(_harness.Events).Payload!["price_applied"]!);
    }

    [Fact]
    public async Task ApplyAsync_ALineOfAnotherOrderIsSkipped()
    {
        var (order, first, second) = Order();
        var foreign = _harness.AddFulfilmentLine(_harness.AddFulfilmentOrder());
        var confirmation = Confirmation(order, (first, 10m, 5m, "2026-12-15"), (foreign, 3m, 9m, "2026-12-30"));

        await Apply(order, confirmation, applyPrice: true, PurchaseOrderStatus.Approved);

        Assert.Null(foreign.QuantityConfirmed);
        Assert.Equal(5m, foreign.UnitPrice);
        Assert.Null(second.QuantityConfirmed);
        Assert.Equal(TestDays.Of("2026-12-15"), order.PromisedDeliveryDate);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved, PurchaseOrderStatus.Approved, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.Sent, PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.PartiallyReceived)]
    [InlineData(PurchaseOrderStatus.Approved, PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.Approved)]
    public async Task ApplyAsync_TheOrderIsConfirmedOnlyWhenItWasInAConfirmableStatusBeforeTheReview(string current, string before, string expected)
    {
        var (order, first, second) = Order(current);
        var confirmation = Confirmation(order, (first, 10m, 5m, "2026-12-15"), (second, 4m, 5m, "2026-12-15"));

        await Apply(order, confirmation, applyPrice: false, before);

        Assert.Equal(expected, order.Status);
    }

    [Fact]
    public async Task ApplyAsync_JournalsTheConfirmationWithItsVarianceFlag()
    {
        var (order, first, second) = Order();
        var confirmation = Confirmation(order, (first, 10m, 5m, "2026-12-15"), (second, 4m, 5m, "2026-12-15"));

        await Apply(order, confirmation, applyPrice: false, PurchaseOrderStatus.Approved);

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal(("confirmed", order.Id), (recorded.Name, recorded.DocumentId));
        Assert.Equal("C-1", recorded.Payload!["confirmation_number"]);
        Assert.True((bool)recorded.Payload["has_variance"]!);
    }

    private (PurchaseOrder Order, PurchaseOrderLine First, PurchaseOrderLine Second) Order(string status = PurchaseOrderStatus.Approved)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var first = _harness.AddFulfilmentLine(order);
        return (order, first, _harness.AddFulfilmentLine(order, 4m));
    }

    private PurchaseOrderConfirmation Confirmation(PurchaseOrder order, (PurchaseOrderLine Line, decimal Quantity, decimal Price, string? Day) first, (PurchaseOrderLine Line, decimal Quantity, decimal Price, string? Day) second) =>
        _harness.AddConfirmation(order, "C-1", ConfirmationReviewStatuses.Pending, first, second);

    private Task Apply(PurchaseOrder order, PurchaseOrderConfirmation confirmation, bool applyPrice, string statusBefore)
    {
        var lines = _harness.Repository<PurchaseOrderConfirmationLine>().Items.Where(l => l.PurchaseOrderConfirmationId == confirmation.Id).ToList();
        return _harness.Service<OrderConfirmationApplier>().ApplyAsync(order, confirmation, lines, applyPrice, statusBefore, CancellationToken.None);
    }
}
