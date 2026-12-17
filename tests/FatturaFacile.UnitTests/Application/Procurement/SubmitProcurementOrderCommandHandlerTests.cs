// <copyright file="SubmitProcurementOrderCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class SubmitProcurementOrderCommandHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_WithoutAMatrixTheOrderIsApprovedAtOnceByTheActingUser()
    {
        var order = Draft(500m, withLine: true);

        var dto = await _harness.Send(new SubmitProcurementOrderCommand(order.Id));

        Assert.Equal((PurchaseOrderStatus.Approved, _harness.ActingUser, false), (dto.Status, dto.ApprovedBy, dto.IsLocked));
        Assert.Equal((_harness.Now, _harness.Now), (dto.SubmittedAt, dto.ApprovedAt));
        Assert.Equal("approved", Assert.Single(_harness.Events).Name);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.AtLeastOnce);
    }

    [Fact]
    public async Task Handle_AMatchingMatrixTierPutsTheOrderOnHoldForApproval()
    {
        _ = _harness.AddMatrix("M", levels: [1]);
        var order = Draft(500m, withLine: true);

        var dto = await _harness.Send(new SubmitProcurementOrderCommand(order.Id));

        Assert.Equal((PurchaseOrderStatus.PendingApproval, true, _harness.Now), (dto.Status, dto.IsLocked, dto.SubmittedAt));
        Assert.Null(dto.ApprovedAt);
        Assert.Equal("submitted", Assert.Single(_harness.Events).Name);
    }

    [Fact]
    public async Task Handle_RefusesAnOrderWithoutLinesAndWithoutAmount()
    {
        var order = Draft(0m, withLine: false);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _harness.Send(new SubmitProcurementOrderCommand(order.Id)));

        Assert.Contains("lines", error.Errors.Keys);
        Assert.Empty(_harness.Events);
        Assert.Equal(PurchaseOrderStatus.Draft, order.Status);
    }

    [Fact]
    public async Task Handle_AcceptsAnOrderWithLinesButNoAmount()
    {
        var order = Draft(0m, withLine: true);

        var dto = await _harness.Send(new SubmitProcurementOrderCommand(order.Id));

        Assert.Equal(PurchaseOrderStatus.Approved, dto.Status);
    }

    [Fact]
    public async Task Handle_AcceptsAnOrderWithAnAmountButNoLines()
    {
        var order = Draft(100m, withLine: false);

        var dto = await _harness.Send(new SubmitProcurementOrderCommand(order.Id));

        Assert.Equal(PurchaseOrderStatus.Approved, dto.Status);
    }

    [Fact]
    public async Task Handle_RefusesALockedDraftAndAnOrderThatIsNotADraft()
    {
        var locked = Draft(100m, withLine: true);
        ProcurementHarness.SetProperty(locked, nameof(PurchaseOrder.IsLocked), true);
        var sent = Draft(100m, withLine: true);
        ProcurementHarness.ForceStatus(sent, PurchaseOrderStatus.Sent);

        var first = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new SubmitProcurementOrderCommand(locked.Id)));
        var second = await Assert.ThrowsAsync<ForbiddenAccessException>(() => _harness.Send(new SubmitProcurementOrderCommand(sent.Id)));

        Assert.Equal("purchase_order_not_submittable", first.Code);
        Assert.Equal("purchase_order_not_submittable", second.Code);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new SubmitProcurementOrderCommand(Guid.NewGuid())));

    private PurchaseOrder Draft(decimal total, bool withLine)
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        order.SetTotals(total, 0m, total);
        if (withLine)
        {
            _ = _harness.AddOrderLine(order, 1m, total);
        }

        return order;
    }
}
