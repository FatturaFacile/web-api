// <copyright file="PurchaseOrderReceivingStatusTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderReceivingStatusTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public void Refresh_ReceivesTheOrderWhenEveryLineIsClosed(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var first = _harness.AddFulfilmentLine(order);
        var second = _harness.AddFulfilmentLine(order);
        first.RecordReceived(10m, 10m, closed: true);
        second.RecordReceived(10m, 10m, closed: true);

        PurchaseOrderReceivingStatus.Refresh(order, [first, second]);

        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Fact]
    public void Refresh_ReceivesAnOrderWithoutLines()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Sent);

        PurchaseOrderReceivingStatus.Refresh(order, []);

        Assert.Equal(PurchaseOrderStatus.Received, order.Status);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public void Refresh_MarksTheOrderPartiallyReceivedWhileALineIsOpen(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var received = _harness.AddFulfilmentLine(order);
        var open = _harness.AddFulfilmentLine(order);
        received.RecordReceived(10m, 10m, closed: true);

        PurchaseOrderReceivingStatus.Refresh(order, [received, open]);

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
    }

    [Fact]
    public void Refresh_MarksTheOrderPartiallyReceivedWhenAnOpenLineReceivedSomething()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Confirmed);
        var line = _harness.AddFulfilmentLine(order);
        line.RecordReceived(3m, 3m, closed: false);

        PurchaseOrderReceivingStatus.Refresh(order, [line]);

        Assert.Equal(PurchaseOrderStatus.PartiallyReceived, order.Status);
    }

    [Theory]
    [InlineData(PurchaseOrderStatus.Approved)]
    [InlineData(PurchaseOrderStatus.Sent)]
    [InlineData(PurchaseOrderStatus.Confirmed)]
    [InlineData(PurchaseOrderStatus.PartiallyReceived)]
    public void Refresh_KeepsTheStatusWhenNothingWasReceivedAndALineIsOpen(string status)
    {
        var order = _harness.AddFulfilmentOrder(status);
        var line = _harness.AddFulfilmentLine(order);

        PurchaseOrderReceivingStatus.Refresh(order, [line]);

        Assert.Equal(status, order.Status);
    }

    [Fact]
    public void Refresh_RefusesAMoveTheStateMachineDoesNotAllow()
    {
        var order = _harness.AddFulfilmentOrder(PurchaseOrderStatus.Closed);
        var line = _harness.AddFulfilmentLine(order);
        line.RecordReceived(10m, 10m, closed: true);

        var error = Assert.Throws<RequestValidationException>(() => PurchaseOrderReceivingStatus.Refresh(order, [line]));

        Assert.Equal(["A document in status closed cannot move to received."], error.Errors["status"]);
        Assert.Equal(PurchaseOrderStatus.Closed, order.Status);
    }

    [Fact]
    public void Refresh_RejectsMissingArguments()
    {
        var order = _harness.AddFulfilmentOrder();

        Assert.Throws<ArgumentNullException>(() => PurchaseOrderReceivingStatus.Refresh(null!, []));
        Assert.Throws<ArgumentNullException>(() => PurchaseOrderReceivingStatus.Refresh(order, null!));
    }
}
