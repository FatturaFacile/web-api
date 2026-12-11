// <copyright file="SubscriptionBillingEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.UnitTests.Domain.SubscriptionBilling;

public sealed class SubscriptionBillingEntitiesTests
{
    [Fact]
    public void APlan_RoundsItsAmounts_StoresPerSeatAsPerUnit_AndUppercasesTheCurrency()
    {
        var plan = Plan();

        Assert.Equal((20.0000m, 5.01m, 8.12m, "CHF", "per_unit", true), (plan.BasePrice, plan.SetupFee, plan.TaxRate, plan.Currency, plan.PricingModel, plan.IsActive));
        Assert.Equal((1, 1, BillingAlignments.Anniversary), (plan.IntervalCount, plan.MinCommitmentCycles, plan.BillingAlignment));
    }

    [Fact]
    public void APlan_RefusesUnknownVocabulary()
    {
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new SubscriptionPlan("A", "A", new SubscriptionPlanTerms { BillingInterval = "weekly" }));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new SubscriptionPlan("A", "A", new SubscriptionPlanTerms { BillingAlignment = "moon" }));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new SubscriptionPlan("A", "A", new SubscriptionPlanTerms { PricingModel = "barter" }));
        _ = Assert.Throws<ArgumentNullException>(() => new SubscriptionPlan("A", "A", null!));
        _ = Assert.ThrowsAny<ArgumentException>(() => new SubscriptionPlan(" ", "A", new SubscriptionPlanTerms()));
    }

    [Fact]
    public void APlan_ChangesOnlyWhatCanChange()
    {
        var plan = Plan();
        var account = Guid.NewGuid();
        var company = Guid.NewGuid();

        plan.Rename("Pro");
        plan.Describe("Everything");
        plan.SetActive(active: false);
        plan.SetTaxRate(null);
        plan.SetTrialPeriodDays(14);
        plan.SetRenewalPriceIncrease(3.123456m);
        plan.SetRevenueAccount(account);
        plan.SetDeferredRevenueAccount(account);
        plan.AssignCompany(company);
        plan.AssignTenant(company);

        Assert.Equal(("Pro", "Everything", false, null, 14, 3.1235m, account, account, company, company), (plan.Name, plan.Description, plan.IsActive, plan.TaxRate, plan.TrialPeriodDays, plan.RenewalPriceIncreasePercent, plan.RevenueAccountId, plan.DeferredRevenueAccountId, plan.CompanyId, plan.TenantId));
        plan.SetTaxRate(7.7m);
        Assert.Equal(7.7m, plan.TaxRate);
    }

    [Fact]
    public void ATierAndAFeature_KeepTheirRoundedValues_AndTheTenant()
    {
        var plan = Guid.NewGuid();
        var tenant = Guid.NewGuid();
        var tier = new PricingTier(plan, 2, 10.00005m, null, 1.5m, 2.005m);
        var feature = new PlanFeature(plan, "seats", "Seats", PlanFeatureMetricTypes.MeteredQuota, 5m, 0.25m);
        tier.AssignTenant(tenant);
        feature.AssignTenant(tenant);

        Assert.Equal((2, 10.0001m, null, 1.5m, 2.01m, tenant), (tier.TierNumber, tier.FromQuantity, tier.ToQuantity, tier.UnitPrice, tier.FlatFee, tier.TenantId));
        Assert.Equal(("seats", "Seats", 5m, 0.25m, true, tenant), (feature.FeatureCode, feature.Name, feature.IncludedQuantity, feature.OverageUnitPrice, feature.IsActive, feature.TenantId));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new PlanFeature(plan, "x", "X", "bogus", 0m, 0m));
        Assert.Equal(5m, new PricingTier(plan, 1, 0m, 5m, 1m, 0m).ToQuantity);
    }

    [Fact]
    public void ADunningPolicy_StartsWithTheDefaultDays_AndSavesTheNewOnes()
    {
        var policy = new DunningPolicy();

        Assert.Equal((3, 10, 25, 45, 3, 3, true), (policy.SoftReminderDays, policy.FormalNoticeDays, policy.SuspensionDays, policy.TerminationDays, policy.MaxCollectionRetries, policy.RetryIntervalDays, policy.IsDefault));

        policy.Save("Strict", 1, 5, 10, 20, maxCollectionRetries: null, retryIntervalDays: 7);
        policy.AssignCompany(Guid.NewGuid());
        policy.AssignTenant(Guid.NewGuid());
        Assert.Equal(("Strict", 1, 5, 10, 20, 3, 7), (policy.PolicyName, policy.SoftReminderDays, policy.FormalNoticeDays, policy.SuspensionDays, policy.TerminationDays, policy.MaxCollectionRetries, policy.RetryIntervalDays));

        policy.Save("Strict", 1, 5, 10, 20, maxCollectionRetries: 0, retryIntervalDays: null);
        Assert.Equal((0, 7), (policy.MaxCollectionRetries, policy.RetryIntervalDays));
        _ = Assert.ThrowsAny<ArgumentException>(() => policy.Save(" ", 1, 2, 3, 4, null, null));
    }

    [Fact]
    public void AnInflationIndex_KeepsTheFirstDayOfTheMonth_AndReplacesItsValue()
    {
        var index = new InflationIndex(InflationIndexTypes.Lik, new DateOnly(2027, 3, 17), 104.123456m);
        index.AssignTenant(Guid.NewGuid());

        index.Record(105m, "2015=100", "BFS");

        Assert.Equal((new DateOnly(2027, 3, 1), 105m, "2015=100", "BFS"), (index.ReferenceMonth, index.IndexValue, index.BasePeriod, index.Source));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => index.Record(0m, null, null));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new InflationIndex("cpi", new DateOnly(2027, 3, 1), 1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new InflationIndex(InflationIndexTypes.Lik, new DateOnly(2027, 3, 1), -1m));
    }

    [Fact]
    public void ASubscription_TakesItsTermsFromTheOpening_AndTheNameOfThePlanWhenNoneIsGiven()
    {
        var plan = Plan();
        var opening = new SubscriptionOpening
        {
            StartDate = new DateOnly(2027, 1, 1),
            BillingAnchorDate = new DateOnly(2027, 1, 1),
            CurrentPeriodStart = new DateOnly(2027, 1, 1),
            CurrentPeriodEnd = new DateOnly(2027, 1, 31),
            AutoRenew = false,
            RenewalPriceIncreasePercent = 2.123456m,
            IndexationType = InflationIndexTypes.IstatFoi,
            IndexationRatioPercent = 80.555m,
            IndexationCapPercent = 5.12345m,
            Currency = "CHF",
        };

        var subscription = new Subscription("SUB-2027-0001", Guid.NewGuid(), plan, SubscriptionStatuses.Trialing, opening);
        subscription.AssignTenant(Guid.NewGuid());
        subscription.AssignCompany(Guid.NewGuid());

        Assert.Equal(("Pro monthly", "manual", false, 2.1235m, 80.56m, 5.123m, "CHF", plan.Id), (subscription.Name, subscription.RenewalType, subscription.AutoRenew, subscription.RenewalPriceIncreasePercent, subscription.IndexationRatioPercent, subscription.IndexationCapPercent, subscription.Currency, subscription.PlanId));
        Assert.False(subscription.IsCancelled);
    }

    [Fact]
    public void ASubscription_CountsItsRecurringRevenue_AndActivates()
    {
        var subscription = new Subscription("SUB-1", Guid.NewGuid(), Plan(), SubscriptionStatuses.Pending, new SubscriptionOpening { Name = "Custom" });

        subscription.SetRecurringRevenue(83.3333m);
        subscription.Activate(SubscriptionStatuses.Active);

        Assert.Equal(("Custom", 83.33m, 999.96m, "active", false), (subscription.Name, subscription.Mrr, subscription.Arr, subscription.Status, subscription.IsLocked));
        _ = Assert.Throws<ArgumentNullException>(() => new Subscription("SUB-1", Guid.NewGuid(), null!, "active", new SubscriptionOpening()));
        _ = Assert.Throws<ArgumentNullException>(() => new Subscription("SUB-1", Guid.NewGuid(), Plan(), "active", null!));
    }

    [Theory]
    [InlineData("cancelled", true)]
    [InlineData("expired", true)]
    [InlineData("active", false)]
    public void ASubscription_IsCancelledOnlyInAClosedStatus(string status, bool expected) =>
        Assert.Equal(expected, new Subscription("S", Guid.NewGuid(), Plan(), status, new SubscriptionOpening()).IsCancelled);

    [Fact]
    public void AnItem_RoundsItsValues_CutsTheDescription_AndAdjusts()
    {
        var item = new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.Charge, new string('d', 300), 1.23456m, 2.00005m);
        var plan = Guid.NewGuid();
        var metric = Guid.NewGuid();

        item.LinkPlan(plan);
        item.Adjust(10.005m, 8.1234m, metric);
        item.SetSubtotal(2.456m);
        item.AssignTenant(Guid.NewGuid());

        Assert.Equal((255, 1.2346m, 2.0001m, 10.01m, 8.12m, 2.46m, plan, metric, 1m), (item.Description.Length, item.Quantity, item.UnitPrice, item.DiscountPercentage, item.TaxRate, item.SubtotalRecurring, item.PlanId, item.MetricId, item.PriceFactor));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new SubscriptionItem(Guid.NewGuid(), "gift", "x", 1m, 1m));
        _ = Assert.Throws<ArgumentNullException>(() => new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.Plan, null!, 1m, 1m));
        item.Adjust(0m, null, null);
        Assert.Null(item.TaxRate);
    }

    [Fact]
    public void AVersion_ComputesTheDelta_AndAnnotatesWhoAndWhy()
    {
        var user = Guid.NewGuid();
        var version = new SubscriptionVersion(Guid.NewGuid(), 2, new DateOnly(2027, 5, 1), SubscriptionChangeTypes.Activation, 10m, 25.555m, "{}");

        version.Annotate(new string('r', 300), user);
        version.AssignTenant(Guid.NewGuid());

        Assert.Equal((2, 15.56m, 25.56m, 0m, 255, user), (version.VersionNumber, version.MrrDelta, version.MrrAfter, version.ProrationAmount, version.ChangeReason!.Length, version.ActorUserId));
        version.Annotate("short", null);
        Assert.Equal("short", version.ChangeReason);
    }

    [Fact]
    public void TheVocabularies_ListWhatTheyAccept()
    {
        Assert.Equal(4, BillingIntervals.All.Count);
        Assert.Equal(0, BillingIntervals.MonthsOf("weekly"));
        Assert.Equal(2, BillingAlignments.All.Count);
        Assert.Contains("per_seat", PricingModels.All);
        Assert.True(PricingModels.NeedsTiers("tiered"));
        Assert.True(PricingModels.NeedsTiers("volume"));
        Assert.False(PricingModels.NeedsTiers("flat_fee"));
        Assert.Equal("per_unit", PricingModels.Stored("per_seat"));
        Assert.Equal("tiered", PricingModels.Stored("tiered"));
        Assert.Equal(3, PlanFeatureMetricTypes.All.Count);
        Assert.Equal(5, SubscriptionItemTypes.Lines.Count);
        Assert.Equal(5, SubscriptionPaymentMethods.All.Count);
        Assert.Equal(2, InflationIndexTypes.All.Count);
        Assert.Equal(2, SubscriptionStatuses.Closed.Count);
        Assert.Equal(1.23m, SubscriptionMoney.Round2(1.225m));
        Assert.Equal(1.2346m, SubscriptionMoney.Round4(1.23455m));
        Assert.Equal(-1.23m, SubscriptionMoney.Round2(-1.225m));
    }

    private static SubscriptionPlan Plan() =>
        new("PRO-M", "Pro monthly", new SubscriptionPlanTerms { BasePrice = 19.99995m, SetupFee = 5.005m, TaxRate = 8.123m, Currency = "chf", PricingModel = "per_seat", RenewalPriceIncreasePercent = 2.5m });
}
