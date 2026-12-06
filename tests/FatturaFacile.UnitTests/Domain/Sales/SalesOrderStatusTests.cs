// <copyright file="SalesOrderStatusTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class SalesOrderStatusTests
{
    [Fact]
    public void Machine_ListsTheTenStatuses() =>
        Assert.Equal(
            ["draft", "confirmed", "approved", "on_hold", "in_production", "in_fulfillment", "shipped", "completed", "cancelled", "rejected"],
            SalesOrderStatus.Machine.Statuses);

    [Theory]
    [InlineData(SalesOrderStatus.Draft, SalesOrderStatus.Confirmed, true)]
    [InlineData(SalesOrderStatus.Draft, SalesOrderStatus.Completed, true)]
    [InlineData(SalesOrderStatus.Draft, SalesOrderStatus.Rejected, true)]
    [InlineData(SalesOrderStatus.Confirmed, SalesOrderStatus.Approved, true)]
    [InlineData(SalesOrderStatus.Confirmed, SalesOrderStatus.Draft, false)]
    [InlineData(SalesOrderStatus.Approved, SalesOrderStatus.Confirmed, true)]
    [InlineData(SalesOrderStatus.Approved, SalesOrderStatus.Rejected, false)]
    [InlineData(SalesOrderStatus.OnHold, SalesOrderStatus.Confirmed, true)]
    [InlineData(SalesOrderStatus.OnHold, SalesOrderStatus.Rejected, true)]
    [InlineData(SalesOrderStatus.OnHold, SalesOrderStatus.Shipped, false)]
    [InlineData(SalesOrderStatus.InProduction, SalesOrderStatus.InFulfillment, true)]
    [InlineData(SalesOrderStatus.InProduction, SalesOrderStatus.Confirmed, false)]
    [InlineData(SalesOrderStatus.InFulfillment, SalesOrderStatus.Cancelled, true)]
    [InlineData(SalesOrderStatus.InFulfillment, SalesOrderStatus.InProduction, false)]
    [InlineData(SalesOrderStatus.Shipped, SalesOrderStatus.Completed, true)]
    [InlineData(SalesOrderStatus.Shipped, SalesOrderStatus.Cancelled, false)]
    [InlineData(SalesOrderStatus.Completed, SalesOrderStatus.Cancelled, false)]
    [InlineData(SalesOrderStatus.Cancelled, SalesOrderStatus.Draft, false)]
    [InlineData(SalesOrderStatus.Rejected, SalesOrderStatus.Confirmed, false)]
    [InlineData(SalesOrderStatus.Confirmed, SalesOrderStatus.Confirmed, true)]
    public void Machine_FollowsTheLaravelTransitionTable(string from, string to, bool expected) =>
        Assert.Equal(expected, SalesOrderStatus.Machine.Allows(from, to));

    [Theory]
    [InlineData(SalesOrderStatus.Completed)]
    [InlineData(SalesOrderStatus.Cancelled)]
    [InlineData(SalesOrderStatus.Rejected)]
    public void FinalStatuses_HaveNoTarget(string status) =>
        Assert.True(SalesOrderStatus.Machine.IsFinal(status));

    [Fact]
    public void Manual_ListsTheStatusesAUserMayGive() =>
        Assert.Equal(["draft", "confirmed", "in_production", "shipped", "completed", "cancelled"], SalesOrderStatus.Manual);

    [Theory]
    [InlineData(SalesOrderStatus.Shipped, true)]
    [InlineData(SalesOrderStatus.Completed, true)]
    [InlineData(SalesOrderStatus.Cancelled, true)]
    [InlineData(SalesOrderStatus.Rejected, true)]
    [InlineData(SalesOrderStatus.Draft, false)]
    [InlineData(SalesOrderStatus.Confirmed, false)]
    [InlineData(SalesOrderStatus.InFulfillment, false)]
    [InlineData(null, false)]
    public void AreLinesLocked_IsTrueForTheClosedStatuses(string? status, bool expected) =>
        Assert.Equal(expected, SalesOrderStatus.AreLinesLocked(status));
}
