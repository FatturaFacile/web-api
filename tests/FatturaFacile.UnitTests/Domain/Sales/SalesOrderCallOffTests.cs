// <copyright file="SalesOrderCallOffTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesOrderCallOffTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    [Fact]
    public void New_IsAStandardOrderWithoutAnAgreement()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-1", Today, "EUR");

        Assert.Equal(("standard", null, false), (order.OrderType, order.BlanketAgreementId, order.IsCallOff));
        Assert.Equal(SalesOrder.OrderTypeStandard, order.OrderType);
    }

    [Fact]
    public void MarkCallOff_LinksTheAgreementAndKeepsTheDelivery()
    {
        var agreement = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var order = new SalesOrder(Guid.NewGuid(), "SO-1", Today, "EUR");

        order.MarkCallOff(agreement, warehouse, Today.AddDays(10));

        Assert.Equal(("call_off", agreement, warehouse, Today.AddDays(10)), (order.OrderType, order.BlanketAgreementId, order.WarehouseId, order.RequestedDeliveryDate));
        Assert.True(order.IsCallOff);
        Assert.Equal(SalesOrder.OrderTypeCallOff, order.OrderType);
    }

    [Fact]
    public void MarkCallOff_WithoutWarehouseOrDate_LeavesThemEmpty()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-1", Today, "EUR");

        order.MarkCallOff(Guid.NewGuid(), warehouseId: null, requestedDeliveryDate: null);

        Assert.Null(order.WarehouseId);
        Assert.Null(order.RequestedDeliveryDate);
        Assert.True(order.IsCallOff);
    }

    [Fact]
    public void LinkBlanketLine_StoresOrClearsTheAgreementLine()
    {
        var line = Guid.NewGuid();
        var item = new SalesOrderItem(Guid.NewGuid(), "Widget", 1m, 10m, 22m);
        Assert.Null(item.BlanketAgreementLineId);

        item.LinkBlanketLine(line);
        Assert.Equal(line, item.BlanketAgreementLineId);

        item.LinkBlanketLine(null);
        Assert.Null(item.BlanketAgreementLineId);
    }
}
