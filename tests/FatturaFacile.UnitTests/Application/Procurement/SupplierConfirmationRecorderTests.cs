// <copyright file="SupplierConfirmationRecorderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SupplierConfirmationRecorderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task RecordAsync_RejectsNullArguments()
    {
        var recorder = _harness.Service<SupplierConfirmationRecorder>();
        var order = _harness.AddFulfilmentOrder();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(null!, new OrderConfirmationInput(), CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => recorder.RecordAsync(order, null!, CancellationToken.None));
    }

    [Fact]
    public async Task RecordAsync_AConfirmationWithoutChangesIsAcceptedAndAppliedAtOnce()
    {
        var (order, first, second) = Order(secondQuantity: 4m);

        var (confirmation, lines) = await Record(order, new OrderConfirmationInput { ConfirmationNumber = " C-9 ", Notes = "Thanks" });

        Assert.Equal(("C-9", TestDays.Of("2026-12-01"), _harness.ActingUser, "Thanks", _harness.Tenant), (confirmation.ConfirmationNumber, confirmation.ConfirmedAt, confirmation.ConfirmedBy, confirmation.Notes, confirmation.TenantId));
        Assert.Equal((ConfirmationReviewStatuses.AutoAccepted, false, false, (DateTime?)_harness.Now), (confirmation.ReviewStatus, confirmation.HasVariance, confirmation.RequiresReview, confirmation.AppliedAt));
        Assert.Equal((0m, 0m, (DateOnly?)TestDays.Of("2026-12-10")), (confirmation.PriceVarianceTotal, confirmation.QuantityVarianceTotal, confirmation.PromisedDeliveryDate));
        Assert.Equal([first.Id, second.Id], lines.Select(l => l.PurchaseOrderLineId));
        Assert.Equal([10m, 4m], lines.Select(l => l.ConfirmedQuantity));
        Assert.Equal([10m, 4m], lines.Select(l => l.OrderedQuantity));
        Assert.Equal((10m, (DateOnly?)TestDays.Of("2026-12-10")), (first.QuantityConfirmed, first.ConfirmedDeliveryDate));
        Assert.Equal(PurchaseOrderStatus.Confirmed, order.Status);
        Assert.Equal(("C-9", (DateTime?)_harness.Now, (DateOnly?)TestDays.Of("2026-12-10")), (order.SupplierConfirmationNumber, order.ConfirmedAt, order.PromisedDeliveryDate));
        Assert.Equal(TestDays.Of("2026-12-10"), order.DeliveryDueDate);
        var recorded = Assert.Single(_harness.Events);
        Assert.Equal(("confirmed", order.Id), (recorded.Name, recorded.DocumentId));
        Assert.Equal("C-9", recorded.Payload!["confirmation_number"]);
        Assert.False((bool)recorded.Payload["has_variance"]!);
        Assert.False((bool)recorded.Payload["price_applied"]!);
        Assert.Equal("2026-12-10", recorded.Payload["promised_delivery_date"]);
        Assert.Same(confirmation, Assert.Single(_harness.Repository<PurchaseOrderConfirmation>().Added));
        Assert.Equal(2, _harness.Repository<PurchaseOrderConfirmationLine>().Added.Count);
    }

    [Fact]
    public async Task RecordAsync_ADelayIsAVarianceThatNeedsNoReview()
    {
        var (order, first, second) = Order();
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = "C-1",
            ConfirmedAt = "2026-12-05",
            ConfirmedDeliveryDate = "2026-12-15",
            Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = first.Id, ConfirmedDeliveryDate = "2026-12-20", VarianceReason = "Backlog" }],
        };

        var (confirmation, lines) = await Record(order, input);

        Assert.Equal(TestDays.Of("2026-12-05"), confirmation.ConfirmedAt);
        Assert.Equal((true, false, ConfirmationReviewStatuses.AutoAccepted), (confirmation.HasVariance, confirmation.RequiresReview, confirmation.ReviewStatus));
        Assert.Equal(TestDays.Of("2026-12-20"), confirmation.PromisedDeliveryDate);
        Assert.Equal([10, 5], lines.Select(l => l.DeliveryDelayDays));
        Assert.Equal([TestDays.Of("2026-12-20"), TestDays.Of("2026-12-15")], lines.Select(l => l.ConfirmedDeliveryDate));
        Assert.Equal("Backlog", lines[0].VarianceReason);
        Assert.Equal(TestDays.Of("2026-12-15"), second.ConfirmedDeliveryDate);
        Assert.Equal(TestDays.Of("2026-12-20"), order.DeliveryDueDate);
    }

    [Fact]
    public async Task RecordAsync_AnEarlierDayThanRequestedIsNoVariance()
    {
        var (order, _, _) = Order();

        var (confirmation, _) = await Record(order, new OrderConfirmationInput { ConfirmationNumber = "C-1", ConfirmedDeliveryDate = "2026-12-05" });

        Assert.False(confirmation.HasVariance);
        Assert.Equal(TestDays.Of("2026-12-05"), confirmation.PromisedDeliveryDate);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("not a date")]
    public async Task RecordAsync_ABlankOrInvalidConfirmationDayFallsBackToToday(string? text)
    {
        var (order, _, _) = Order();
        _harness.Today = TestDays.Of("2026-12-03");

        var (confirmation, _) = await Record(order, new OrderConfirmationInput { ConfirmationNumber = "C-1", ConfirmedAt = text });

        Assert.Equal(TestDays.Of("2026-12-03"), confirmation.ConfirmedAt);
    }

    [Fact]
    public async Task RecordAsync_ALineWithoutADateUsesTheExpectedDateOfTheOrder()
    {
        var order = _harness.AddFulfilmentOrder(due: "2026-12-20");
        var line = _harness.AddFulfilmentLine(order, expected: null);

        var (confirmation, lines) = await Record(order, new OrderConfirmationInput { ConfirmationNumber = "C-1" });

        Assert.Equal(TestDays.Of("2026-12-20"), Assert.Single(lines).RequestedDeliveryDate);
        Assert.Equal(TestDays.Of("2026-12-20"), confirmation.PromisedDeliveryDate);
        Assert.Equal(10m, line.QuantityConfirmed);
    }

    [Fact]
    public async Task RecordAsync_WithoutAnyDateThereIsNoPromisedDay()
    {
        var order = _harness.AddFulfilmentOrder(due: null);
        _ = _harness.AddFulfilmentLine(order, expected: null);

        var (confirmation, lines) = await Record(order, new OrderConfirmationInput { ConfirmationNumber = "C-1" });

        Assert.Null(confirmation.PromisedDeliveryDate);
        Assert.Null(Assert.Single(lines).ConfirmedDeliveryDate);
        Assert.Null(order.PromisedDeliveryDate);
        Assert.Null(order.DeliveryDueDate);
        Assert.Null(_harness.Events.Single().Payload!["promised_delivery_date"]);
    }

    [Fact]
    public async Task RecordAsync_AQuantityDifferenceWaitsForAReview()
    {
        var (order, first, second) = Order(secondQuantity: 4m);
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = "C-2",
            Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = first.Id, ConfirmedQuantity = 8.00004m }],
        };

        var (confirmation, lines) = await Record(order, input);

        Assert.Equal((ConfirmationReviewStatuses.Pending, true, true, null), (confirmation.ReviewStatus, confirmation.HasVariance, confirmation.RequiresReview, confirmation.AppliedAt));
        Assert.Equal((-2m, 0m), (confirmation.QuantityVarianceTotal, confirmation.PriceVarianceTotal));
        Assert.Equal([8m, 4m], lines.Select(l => l.ConfirmedQuantity));
        Assert.Equal([-2m, 0m], lines.Select(l => l.QuantityVariance));
        Assert.Equal(PurchaseOrderStatus.Approved, order.Status);
        Assert.Null(order.SupplierConfirmationNumber);
        Assert.Null(first.QuantityConfirmed);
        Assert.Null(second.QuantityConfirmed);
        var recorded = Assert.Single(_harness.Events);
        Assert.Equal(("confirmation_pending_review", "C-2"), (recorded.Name, recorded.Payload!["confirmation_number"]));
        Assert.Equal(-2m, (decimal)recorded.Payload["quantity_variance_total"]!);
        Assert.Equal(0m, (decimal)recorded.Payload["price_variance_total"]!);
    }

    [Fact]
    public async Task RecordAsync_AHigherQuantityAlsoWaitsForAReview()
    {
        var (order, first, _) = Order();

        var (confirmation, _) = await Record(order, Priced("C-2", first, quantity: 12m));

        Assert.True(confirmation.RequiresReview);
    }

    [Fact]
    public async Task RecordAsync_APriceWithinTheSupplierToleranceIsAppliedWithoutReview()
    {
        var (order, first, _) = Order(configure: s => s.SetTolerances(null, 5m));

        var (confirmation, lines) = await Record(order, Priced("C-3", first, price: 5.2m));

        Assert.Equal((true, false), (confirmation.HasVariance, confirmation.RequiresReview));
        Assert.Equal(2m, confirmation.PriceVarianceTotal);
        Assert.Equal((0.2m, 4m, 2m), (lines[0].PriceVariance, lines[0].PriceVariancePercent, lines[0].LineTotalVariance));
        Assert.Equal(5m, first.UnitPrice);
        Assert.Equal(PurchaseOrderStatus.Confirmed, order.Status);
    }

    [Theory]
    [InlineData(5.5)]
    [InlineData(4.5)]
    public async Task RecordAsync_APriceBeyondTheSupplierToleranceWaitsForAReview(double price)
    {
        var (order, first, _) = Order(configure: s => s.SetTolerances(null, 5m));

        var (confirmation, _) = await Record(order, Priced("C-3", first, price: Math.Round((decimal)price, 8, MidpointRounding.ToEven)));

        Assert.Equal((ConfirmationReviewStatuses.Pending, true), (confirmation.ReviewStatus, confirmation.RequiresReview));
    }

    [Fact]
    public async Task RecordAsync_WithoutASupplierToleranceAnyPriceDifferenceWaitsForAReview()
    {
        var (order, first, _) = Order();

        var (confirmation, _) = await Record(order, Priced("C-3", first, price: 5.01m));

        Assert.True(confirmation.RequiresReview);
    }

    [Fact]
    public async Task RecordAsync_AFreeOfChargeOrderPriceHasNoPercentVariance()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order, unitPrice: 0m);

        var (confirmation, lines) = await Record(order, Priced("C-3", line, price: 1m));

        Assert.Equal(0m, Assert.Single(lines).PriceVariancePercent);
        Assert.False(confirmation.RequiresReview);
        Assert.True(confirmation.HasVariance);
    }

    [Fact]
    public async Task RecordAsync_ALineWithoutAnIdentifierIsRefused()
    {
        var (order, _, _) = Order();
        var input = new OrderConfirmationInput { ConfirmationNumber = "C-1", Lines = [new OrderConfirmationLineInput { ConfirmedQuantity = 1m }] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(order, input));

        Assert.Equal("Line 1 does not belong to the purchase order.", Assert.Single(error.Errors["lines.0.purchase_order_line_id"]));
        Assert.Empty(_harness.Repository<PurchaseOrderConfirmation>().Added);
    }

    [Fact]
    public async Task RecordAsync_ALineOfAnotherOrderIsRefused()
    {
        var (order, first, _) = Order();
        var foreign = _harness.AddFulfilmentLine(_harness.AddFulfilmentOrder());
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = "C-1",
            Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = first.Id }, new OrderConfirmationLineInput { PurchaseOrderLineId = foreign.Id }],
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Record(order, input));

        Assert.Equal("Line 2 does not belong to the purchase order.", Assert.Single(error.Errors["lines.1.purchase_order_line_id"]));
    }

    [Fact]
    public async Task RecordAsync_AConfirmationSupersedesThePendingOnesOnly()
    {
        var (order, _, _) = Order();
        var pending = _harness.AddConfirmation(order, "OLD-1", ConfirmationReviewStatuses.Pending);
        var accepted = _harness.AddConfirmation(order, "OLD-2", ConfirmationReviewStatuses.AutoAccepted);
        var rejected = _harness.AddConfirmation(order, "OLD-3", ConfirmationReviewStatuses.Rejected);

        _ = await Record(order, new OrderConfirmationInput { ConfirmationNumber = "C-9" });

        Assert.Equal((ConfirmationReviewStatuses.Rejected, "Superseded by confirmation C-9.", _harness.ActingUser, (DateTime?)_harness.Now), (pending.ReviewStatus, pending.RejectionReason, pending.ReviewedBy, pending.ReviewedAt));
        Assert.Equal(ConfirmationReviewStatuses.AutoAccepted, accepted.ReviewStatus);
        Assert.Equal("No", rejected.RejectionReason);
    }

    [Fact]
    public async Task RecordAsync_ASupersededPendingConfirmationIsReplacedEvenWhenTheNewOneNeedsReview()
    {
        var (order, first, _) = Order();
        var pending = _harness.AddConfirmation(order, "OLD-1", ConfirmationReviewStatuses.Pending);

        var (confirmation, _) = await Record(order, Priced("C-9", first, quantity: 1m));

        Assert.Equal(ConfirmationReviewStatuses.Rejected, pending.ReviewStatus);
        Assert.True(confirmation.IsPending);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.PartiallyReceived)]
    public async Task RecordAsync_TheOrderMovesToConfirmedOnlyFromAConfirmableStatus(string before, string after)
    {
        var (order, _, _) = Order(before);

        _ = await Record(order, new OrderConfirmationInput { ConfirmationNumber = "C-1" });

        Assert.Equal(after, order.Status);
        Assert.Equal("C-1", order.SupplierConfirmationNumber);
    }

    [Fact]
    public async Task RecordAsync_ALineKeepsTheVarianceReasonAndAnAsOrderedLineIsNoVariance()
    {
        var (order, first, _) = Order();
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = "C-1",
            Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = first.Id, ConfirmedQuantity = 10m, ConfirmedUnitPrice = 5m, VarianceReason = "As ordered" }],
        };

        var (confirmation, lines) = await Record(order, input);

        Assert.False(confirmation.HasVariance);
        Assert.Equal("As ordered", lines[0].VarianceReason);
        Assert.Null(lines[1].VarianceReason);
    }

    private static OrderConfirmationInput Priced(string number, PurchaseOrderLine line, decimal? quantity = null, decimal? price = null) => new()
    {
        ConfirmationNumber = number,
        Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = line.Id, ConfirmedQuantity = quantity, ConfirmedUnitPrice = price }],
    };

    private (PurchaseOrder Order, PurchaseOrderLine First, PurchaseOrderLine Second) Order(string status = PurchaseOrderStatus.Approved, Action<Supplier>? configure = null, decimal secondQuantity = 10m)
    {
        var order = _harness.AddFulfilmentOrder(status, configure: configure);
        var first = _harness.AddFulfilmentLine(order);
        return (order, first, _harness.AddFulfilmentLine(order, secondQuantity));
    }

    private Task<(PurchaseOrderConfirmation Confirmation, IReadOnlyList<PurchaseOrderConfirmationLine> Lines)> Record(PurchaseOrder order, OrderConfirmationInput input) =>
        _harness.Service<SupplierConfirmationRecorder>().RecordAsync(order, input, CancellationToken.None);
}
