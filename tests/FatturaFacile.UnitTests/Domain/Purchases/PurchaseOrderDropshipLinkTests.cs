// <copyright file="PurchaseOrderDropshipLinkTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.UnitTests.Domain.Purchases;

public sealed class PurchaseOrderDropshipLinkTests
{
    [Fact]
    public void LinkDropship_MarksTheOrderAsTheSupplierOrderOfASalesOrder()
    {
        var order = New();
        var sales = Guid.NewGuid();

        order.LinkDropship(sales);

        Assert.Equal((sales, true, "sales_order", sales.ToString()), (order.SalesOrderId, order.IsDropship, order.SourceType, order.SourceId));
    }

    [Fact]
    public void NewOrder_IsNotADropship()
    {
        var order = New();

        Assert.Equal((null, false, null, null), (order.SalesOrderId, order.IsDropship, order.SourceType, order.SourceId));
    }

    [Fact]
    public void SetOrderType_AcceptsTheDropshipTypeOfTheDropshipmentEndpoint()
    {
        var order = New();

        order.SetOrderType(PurchaseOrderTypes.Dropship);

        Assert.Equal("dropship", order.OrderType);
    }

    [Fact]
    public void SetOrderType_StillRefusesAnUnknownType() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => New().SetOrderType("mystery"));

    [Fact]
    public void DropshipType_IsNotOfferedByTheOrderEndpoints()
    {
        Assert.DoesNotContain(PurchaseOrderTypes.Dropship, PurchaseOrderTypes.All);
        Assert.False(PurchaseOrderTypes.IsValid(PurchaseOrderTypes.Dropship));
    }

    private static PurchaseOrder New() => new(Guid.NewGuid(), "PO-1", new DateOnly(2026, 12, 1), "EUR");
}
