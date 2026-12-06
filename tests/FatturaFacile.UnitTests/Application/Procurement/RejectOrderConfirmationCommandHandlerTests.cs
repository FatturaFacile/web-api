// <copyright file="RejectOrderConfirmationCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

#pragma warning disable IDE0042 // The recorded event is read member by member.

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class RejectOrderConfirmationCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_RejectsTheConfirmationWithTheTrimmedReasonAndKeepsTheOrderUntouched()
    {
        var (order, line, confirmation) = Pending(PurchaseOrderStatus.Sent);

        var dto = await _harness.Send(new RejectOrderConfirmationCommand(order.Id, confirmation.Id, "  Price too high "));

        Assert.Equal((ConfirmationReviewStatuses.Rejected, "Price too high", _harness.ActingUser, _harness.Now), (dto.ReviewStatus, dto.RejectionReason, dto.ReviewedBy, dto.ReviewedAt));
        Assert.Equal(PurchaseOrderStatus.Sent, order.Status);
        Assert.Null(line.QuantityConfirmed);
        Assert.Null(order.SupplierConfirmationNumber);
        _ = Assert.Single(dto.Lines);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public async Task Handle_RejectsInEveryOpenStatus(string status)
    {
        var (order, _, confirmation) = Pending(status);

        _ = await _harness.Send(new RejectOrderConfirmationCommand(order.Id, confirmation.Id, "Not acceptable"));

        Assert.Equal(status, order.Status);
        Assert.False(confirmation.IsPending);
    }

    [Fact]
    public async Task Handle_JournalsTheRejection()
    {
        var (order, _, confirmation) = Pending(PurchaseOrderStatus.Sent);

        _ = await _harness.Send(new RejectOrderConfirmationCommand(order.Id, confirmation.Id, " Late "));

        var recorded = Assert.Single(_harness.Events);
        Assert.Equal((order.Id, "confirmation_rejected"), (recorded.DocumentId, recorded.Name));
        Assert.Equal("C-1", recorded.Payload!["confirmation_number"]);
        Assert.Equal("Late", recorded.Payload["reason"]);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task Handle_RefusesTheStatusesThatCannotReviewAConfirmation(string status)
    {
        var (order, _, confirmation) = Pending(status);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new RejectOrderConfirmationCommand(order.Id, confirmation.Id, "Nope")));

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

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new RejectOrderConfirmationCommand(order.Id, confirmation.Id, "Nope")));

        Assert.Equal(OrderConfirmationAccess.NotPendingMessage, Assert.Single(error.Errors["review_status"]));
        Assert.Empty(_harness.Events);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAConfirmationOfAnotherOrder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var other = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var confirmation = _harness.AddConfirmation(other);

        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RejectOrderConfirmationCommand(order.Id, confirmation.Id, "Nope")));

        Assert.Equal("purchase_order_confirmation_not_found", error.Code);
        Assert.True(confirmation.IsPending);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownConfirmation()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RejectOrderConfirmationCommand(order.Id, Guid.NewGuid(), "Nope")));
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RejectOrderConfirmationCommand(Guid.NewGuid(), Guid.NewGuid(), "Nope")));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<RejectOrderConfirmationCommand, PurchaseOrderConfirmationDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private (PurchaseOrder Order, PurchaseOrderLine Line, PurchaseOrderConfirmation Confirmation) Pending(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var line = _harness.AddFulfilmentLine(order);
        var confirmation = _harness.AddConfirmation(order, "C-1", ConfirmationReviewStatuses.Pending, (line, 8m, 5m, null));
        return (order, line, confirmation);
    }
}
