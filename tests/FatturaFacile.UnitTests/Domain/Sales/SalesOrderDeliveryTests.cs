// <copyright file="SalesOrderDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesOrderDeliveryTests
{
    [Fact]
    public void RecordDelivery_OfPartOfTheLines_PutsTheOrderInFulfillment()
    {
        var order = ConfirmedOrder();
        var lines = new[] { Line(order, quantity: 5m, delivered: 5m), Line(order, quantity: 4m, delivered: 1m) };

        order.RecordDelivery(lines);

        Assert.Equal((SalesOrderStatus.InFulfillment, SalesOrder.FulfillmentPartial), (order.Status, order.FulfillmentStatus));
    }

    [Fact]
    public void RecordDelivery_OfEveryLine_ShipsTheOrder()
    {
        var order = ConfirmedOrder();

        order.RecordDelivery([Line(order, quantity: 5m, delivered: 5m), Line(order, quantity: 4m, delivered: 6m)]);

        Assert.Equal((SalesOrderStatus.Shipped, SalesOrder.FulfillmentFulfilled), (order.Status, order.FulfillmentStatus));
    }

    [Fact]
    public void RecordDelivery_OfNothing_KeepsTheOrderUnfulfilledInFulfillment()
    {
        var order = ConfirmedOrder();

        order.RecordDelivery([Line(order, quantity: 5m, delivered: 0m)]);

        Assert.Equal((SalesOrderStatus.InFulfillment, SalesOrder.FulfillmentUnfulfilled), (order.Status, order.FulfillmentStatus));
    }

    [Fact]
    public void RecordDelivery_OfAClosedOrder_IsRefused()
    {
        var order = ConfirmedOrder();
        order.Cancel("no longer needed");

        Assert.Throws<BusinessRuleViolationException>(() => order.RecordDelivery([Line(order, quantity: 1m, delivered: 1m)]));
        Assert.Throws<ArgumentNullException>(() => order.RecordDelivery(null!));
    }

    [Fact]
    public void RecordDeliveryReverted_FollowsTheRemainingDeliveredQuantitiesAndKeepsTheStatus()
    {
        var order = ConfirmedOrder();
        order.RecordDelivery([Line(order, quantity: 5m, delivered: 2m)]);

        order.RecordDeliveryReverted([Line(order, quantity: 5m, delivered: 2m)]);
        Assert.Equal(SalesOrder.FulfillmentPartial, order.FulfillmentStatus);

        order.RecordDeliveryReverted([Line(order, quantity: 5m, delivered: 0m)]);
        Assert.Equal((SalesOrder.FulfillmentUnfulfilled, SalesOrderStatus.InFulfillment), (order.FulfillmentStatus, order.Status));
        Assert.Throws<ArgumentNullException>(() => order.RecordDeliveryReverted(null!));
    }

    private static SalesOrder ConfirmedOrder()
    {
        var order = new SalesOrder(Guid.NewGuid(), "SO-1", new DateOnly(2026, 3, 1), "EUR");
        order.Confirm(new DateTime(2026, 3, 1, 0, 0, 0, DateTimeKind.Utc));
        return order;
    }

    private static SalesOrderItem Line(SalesOrder order, decimal quantity, decimal delivered)
    {
        var item = new SalesOrderItem(order.Id, "Line", quantity, 10m, 22m);
        item.SetFulfillment(delivered, 0m, 0m);
        return item;
    }
}
