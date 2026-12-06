// <copyright file="BillingScheduleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class BillingScheduleTests
{
    private static readonly DateOnly Start = new(2026, 7, 1);
    private static readonly DateOnly End = new(2026, 9, 1);

    [Fact]
    public void New_StartsActiveAsAMilestonePlanWithNothingPlanned()
    {
        var customer = Guid.NewGuid();
        var order = Guid.NewGuid();

        var plan = new BillingSchedule(customer, order, " BP-2026-0001 ", " chf ");

        Assert.Equal((customer, order, "BP-2026-0001", "CHF"), (plan.CustomerId, plan.SalesOrderId, plan.ScheduleNumber, plan.Currency));
        Assert.Equal((BillingPlanStatuses.Active, BillingPlanStatuses.MilestoneType), (plan.Status, plan.ScheduleType));
        Assert.Equal((0m, 0m, 0m), (plan.TotalAmount, plan.BilledAmount, plan.RemainingAmount));
        Assert.Equal((null, null, null, null), (plan.EndDate, plan.NextBillingDate, plan.Frequency, plan.TenantId));
        Assert.Null(plan.CustomerAgreementId);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void New_ABlankNumber_IsRejected(string number) =>
        Assert.Throws<ArgumentException>(() => new BillingSchedule(Guid.NewGuid(), Guid.NewGuid(), number, "EUR"));

    [Fact]
    public void New_ANumberBeyondTheLimit_IsRejected() =>
        Assert.ThrowsAny<ArgumentException>(() => new BillingSchedule(Guid.NewGuid(), Guid.NewGuid(), new string('x', BillingSchedule.NumberMaxLength + 1), "EUR"));

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("EURO")]
    [InlineData("EU")]
    public void New_AnInvalidCurrency_IsRejected(string currency) =>
        Assert.ThrowsAny<ArgumentException>(() => new BillingSchedule(Guid.NewGuid(), Guid.NewGuid(), "BP-1", currency));

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var tenant = Guid.NewGuid();
        var plan = Create();

        plan.AssignTenant(tenant);

        Assert.Equal(tenant, plan.TenantId);
    }

    [Fact]
    public void Plan_SetsTheTotalTheWindowAndTheFirstBillingDate()
    {
        var plan = Create();

        plan.Plan(900m, Start, End);

        Assert.Equal((900m, 0m, 900m), (plan.TotalAmount, plan.BilledAmount, plan.RemainingAmount));
        Assert.Equal((Start, End, Start), (plan.StartDate, plan.EndDate, plan.NextBillingDate));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Plan_ANonPositiveTotal_IsRejected(int total) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Create().Plan(total, Start, End));

    [Fact]
    public void RecordBilling_WithAPendingItem_KeepsThePlanActiveAndMovesTheNextDate()
    {
        var plan = Create();
        plan.Plan(900m, Start, End);

        plan.RecordBilling(300m, End);

        Assert.Equal((BillingPlanStatuses.Active, 300m, 600m, (DateOnly?)End), (plan.Status, plan.BilledAmount, plan.RemainingAmount, plan.NextBillingDate));
    }

    [Fact]
    public void RecordBilling_WithoutPendingItems_CompletesThePlan()
    {
        var plan = Create();
        plan.Plan(900m, Start, End);

        plan.RecordBilling(900m, nextTargetDate: null);

        Assert.Equal((BillingPlanStatuses.Completed, 900m, 0m, null), (plan.Status, plan.BilledAmount, plan.RemainingAmount, plan.NextBillingDate));
    }

    [Fact]
    public void Cancel_CancelsThePlanAndClearsTheNextDate()
    {
        var plan = Create();
        plan.Plan(900m, Start, End);

        plan.Cancel();

        Assert.Equal((BillingPlanStatuses.Cancelled, null), (plan.Status, plan.NextBillingDate));
    }

    private static BillingSchedule Create() => new(Guid.NewGuid(), Guid.NewGuid(), "BP-1", "EUR");
}
