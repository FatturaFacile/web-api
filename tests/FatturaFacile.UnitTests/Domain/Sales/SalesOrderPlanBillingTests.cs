// <copyright file="SalesOrderPlanBillingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesOrderPlanBillingTests
{
    [Fact]
    public void RecordPlanBilling_WithPendingItems_MarksTheOrderPartiallyBilled()
    {
        var order = Create();

        order.RecordPlanBilling(fullyBilled: false);

        Assert.Equal(SalesOrder.BillingPartiallyBilled, order.BillingStatus);
    }

    [Fact]
    public void RecordPlanBilling_WhenEveryItemIsInvoiced_MarksTheOrderBilled()
    {
        var order = Create();

        order.RecordPlanBilling(fullyBilled: true);

        Assert.Equal(SalesOrder.BillingBilled, order.BillingStatus);
    }

    private static SalesOrder Create() => new(Guid.NewGuid(), "SO-1", new DateOnly(2026, 6, 15), "EUR");
}
