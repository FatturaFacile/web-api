// <copyright file="SubscriptionBillingApplicationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SubscriptionBilling.Dunning;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.UnitTests.Application.SubscriptionBilling;

public sealed class SubscriptionBillingApplicationTests
{
    [Fact]
    public void TheErrors_CarryTheirCodesAndParameters()
    {
        var plan = SubscriptionBillingErrors.PlanNotFound();
        var subscription = SubscriptionBillingErrors.SubscriptionNotFound();
        var transition = SubscriptionBillingErrors.InvalidTransition("active", "activate");

        Assert.IsType<EntityNotFoundException>(plan);
        Assert.IsType<EntityNotFoundException>(subscription);
        Assert.IsType<FieldRuleViolationException>(transition);
        Assert.Equal(SubscriptionBillingErrors.InvalidTransitionCode, transition.Code);
        Assert.Contains("cannot activate", transition.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void TheBuiltinDunningPolicy_HasNoIdentifier_AndIsNotTheSavedDefault()
    {
        var builtin = DunningPolicyPresenter.Builtin();
        var saved = DunningPolicyPresenter.Present(new DunningPolicy());

        Assert.Equal((null, false, 3, 10, 25, 45), (builtin.Id, builtin.IsDefault, builtin.SoftReminderDays, builtin.FormalNoticeDays, builtin.SuspensionDays, builtin.TerminationDays));
        Assert.True(saved.IsDefault);
        Assert.NotNull(saved.Id);
    }

    [Fact]
    public void AnIndexValue_IsShownWithItsMonthAsYearAndMonth()
    {
        var index = new InflationIndex(InflationIndexTypes.IstatFoi, new DateOnly(2027, 3, 9), 120.5m);

        var dto = InflationIndexDto.From(index);

        Assert.Equal(("2027-03", 120.5m, "istat_foi"), (dto.ReferenceMonth, dto.IndexValue, dto.IndexType));
    }

    [Fact]
    public void ThePlanPresenter_ShowsAPlanWithoutTiersAndFeatures()
    {
        var plan = new SubscriptionPlan("A", "Plan A", new SubscriptionPlanTerms { BasePrice = 5m });

        var dto = PlanReader.Present(plan);

        Assert.Equal(("A", 5m), (dto.PlanCode, dto.BasePrice));
        Assert.Empty(dto.Tiers);
        Assert.Empty(dto.Features);
    }

    [Fact]
    public void TheMrr_IsTheMonthlyShareOfTheLinesOfAPeriod_AndZeroWhileInTrial()
    {
        var plan = new SubscriptionPlan("Q", "Quarterly", new SubscriptionPlanTerms { BasePrice = 90m, BillingInterval = BillingIntervals.Quarterly });
        var subscription = new Subscription("S-1", Guid.NewGuid(), plan, SubscriptionStatuses.Active, new SubscriptionOpening());
        var planLine = new SubscriptionItem(subscription.Id, SubscriptionItemTypes.Plan, "Quarterly", 1m, 90m);
        var addon = new SubscriptionItem(subscription.Id, SubscriptionItemTypes.Addon, "Backup", 1m, 30m);
        SubscriptionItem[] lines = [planLine, addon];

        Assert.Equal(40m, SubscriptionBook.CurrentMrr(lines, plan, []));
        Assert.Equal((0m, 40m), SubscriptionBook.RefreshMrr(subscription, lines, plan, [], counted: true));
        Assert.Equal((40m, 0m), SubscriptionBook.RefreshMrr(subscription, lines, plan, [], counted: false));
        Assert.Equal(0m, subscription.Arr);
    }
}
