// <copyright file="PurchaseOrderFulfilmentGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderFulfilmentGuardTests : IDisposable
{
    private static readonly string[] AllStatuses =
    [
        PurchaseOrderStatus.Draft,
        PurchaseOrderStatus.PendingApproval,
        PurchaseOrderStatus.Approved,
        PurchaseOrderStatus.Rejected,
        PurchaseOrderStatus.Sent,
        PurchaseOrderStatus.Confirmed,
        PurchaseOrderStatus.PartiallyReceived,
        PurchaseOrderStatus.Received,
        PurchaseOrderStatus.Closed,
        PurchaseOrderStatus.Cancelled,
    ];

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public void StatusLists_MatchTheContract()
    {
        Assert.Equal(["approved", "sent", "confirmed", "partially_received"], PurchaseOrderFulfilmentGuard.OpenStatuses);
        Assert.Equal(["approved", "sent", "confirmed"], PurchaseOrderFulfilmentGuard.ConfirmableStatuses);
        Assert.Equal(["sent", "confirmed", "partially_received"], PurchaseOrderFulfilmentGuard.RemindableStatuses);
    }

    [Fact]
    public void RequireClosable_AllowsTheOrdersThatCanMoveToClosed() =>
        Verify(PurchaseOrderFulfilmentGuard.RequireClosable, ProcurementErrors.PurchaseOrderNotClosable, "approved", "sent", "confirmed", "partially_received", "received");

    [Fact]
    public void RequireReopenable_AllowsOnlyAClosedOrder() =>
        Verify(PurchaseOrderFulfilmentGuard.RequireReopenable, ProcurementErrors.PurchaseOrderNotReopenable, "closed");

    [Fact]
    public void RequireDispatchable_AllowsTheOpenOrders() =>
        Verify(PurchaseOrderFulfilmentGuard.RequireDispatchable, ProcurementErrors.PurchaseOrderNotDispatchable, "approved", "sent", "confirmed", "partially_received");

    [Fact]
    public void RequireConfirmable_AllowsApprovedSentAndConfirmedOrders() =>
        Verify(PurchaseOrderFulfilmentGuard.RequireConfirmable, ProcurementErrors.PurchaseOrderNotConfirmable, "approved", "sent", "confirmed");

    [Fact]
    public void RequireReviewable_AllowsTheOpenOrders() =>
        Verify(PurchaseOrderFulfilmentGuard.RequireReviewable, ProcurementErrors.PurchaseOrderNotReviewable, "approved", "sent", "confirmed", "partially_received");

    [Fact]
    public void RequireRemindable_AllowsSentConfirmedAndPartiallyReceivedOrders() =>
        Verify(PurchaseOrderFulfilmentGuard.RequireRemindable, ProcurementErrors.PurchaseOrderNotRemindable, "sent", "confirmed", "partially_received");

    [Fact]
    public void RequireReceivable_AllowsTheReceivableStatusesToAnotherUser() =>
        Verify(order => PurchaseOrderFulfilmentGuard.RequireReceivable(order, Guid.NewGuid()), ProcurementErrors.PurchaseOrderNotReceivable, "approved", "sent", "confirmed", "partially_received");

    [Fact]
    public void RequireReceivable_AllowsAnOrderWithoutACreator()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Approved);

        PurchaseOrderFulfilmentGuard.RequireReceivable(order, Guid.NewGuid());

        Assert.Null(order.CreatedBy);
    }

    [Fact]
    public void RequireReceivable_AllowsAnOrderCreatedByAnotherUser()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent, creator: Guid.NewGuid());

        PurchaseOrderFulfilmentGuard.RequireReceivable(order, Guid.NewGuid());

        Assert.NotNull(order.CreatedBy);
    }

    [Fact]
    public void RequireReceivable_RefusesTheCreatorOfTheOrder()
    {
        var creator = Guid.NewGuid();
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Approved, creator: creator);

        var error = Assert.Throws<ForbiddenAccessException>(() => PurchaseOrderFulfilmentGuard.RequireReceivable(order, creator));

        Assert.Equal(ProcurementErrors.PurchaseOrderNotReceivable, error.Code);
    }

    [Fact]
    public void Guards_RejectAMissingOrder()
    {
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderFulfilmentGuard.RequireClosable(null!));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderFulfilmentGuard.RequireReopenable(null!));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderFulfilmentGuard.RequireDispatchable(null!));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderFulfilmentGuard.RequireConfirmable(null!));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderFulfilmentGuard.RequireReviewable(null!));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderFulfilmentGuard.RequireRemindable(null!));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderFulfilmentGuard.RequireReceivable(null!, Guid.NewGuid()));
    }

    private void Verify(Action<PurchaseOrder> require, string code, params string[] allowed)
    {
        foreach (var status in AllStatuses)
        {
            var order = _harness.AddFulfilmentOrder(status);
            if (allowed.Contains(status, StringComparer.Ordinal))
            {
                require(order);
                continue;
            }

            var error = Assert.Throws<ForbiddenAccessException>(() => require(order));
            Assert.Equal(code, error.Code);
        }
    }
}
