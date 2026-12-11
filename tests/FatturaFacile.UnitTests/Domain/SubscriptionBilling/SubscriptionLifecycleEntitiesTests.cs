// <copyright file="SubscriptionLifecycleEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.UnitTests.Domain.SubscriptionBilling;

public sealed class SubscriptionLifecycleEntitiesTests
{
    private static readonly DateTime Now = new(2027, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void ASubscription_Pauses_Resumes_AndMovesItsPeriod()
    {
        var subscription = NewSubscription();

        subscription.Pause(Now, new string('r', 300), new DateOnly(2027, 4, 1));
        Assert.Equal((SubscriptionStatuses.Paused, 255, new DateOnly(2027, 4, 1), Now), (subscription.Status, subscription.PauseReason!.Length, subscription.ResumeOn!.Value, subscription.PausedAt!.Value));
        subscription.MovePeriod(new DateOnly(2027, 5, 1), new DateOnly(2027, 5, 31));
        subscription.Resume();

        Assert.Equal((SubscriptionStatuses.Active, null, null, null), (subscription.Status, subscription.PauseReason, subscription.ResumeOn, subscription.PausedAt));
        Assert.Equal((new DateOnly(2027, 5, 1), new DateOnly(2027, 5, 31)), (subscription.CurrentPeriodStart, subscription.CurrentPeriodEnd));
        Assert.Equal(subscription.StartDate, subscription.Anchor);
        _ = Assert.Throws<ArgumentNullException>(() => subscription.Pause(Now, null!, null));
    }

    [Fact]
    public void ASubscription_Cancels_Closes_AndExtendsItsTerm()
    {
        var subscription = NewSubscription();
        var effective = new DateOnly(2027, 6, 1);

        subscription.Cancel(new string('c', 200), CancellationReasonCodes.Other, CancellationTypes.EndOfTerm, atPeriodEnd: true, effective, cancelledAt: null);
        Assert.Equal((150, true, effective, null), (subscription.CancellationReason!.Length, subscription.CancelAtPeriodEnd, subscription.CancellationEffectiveDate!.Value, subscription.CancelledAt));
        subscription.Cancel("x", CancellationReasonCodes.NonPayment, CancellationTypes.Immediate, atPeriodEnd: false, effective, Now);
        subscription.Close(SubscriptionStatuses.Cancelled, effective, Now.AddDays(1));
        subscription.Close(SubscriptionStatuses.Expired, effective, Now.AddDays(2));
        subscription.ExtendTerm(new DateOnly(2029, 1, 1));
        subscription.ChangePlan(Guid.Empty);
        subscription.RecordBilling(Now);
        subscription.SetStatus(SubscriptionStatuses.PastDue);

        Assert.Equal((Now, new DateOnly(2029, 1, 1), Now, SubscriptionStatuses.PastDue), (subscription.CancelledAt!.Value, subscription.TermEndDate!.Value, subscription.LastBilledAt!.Value, subscription.Status));
        Assert.Equal(Guid.Empty, subscription.PlanId);
        _ = Assert.Throws<ArgumentNullException>(() => subscription.Cancel(null!, "x", "y", atPeriodEnd: false, effective, null));
    }

    [Fact]
    public void ASubscription_ConfiguresAndRecordsItsIndexation()
    {
        var subscription = NewSubscription();

        subscription.ConfigureIndexation(InflationIndexTypes.Lik, 75.555m, 3.12345m, new DateOnly(2027, 1, 1), new DateOnly(2028, 1, 1));
        Assert.Equal((InflationIndexTypes.Lik, 75.56m, 3.123m), (subscription.IndexationType, subscription.IndexationRatioPercent, subscription.IndexationCapPercent));
        subscription.RecordIndexation(new DateOnly(2027, 11, 1), new DateOnly(2029, 1, 1), Now);
        Assert.Equal((new DateOnly(2027, 11, 1), new DateOnly(2029, 1, 1), Now), (subscription.IndexationBaseMonth!.Value, subscription.NextIndexationDate!.Value, subscription.LastIndexedAt!.Value));
        subscription.ConfigureIndexation(null, 50m, 5m, new DateOnly(2027, 1, 1), new DateOnly(2028, 1, 1));

        Assert.Equal((null, 100m, null, null, null), (subscription.IndexationType, subscription.IndexationRatioPercent, subscription.IndexationCapPercent, subscription.IndexationBaseMonth, subscription.NextIndexationDate));
    }

    [Fact]
    public void AnItem_ChangesPlanQuantityAndFactor()
    {
        var item = new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.Plan, "Old", 1m, 10m);
        var plan = Guid.NewGuid();

        item.Reprice(plan, new string('p', 300), 20.00005m, null);
        Assert.Equal((plan, 255, 20.0001m, 1m), (item.PlanId, item.Description.Length, item.UnitPrice, item.Quantity));
        item.Reprice(plan, "New", 20m, 4m);
        item.ChangeQuantity(5.55555m);
        item.SetPriceFactor(1.0300000049m);

        Assert.Equal(("New", 5.5556m, 1.03m), (item.Description, item.Quantity, item.PriceFactor));
        _ = Assert.Throws<ArgumentNullException>(() => item.Reprice(plan, null!, 1m, null));
    }

