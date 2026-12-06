// <copyright file="ListOverdueProcurementOrdersQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListOverdueProcurementOrdersQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_IsEmptyWithoutOpenOrders()
    {
        var supplier = _harness.AddSupplier();
        _ = _harness.AddOrder(supplier.Id, "PO-1", "2026-11-01", "2026-11-10");

        var result = await _harness.Send(new ListOverdueProcurementOrdersQuery());

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_ReportsALateSentOrderWithItsLateLines()
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-11-01", "2026-11-20", PurchaseOrderStatus.Sent);
        var line = _harness.AddOrderLine(order);

        var result = await _harness.Send(new ListOverdueProcurementOrdersQuery());

        var overdue = Assert.Single(result);
        Assert.Equal((order.Id, 11, 0, true), (overdue.Order.Id, overdue.DaysOverdue, overdue.ReminderCount, overdue.NextReminderDue));
        Assert.Equal([line.Id], overdue.OverdueLineIds);
        Assert.Null(overdue.LastReminderAt);
        Assert.Equal(supplier.Id, overdue.Order.Supplier!.Id);
    }

    [Theory]
    [InlineData(3, false)]
    [InlineData(10, true)]
    public async Task Handle_TheNextReminderIsDueSevenDaysAfterTheLastOne(int daysAgo, bool due)
    {
        var supplier = _harness.AddSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-11-01", "2026-11-20", PurchaseOrderStatus.Sent);
        _ = _harness.AddOrderLine(order);
        var last = _harness.Now.AddDays(-daysAgo);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.ReminderCount), 2);
        ProcurementHarness.SetProperty(order, nameof(PurchaseOrder.LastReminderAt), last);

        var result = await _harness.Send(new ListOverdueProcurementOrdersQuery());

        var overdue = Assert.Single(result);
        Assert.Equal((2, last, due), (overdue.ReminderCount, overdue.LastReminderAt, overdue.NextReminderDue));
    }

    [Fact]
    public async Task Handle_LeavesOutOrdersThatAreNotLateOrDoNotCount()
    {
        var supplier = _harness.AddSupplier();
        var future = _harness.AddOrder(supplier.Id, "PO-1", "2026-11-01", "2026-12-20", PurchaseOrderStatus.Sent);
        _ = _harness.AddOrderLine(future);
        var undated = _harness.AddOrder(supplier.Id, "PO-2", "2026-11-01", status: PurchaseOrderStatus.Sent);
        _ = _harness.AddOrderLine(undated);
        var closed = _harness.AddOrder(supplier.Id, "PO-3", "2026-11-01", "2026-11-10", PurchaseOrderStatus.Sent);
        _ = _harness.AddOrderLine(closed, configure: l => ProcurementHarness.SetProperty(l, nameof(PurchaseOrderLine.IsClosed), true));
        var draft = _harness.AddOrder(supplier.Id, "PO-4", "2026-11-01", "2026-11-10");
        _ = _harness.AddOrderLine(draft);

        var result = await _harness.Send(new ListOverdueProcurementOrdersQuery());

        Assert.Empty(result);
    }

    [Fact]
    public async Task Handle_ListsTheMostOverdueOrderFirst()
    {
        var supplier = _harness.AddSupplier();
        var recent = _harness.AddOrder(supplier.Id, "PO-1", "2026-11-01", "2026-11-25", PurchaseOrderStatus.Sent);
        _ = _harness.AddOrderLine(recent);
        var old = _harness.AddOrder(supplier.Id, "PO-2", "2026-11-02", "2026-11-10", PurchaseOrderStatus.Sent);
        _ = _harness.AddOrderLine(old);

        var result = await _harness.Send(new ListOverdueProcurementOrdersQuery());

        Assert.Equal([old.Id, recent.Id], result.Select(o => o.Order.Id));
        Assert.Equal([21, 6], result.Select(o => o.DaysOverdue));
    }
}
