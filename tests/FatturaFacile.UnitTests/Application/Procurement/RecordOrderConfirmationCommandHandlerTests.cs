// <copyright file="RecordOrderConfirmationCommandHandlerTests.cs" company="Fattura Facile">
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

public sealed class RecordOrderConfirmationCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_AConfirmationThatMatchesTheOrderIsAcceptedAndConfirmsIt()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var line = _harness.AddFulfilmentLine(order);

        var dto = await _harness.Send(new RecordOrderConfirmationCommand(order.Id, new OrderConfirmationInput { ConfirmationNumber = " SC-1 " }));

        Assert.Equal(("SC-1", ConfirmationReviewStatuses.AutoAccepted, false, false), (dto.ConfirmationNumber, dto.ReviewStatus, dto.HasVariance, dto.RequiresReview));
        Assert.Equal(new DateOnly(2026, 12, 1), dto.ConfirmedAt);
        Assert.NotNull(dto.AppliedAt);
        Assert.Equal(PurchaseOrderStatus.Confirmed, order.Status);
        Assert.Equal(("SC-1", new DateOnly(2026, 12, 10)), (order.SupplierConfirmationNumber, order.PromisedDeliveryDate));
        Assert.Equal(10m, line.QuantityConfirmed);
        var row = Assert.Single(dto.Lines);
        Assert.Equal((line.Id, "10.0000", "0.0000"), (row.PurchaseOrderLineId, row.ConfirmedQuantity, row.QuantityVariance));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ALaterDeliveryDateIsAVarianceThatNeedsNoReview()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Approved);
        var line = _harness.AddFulfilmentLine(order);
        var input = new OrderConfirmationInput { ConfirmationNumber = "SC-1", ConfirmedDeliveryDate = "2026-12-20" };

        var dto = await _harness.Send(new RecordOrderConfirmationCommand(order.Id, input));

        Assert.Equal((true, false, ConfirmationReviewStatuses.AutoAccepted), (dto.HasVariance, dto.RequiresReview, dto.ReviewStatus));
        Assert.Equal(new DateOnly(2026, 12, 20), dto.PromisedDeliveryDate);
        Assert.Equal(10, Assert.Single(dto.Lines).DeliveryDelayDays);
        Assert.Equal(new DateOnly(2026, 12, 20), line.PromisedDeliveryDate);
        Assert.Equal(PurchaseOrderStatus.Confirmed, order.Status);
    }

    [Fact]
    public async Task Handle_AQuantityVarianceWaitsForReviewAndLeavesTheOrderAlone()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var line = _harness.AddFulfilmentLine(order);
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = "SC-1",
            Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = line.Id, ConfirmedQuantity = 8m, VarianceReason = "Short stock" }],
        };

        var dto = await _harness.Send(new RecordOrderConfirmationCommand(order.Id, input));

        Assert.Equal((true, true, ConfirmationReviewStatuses.Pending), (dto.HasVariance, dto.RequiresReview, dto.ReviewStatus));
        Assert.Equal(("-2.0000", "Short stock"), (dto.QuantityVarianceTotal, Assert.Single(dto.Lines).VarianceReason));
        Assert.Null(dto.AppliedAt);
        Assert.Equal(PurchaseOrderStatus.Sent, order.Status);
        Assert.Null(line.QuantityConfirmed);
        Assert.Equal("confirmation_pending_review", Assert.Single(_harness.Events).Name);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Draft)]
    [InlineData(PurchaseOrderStatus.PendingApproval)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    [InlineData(PurchaseOrderStatus.Received)]
    [InlineData(PurchaseOrderStatus.Closed)]
    [InlineData(PurchaseOrderStatus.Cancelled)]
    public async Task Handle_RefusesTheStatusesThatCannotBeConfirmed(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        _ = _harness.AddFulfilmentLine(order);

        var error = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new RecordOrderConfirmationCommand(order.Id, new OrderConfirmationInput { ConfirmationNumber = "SC-1" })));

        Assert.Equal("purchase_order_not_confirmable", error.Code);
        Assert.Empty(_harness.Repository<PurchaseOrderConfirmation>().Items);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsWhenALineDoesNotBelongToTheOrder()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddFulfilmentLine(order);
        var input = new OrderConfirmationInput
        {
            ConfirmationNumber = "SC-1",
            Lines = [new OrderConfirmationLineInput { PurchaseOrderLineId = Guid.NewGuid(), ConfirmedQuantity = 1m }],
        };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new RecordOrderConfirmationCommand(order.Id, input)));

        Assert.Equal("lines.0.purchase_order_line_id", Assert.Single(error.Errors.Keys));
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new RecordOrderConfirmationCommand(Guid.NewGuid(), new OrderConfirmationInput { ConfirmationNumber = "SC-1" })));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<RecordOrderConfirmationCommand, PurchaseOrderConfirmationDto>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
