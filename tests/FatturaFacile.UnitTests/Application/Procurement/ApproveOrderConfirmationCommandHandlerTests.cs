// <copyright file="ApproveOrderConfirmationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ApproveOrderConfirmationCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ApprovesTheConfirmationAndMovesTheQuantitiesAndDatesToTheOrder()
    {
        var (order, line, confirmation) = Pending(PurchaseOrderStatus.Sent, quantity: 8m, price: 5m, day: "2026-12-15");

        var dto = await _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: false, Notes: "  Checked "));

        Assert.Equal((ConfirmationReviewStatuses.Approved, _harness.ActingUser, _harness.Now, "Checked", false), (dto.ReviewStatus, dto.ReviewedBy, dto.ReviewedAt, dto.ReviewNotes, dto.PriceApplied));
        Assert.Equal(PurchaseOrderStatus.Confirmed, order.Status);
        Assert.Equal(("C-1", _harness.Now, new DateOnly(2026, 12, 15)), (order.SupplierConfirmationNumber, order.ConfirmedAt, order.PromisedDeliveryDate));
        Assert.Equal((8m, new DateOnly(2026, 12, 15)), (line.QuantityConfirmed, line.ConfirmedDeliveryDate));
        Assert.Equal(new DateOnly(2026, 12, 15), order.DeliveryDueDate);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ApplyPriceRepricesTheLinesAndTheTotalsOfTheOrder()
    {
        var (order, line, confirmation) = Pending(PurchaseOrderStatus.Sent, quantity: 10m, price: 6m, day: null);

        var dto = await _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: true, Notes: null));

        Assert.True(dto.PriceApplied);
        Assert.Equal((6m, 60m, 13.2m), (line.UnitPrice, line.LineNetAmount, line.LineTaxAmount));
        Assert.Equal((60m, 13.2m, 73.2m), (order.TotalNet, order.TotalTax, order.TotalGross));
    }

    [Fact]
    public async Task Handle_ApplyPriceLeavesTheOrderAloneWhenThePriceDoesNotChange()
    {
        var (order, line, confirmation) = Pending(PurchaseOrderStatus.Sent, quantity: 8m, price: 5m, day: null);

        var dto = await _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: true, Notes: null));

        Assert.True(dto.PriceApplied);
        Assert.Equal((5m, 50m), (line.UnitPrice, line.LineNetAmount));
        Assert.Equal(0m, order.TotalNet);
    }

    [Fact]
    public async Task Handle_WithoutApplyPriceTheOrderPricesStay()
    {
        var (order, line, confirmation) = Pending(PurchaseOrderStatus.Sent, quantity: 10m, price: 9m, day: null);

        _ = await _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: false, Notes: null));

        Assert.Equal((5m, 50m), (line.UnitPrice, line.LineNetAmount));
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived, PurchaseOrderStatus.PartiallyReceived)]
    public async Task Handle_ConfirmsTheOrderOnlyFromTheConfirmableStatuses(string before, string after)
    {
        var (order, _, confirmation) = Pending(before, quantity: 8m, price: 5m, day: null);

        _ = await _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: false, Notes: null));

        Assert.Equal(after, order.Status);
    }

    [Fact]
    public async Task Handle_JournalsTheConfirmationThenTheApproval()
    {
        var (order, _, confirmation) = Pending(PurchaseOrderStatus.Sent, quantity: 8m, price: 6m, day: "2026-12-15");

        _ = await _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: true, Notes: null));

        Assert.Equal(new[] { "confirmed", "confirmation_approved" }, _harness.Events.Select(e => e.Name));
        var confirmed = _harness.Events[0].Payload!;
        Assert.Equal("2026-12-15", confirmed["promised_delivery_date"]);
        Assert.True((bool)confirmed["price_applied"]!);
        var approved = _harness.Events[1].Payload!;
        Assert.Equal("C-1", approved["confirmation_number"]);
        Assert.True((bool)approved["price_applied"]!);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task Handle_RefusesTheStatusesThatCannotReviewAConfirmation(string status)
    {
        var (order, _, confirmation) = Pending(status, quantity: 8m, price: 5m, day: null);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: false, Notes: null)));

        Assert.Equal("purchase_order_not_reviewable", error.Code);
        Assert.True(confirmation.IsPending);
    }

    [Theory]
    [InlineData(ConfirmationReviewStatuses.Rejected)]
    [InlineData(ConfirmationReviewStatuses.AutoAccepted)]
    public async Task Handle_RefusesAConfirmationThatIsNotWaitingForReview(string reviewStatus)
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var confirmation = _harness.AddConfirmation(order, "C-1", reviewStatus);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: false, Notes: null)));

        Assert.Equal(OrderConfirmationAccess.NotPendingMessage, Assert.Single(error.Errors["review_status"]));
        Assert.Equal(PurchaseOrderStatus.Sent, order.Status);
        Assert.Empty(_harness.Events);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownConfirmation()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ApproveOrderConfirmationCommand(order.Id, Guid.NewGuid(), ApplyPrice: false, Notes: null)));

        Assert.Equal("purchase_order_confirmation_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_FailsForAConfirmationOfAnotherOrder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var other = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var confirmation = _harness.AddConfirmation(other);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ApproveOrderConfirmationCommand(order.Id, confirmation.Id, ApplyPrice: false, Notes: null)));

        Assert.Equal("purchase_order_confirmation_not_found", error.Code);
        Assert.True(confirmation.IsPending);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ApproveOrderConfirmationCommand(Guid.NewGuid(), Guid.NewGuid(), ApplyPrice: false, Notes: null)));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<ApproveOrderConfirmationCommand, PurchaseOrderConfirmationDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private (PurchaseOrder Order, PurchaseOrderLine Line, PurchaseOrderConfirmation Confirmation) Pending(string status, decimal quantity, decimal price, string? day)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var line = _harness.AddFulfilmentLine(order);
        var confirmation = _harness.AddConfirmation(order, "C-1", ConfirmationReviewStatuses.Pending, (line, quantity, price, day));
        return (order, line, confirmation);
    }
}
