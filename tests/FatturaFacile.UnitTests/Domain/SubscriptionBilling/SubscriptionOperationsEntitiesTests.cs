// <copyright file="SubscriptionOperationsEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.UnitTests.Domain.SubscriptionBilling;

public sealed class SubscriptionOperationsEntitiesTests
{
    private static readonly DateTime Now = new(2027, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void AUsageEvent_IsProcessedOnce_WhenAnAggregationCountsIt()
    {
        var usage = new UsageEvent(Guid.NewGuid(), Guid.NewGuid(), "api_calls", "evt-1", 12.5m, Now, "{}");

        usage.MarkProcessed(Now.AddDays(1));

        Assert.Equal(("api_calls", "evt-1", 12.5m, true, Now.AddDays(1)), (usage.MetricCode, usage.IdempotencyKey, usage.Quantity, usage.IsProcessed, usage.ProcessedAt!.Value));
    }

    [Fact]
    public void AnAggregation_IsRated_ThenBilled_AndRatedAgainWhenUsageChanges()
    {
        var schedule = Guid.NewGuid();
        var aggregation = new UsageAggregation(Guid.NewGuid(), new DateOnly(2027, 2, 1), new DateOnly(2027, 2, 28));

        aggregation.Rate(150m, 100m, 50m, 0.5m, 25m);
        aggregation.MarkBilled(Now, schedule);

        Assert.Equal((150m, 100m, 50m, 0.5m, 25m, true, schedule), (aggregation.TotalConsumed, aggregation.IncludedAllowance, aggregation.BillableOverage, aggregation.UnitPrice, aggregation.BillableAmount, aggregation.IsBilled, aggregation.InvoiceScheduleId!.Value));
        aggregation.Rate(10m, 100m, 0m, 0.5m, 0m);
        Assert.False(aggregation.IsBilled);
    }

    [Theory]
    [InlineData(0, 3, 0, SubscriptionBillingRun.Completed)]
    [InlineData(2, 3, 1, SubscriptionBillingRun.CompletedWithErrors)]
    [InlineData(0, 0, 2, SubscriptionBillingRun.Failed)]
    public void ABillingRun_Completes_WithTheStatusOfItsOutcome(int evaluatedMore, int invoiced, int failed, string expected)
    {
        var run = new SubscriptionBillingRun("RUN-1", new DateOnly(2027, 3, 1), new DateOnly(2027, 3, 8), new DateOnly(2027, 3, 1), Guid.NewGuid());
        Assert.Equal(SubscriptionBillingRun.Processing, run.Status);

        run.Complete(evaluatedMore + invoiced + failed, invoiced, failed, 100.25m, failed > 0 ? "[]" : null);

        Assert.Equal((expected, failed, 100.25m), (run.Status, run.FailedInvoicesCount, run.TotalInvoicedAmount));
    }

    [Fact]
    public void ARevenueContract_AccumulatesItsTransactionPrice_AndItsObligationsRecognizeRevenue()
    {
        var contract = new RevenueContract("REV-1", Guid.NewGuid(), "EUR", new DateOnly(2027, 1, 1), null);
        contract.AddTransactionPrice(100m, new DateOnly(2027, 12, 31));
        contract.AddTransactionPrice(-30m, null);
        var terms = new ObligationTerms("Plan", 70m, PerformanceObligation.OverTime, new DateOnly(2027, 1, 1), new DateOnly(2027, 1, 31), Guid.NewGuid(), Guid.NewGuid(), null, "invoice", Guid.NewGuid());
        var obligation = new PerformanceObligation(contract.Id, "POB-1", terms);

        obligation.Recognize(40m);
        var inProgress = obligation.Status;
        obligation.Recognize(30m);
        var slice = new RevenueSchedule(obligation.Id, new DateOnly(2027, 1, 1), 70m);
        var journal = Guid.NewGuid();
        slice.Recognize(Now, journal);

        Assert.Equal((70m, null), (contract.TotalTransactionPrice, contract.TerminationDate));
        Assert.Equal(PerformanceObligation.InProgress, inProgress);
        Assert.Equal((PerformanceObligation.Satisfied, 70m, 0m), (obligation.Status, obligation.RecognizedRevenueToDate, obligation.DeferredRevenueBalance));
        Assert.Equal((true, 70m, journal), (slice.IsRecognized, slice.RecognizedAmount, slice.JournalEntryId!.Value));
    }

    [Fact]
    public void ADunningRecord_AnnouncesARetry_AndIsResolved()
    {
        var record = new DunningRecord(Guid.NewGuid(), Guid.NewGuid(), null);
        record.RecordFailure(1, Now.AddDays(3), "declined", Now, "[]");

        record.SetDaysOverdue(12);
        record.AnnounceRetry(Now.AddDays(3), "[1]");
        var announced = record.NextRetryAt;
        record.Resolve(Now.AddDays(4), "[2]");

        Assert.Null(announced);
        Assert.Equal((12, DunningRecordStatuses.Resolved, Now.AddDays(4)), (record.DaysOverdue, record.Status, record.ResolvedAt!.Value));
        _ = Assert.Throws<ArgumentNullException>(() => record.AnnounceRetry(Now, null!));
        _ = Assert.Throws<ArgumentNullException>(() => record.Resolve(Now, null!));
    }

    [Fact]
    public void APortalLink_IsValidUntilItExpires_IsUsedOrIsRevoked()
    {
        var link = new PortalAccessToken(Guid.NewGuid(), "hash", PortalAccessToken.DashboardType, Now.AddDays(1), isSingleUse: true);

        Assert.True(link.IsValid(Now));
        Assert.True(link.OpensCustomerPortal);
        link.Touch(Now);
        link.MarkUsed(Now);
        Assert.False(link.IsValid(Now));
        var multi = new PortalAccessToken(Guid.NewGuid(), "hash2", "supplier_portal", Now.AddDays(1), isSingleUse: false);
        multi.LimitTo("supplier", Guid.NewGuid());
        Assert.False(multi.OpensCustomerPortal);
        multi.Revoke(Now);
        Assert.False(multi.IsValid(Now));
        Assert.False(new PortalAccessToken(Guid.NewGuid(), "hash3", PortalAccessToken.DashboardType, Now.AddDays(-1), isSingleUse: false).IsValid(Now));
    }

    [Fact]
    public void Usage_IsRated_WithTheAllowanceTheFeaturePriceAndTheTiers()
    {
        var plan = new SubscriptionPlan("P", "Plan", new SubscriptionPlanTerms { PricingModel = PricingModels.Metered, BasePrice = 0m, BillingInterval = BillingIntervals.Monthly, IntervalCount = 1 });
        var feature = new PlanFeature(plan.Id, "api_calls", "API calls", PlanFeatureMetricTypes.MeteredQuota, 100m, 0.5m);
        PricingTier[] ladder = [new(plan.Id, 1, 0m, 10m, 2m, 0m), new(plan.Id, 2, 10m, null, 1m, 0m)];

        var priced = PricingCalculator.RateUsage(plan, [], feature, 150m, 9m);
        var within = PricingCalculator.RateUsage(plan, [], feature, 80m, 9m);
        var tiered = PricingCalculator.RateUsage(plan, ladder, null, 15m, 9m);
        var tieredFree = PricingCalculator.RateUsage(plan, ladder, null, 0m, 9m);
        var fallback = PricingCalculator.RateUsage(plan, [], null, 4m, 3m);

        Assert.Equal((100m, 50m, 0.5m, 25m), priced);
        Assert.Equal((100m, 0m, 0.5m, 0m), within);
        Assert.Equal((0m, 15m, 1.6667m, 25m), tiered);
        Assert.Equal((0m, 0m, 0m, 0m), tieredFree);
        Assert.Equal((0m, 4m, 3m, 12m), fallback);
        _ = Assert.Throws<ArgumentNullException>(() => PricingCalculator.RateUsage(null!, [], null, 1m, 1m));
        _ = Assert.Throws<ArgumentNullException>(() => PricingCalculator.RateUsage(plan, null!, null, 1m, 1m));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 0)]
    [InlineData(3, 1)]
    [InlineData(10, 2)]
    [InlineData(25, 3)]
    [InlineData(45, 4)]
    [InlineData(90, 4)]
    public void TheDunningLevel_FollowsTheDaysOverdueOfThePolicy(int days, int expected)
    {
        Assert.Equal(expected, DunningRunner.TargetLevel(days, new DunningPolicy()));
        _ = Assert.Throws<ArgumentNullException>(() => DunningRunner.TargetLevel(1, null!));
    }
}
