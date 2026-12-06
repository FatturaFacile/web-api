// <copyright file="ListOrderConfirmationsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;
using MediatR;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListOrderConfirmationsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheConfirmationsWithTheirLinesLatestFirst()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var line = _harness.AddFulfilmentLine(order);
        var older = _harness.AddConfirmation(order, "C-1", ConfirmationReviewStatuses.Rejected, (line, 10m, 5m, null));
        older.StampCreated(_harness.Now.AddDays(-2), null);
        var newer = _harness.AddConfirmation(order, "C-2", ConfirmationReviewStatuses.Pending, (line, 8m, 5m, "2026-12-15"));
        newer.StampCreated(_harness.Now, null);

        var rows = await _harness.Send(new ListOrderConfirmationsQuery(order.Id));

        Assert.Equal(new[] { "C-2", "C-1" }, rows.Select(r => r.ConfirmationNumber));
        Assert.Equal(new[] { ConfirmationReviewStatuses.Pending, ConfirmationReviewStatuses.Rejected }, rows.Select(r => r.ReviewStatus));
        var first = Assert.Single(rows[0].Lines);
        Assert.Equal((line.Id, "8.0000", "-2.0000"), (first.PurchaseOrderLineId, first.ConfirmedQuantity, first.QuantityVariance));
        _ = Assert.Single(rows[1].Lines);
    }

    [Fact]
    public async Task Handle_ListsAConfirmationWithoutLinesWithAnEmptyLineList()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddConfirmation(order);

        var row = Assert.Single(await _harness.Send(new ListOrderConfirmationsQuery(order.Id)));

        Assert.Empty(row.Lines);
    }

    [Fact]
    public async Task Handle_IsEmptyForAnOrderWithoutConfirmations()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);

        var rows = await _harness.Send(new ListOrderConfirmationsQuery(order.Id));

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Handle_IgnoresTheConfirmationsOfOtherOrders()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        var other = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);
        _ = _harness.AddConfirmation(other);

        var rows = await _harness.Send(new ListOrderConfirmationsQuery(order.Id));

        Assert.Empty(rows);
    }

    [Fact]
    public async Task Handle_FailsForAnUnknownOrder()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new ListOrderConfirmationsQuery(Guid.NewGuid())));

        Assert.Equal("purchase_order_not_found", error.Code);
    }

    [Fact]
    public async Task Handle_RejectsANullRequest()
    {
        var handler = _harness.Service<IRequestHandler<ListOrderConfirmationsQuery, IReadOnlyList<PurchaseOrderConfirmationDto>>>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
