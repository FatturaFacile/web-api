// <copyright file="BillingPlanStatusesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class BillingPlanStatusesTests
{
    [Fact]
    public void All_ListsTheThreePlanStatuses() =>
        Assert.Equal(["active", "completed", "cancelled"], BillingPlanStatuses.All);

    [Fact]
    public void Items_UseThePendingInvoicedAndCancelledCodes() =>
        Assert.Equal(["pending", "invoiced", "cancelled", "milestone"], [BillingPlanStatuses.ItemPending, BillingPlanStatuses.ItemInvoiced, BillingPlanStatuses.ItemCancelled, BillingPlanStatuses.MilestoneType]);
}
