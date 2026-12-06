// <copyright file="SalesOrderDropshipTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesOrderDropshipTests
{
    [Fact]
    public void MarkDropship_MakesTheOrderADropshipOrder()
    {
        var order = New();

        order.MarkDropship();

        Assert.Equal("dropship", order.OrderType);
        Assert.False(order.IsCallOff);
    }

    [Fact]
    public void AuthorizeBilling_StoresTheMomentAndTheReference()
    {
        var order = New();
        var moment = new DateTime(2026, 12, 2, 10, 0, 0, DateTimeKind.Utc);

        order.AuthorizeBilling(moment, "DSB-PO-1");

        Assert.Equal((moment, "DSB-PO-1"), (order.BillingAuthorizedAt, order.BillingAuthorizationReference));
    }

    [Fact]
    public void NewOrder_HasNoBillingAuthorization()
    {
        var order = New();

        Assert.Equal((null, null), (order.BillingAuthorizedAt, order.BillingAuthorizationReference));
    }

    private static SalesOrder New() => new(Guid.NewGuid(), "SO-1", new DateOnly(2026, 12, 1), "EUR");
}