    [Fact]
    public void AVersion_RecordsItsProration()
    {
        var version = new SubscriptionVersion(Guid.NewGuid(), 2, new DateOnly(2027, 1, 1), SubscriptionChangeTypes.Upgrade, 10m, 20m, "{}");

        version.RecordProration(-3.456m);

        Assert.Equal((-3.46m, 10m), (version.ProrationAmount, version.MrrDelta));
    }

    [Fact]
    public void AnInvoiceSchedule_MovesThroughItsStatuses()
    {
        var day = new DateOnly(2027, 1, 1);
        var schedule = new InvoiceSchedule(Guid.NewGuid(), InvoiceScheduleKinds.Recurring, day, day, day.AddDays(30), InvoiceScheduleStatuses.Processing);
        var invoice = Guid.NewGuid();
        var run = Guid.NewGuid();

        schedule.Claim(10.005m);
        schedule.AssignRun(run);
        Assert.Equal((10.01m, run), (schedule.NetAmount, schedule.BillingRunId));
        schedule.Fail(new string('e', 1200));
        Assert.Equal((InvoiceScheduleStatuses.Failed, 1000), (schedule.Status, schedule.Error!.Length));
        schedule.MarkInvoiced(invoice, 12.2m, 10m);
        Assert.Equal((InvoiceScheduleStatuses.Invoiced, invoice, 12.2m, 10m, null), (schedule.Status, schedule.InvoiceId, schedule.EstimatedAmount, schedule.NetAmount, schedule.Error));
        var credit = Guid.NewGuid();
        schedule.MarkCredited(invoice, credit, 6.1m, 5m);
        Assert.Equal((credit, -6.1m, -5m), (schedule.CreditNoteId, schedule.EstimatedAmount, schedule.NetAmount));
        schedule.Skip("nothing");
        Assert.Equal((InvoiceScheduleStatuses.Skipped, "nothing"), (schedule.Status, schedule.Error));
        schedule.AssignTenant(run);
        schedule.AssignCompany(run);
        Assert.Equal((run, run), (schedule.TenantId, schedule.CompanyId));
        _ = Assert.Throws<ArgumentNullException>(() => schedule.Skip(null!));
        _ = Assert.Throws<ArgumentNullException>(() => schedule.Fail(null!));
    }

    [Fact]
    public void ADunningRecord_CountsFailures_AndEscalates()
    {
        var record = new DunningRecord(Guid.NewGuid(), Guid.NewGuid(), dunningPolicyId: null);

        record.RecordFailure(1, Now.AddDays(3), new string('r', 300), Now, "[1]");
        Assert.Equal((DunningRecordStatuses.Active, DunningActions.Opened, 1, 255, "[1]"), (record.Status, record.ActionTaken, record.RetryCount, record.LastFailureReason!.Length, record.CommunicationsLog));
        record.Escalate(2, Now, "[2]");
        record.AssignTenant(Guid.Empty);

        Assert.Equal((2, DunningActions.FormalNotice, Now), (record.DunningLevel, record.ActionTaken, record.LastActionAt!.Value));
        Assert.Equal(new[] { DunningActions.PaymentReminder, DunningActions.FormalNotice, DunningActions.SubscriptionSuspended, DunningActions.SubscriptionCancelled }, Enumerable.Range(1, 4).Select(DunningActions.OfLevel));
        _ = Assert.Throws<ArgumentNullException>(() => record.Escalate(1, Now, null!));
        _ = Assert.Throws<ArgumentNullException>(() => record.RecordFailure(1, null, null, Now, null!));
    }

    [Fact]
    public void AnIndexationAdjustment_RoundsItsFigures()
    {
        var day = new DateOnly(2027, 1, 1);
        var adjustment = new IndexationAdjustment(Guid.NewGuid(), InflationIndexTypes.IstatFoi, day, day.AddMonths(10), day.AddYears(1), "{}");

        adjustment.Record(new IndexationFigures(100.00005m, 103m, 3m, 2.25m, 100m, 102.255m), 100m, 102.255m);
        adjustment.AssignTenant(Guid.Empty);
        adjustment.AssignCompany(Guid.Empty);

        Assert.Equal((100.0001m, 2.25m, 102.26m, 102.26m), (adjustment.BaseIndex, adjustment.AppliedPercent, adjustment.NewRecurringAmount, adjustment.NewMrr));
        _ = Assert.Throws<ArgumentNullException>(() => adjustment.Record(null!, 1m, 1m));
    }

    [Fact]
    public void TheIndexationPercentages_NeverDecrease_AndRespectTheCap()
    {
        Assert.Equal((3m, 2.25m, false), IndexationFigures.Percentages(100m, 103m, 75m, null));
        Assert.Equal((3m, 2m, true), IndexationFigures.Percentages(100m, 103m, 100m, 2m));
        Assert.Equal(0m, IndexationFigures.Percentages(100m, 90m, 100m, null).Applied);
    }

    [Fact]
    public void TheCalendar_CountsDays_AndTheShareOfAFullPeriod()
    {
        var anchor = new DateOnly(2027, 1, 31);

        Assert.Equal(0, BillingCalendar.Days(new DateOnly(2027, 2, 2), new DateOnly(2027, 2, 1)));
        Assert.Equal(28, BillingCalendar.Days(new DateOnly(2027, 2, 1), new DateOnly(2027, 2, 28)));
        Assert.Equal(31, BillingCalendar.FullPeriodDays(anchor, new DateOnly(2027, 1, 31), BillingIntervals.Monthly, 1, BillingAlignments.Anniversary));
        Assert.Equal(90, BillingCalendar.FullPeriodDays(anchor, new DateOnly(2027, 2, 10), BillingIntervals.Quarterly, 1, BillingAlignments.Calendar));
        Assert.Equal(0.3444444444m, BillingCalendar.Fraction(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 31), BillingIntervals.Quarterly, 1, BillingAlignments.Calendar));
        Assert.Equal(1m, BillingCalendar.Fraction(new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 1), new DateOnly(2027, 5, 31), BillingIntervals.Monthly, 1, BillingAlignments.Anniversary));
        Assert.Equal(0m, SubscriptionMoney.Divide(1m, 0m));
        Assert.Equal(0.3333333333m, SubscriptionMoney.Divide(1m, 3m));
    }

    [Fact]
    public void ThePricingCalculator_CanSimulateAQuantityAndAFactor()
    {
        var plan = new SubscriptionPlan("P", "P", new SubscriptionPlanTerms { PricingModel = PricingModels.PerUnit, BasePrice = 10m });
        var item = new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.Plan, "P", 1m, 10m);
        var addon = new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.Addon, "A", 2m, 5m);

        Assert.Equal(10m, PricingCalculator.ItemAmount(item, plan, []));
        Assert.Equal(30m, PricingCalculator.ItemAmount(item, plan, [], quantity: 3m));
        Assert.Equal(10.3m, PricingCalculator.ItemAmount(item, plan, [], priceFactor: 1.03m));
        Assert.Equal(15m, PricingCalculator.ItemAmount(addon, plan, [], quantity: 3m));
        Assert.Equal(10m, PricingCalculator.ItemAmount(item, plan, [], priceFactor: 0m));
    }

    private static Subscription NewSubscription()
    {
        var plan = new SubscriptionPlan("P", "P", new SubscriptionPlanTerms());
        var start = new DateOnly(2027, 1, 1);
        return new Subscription("SUB-1", Guid.NewGuid(), plan, SubscriptionStatuses.Active, new SubscriptionOpening { StartDate = start, CurrentPeriodStart = start, CurrentPeriodEnd = start.AddMonths(1).AddDays(-1) });
    }
}
