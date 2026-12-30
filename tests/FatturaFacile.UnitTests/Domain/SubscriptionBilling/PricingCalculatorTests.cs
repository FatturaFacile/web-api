// <copyright file="PricingCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.UnitTests.Domain.SubscriptionBilling;

public sealed class PricingCalculatorTests
{
    [Theory]
    [InlineData("flat_fee", 7, 10.00)]
    [InlineData("metered", 7, 10.00)]
    [InlineData("hybrid", 7, 10.00)]
    [InlineData("per_unit", 7, 70.00)]
    [InlineData("per_seat", 7, 70.00)]
    [InlineData("per_unit", -3, 0.00)]
    public void RecurringAmount_FollowsThePricingModel(string model, double quantity, double expected)
    {
        var plan = Plan(model);

        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), PricingCalculator.RecurringAmount(plan, [], Math.Round((decimal)quantity, 8, MidpointRounding.ToEven)));
    }

    [Theory]
    [InlineData(0, 0.00)]
    [InlineData(5, 15.00)]
    [InlineData(10, 25.00)]
    [InlineData(15, 33.00)]
    [InlineData(30, 43.00)]
    public void RecurringAmount_Tiered_ChargesEachUnitAtItsTier_AndAddsTheFlatFeesReached(double quantity, double expected)
    {
        var plan = Plan("tiered");

        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), PricingCalculator.RecurringAmount(plan, Ladder(plan.Id), Math.Round((decimal)quantity, 8, MidpointRounding.ToEven)));
    }

    [Theory]
    [InlineData(0, 0.00)]
    [InlineData(5, 15.00)]
    [InlineData(15, 18.00)]
    [InlineData(30, 15.00)]
    public void RecurringAmount_Volume_ChargesEveryUnitAtTheTierOfTheWholeQuantity(double quantity, double expected)
    {
        var plan = Plan("volume");

        Assert.Equal(Math.Round((decimal)expected, 8, MidpointRounding.ToEven), PricingCalculator.RecurringAmount(plan, Ladder(plan.Id), Math.Round((decimal)quantity, 8, MidpointRounding.ToEven)));
    }

    [Fact]
    public void RecurringAmount_Volume_IsZeroWhenNoTierHoldsTheQuantity()
    {
        var plan = Plan("volume");
        PricingTier[] closed = [new(plan.Id, 1, 0m, 10m, 2m, 0m)];

        Assert.Equal(0m, PricingCalculator.RecurringAmount(plan, closed, 50m));
    }

    [Fact]
    public void ItemAmount_UsesThePlanPriceForThePlanLine_AndTheLineForTheOthers()
    {
        var plan = Plan("per_unit");
        var planLine = new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.Plan, "Plan", 3m, 10m);
        var addon = new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.Addon, "Add-on", 2m, 4.555m);
        addon.Adjust(10m, null, null);

        Assert.Equal(30m, PricingCalculator.ItemAmount(planLine, plan, []));
        Assert.Equal(8.20m, PricingCalculator.ItemAmount(addon, plan, []));
    }

    [Fact]
    public void ItemAmount_IsZeroForAUsageMeter()
    {
        var meter = new SubscriptionItem(Guid.NewGuid(), SubscriptionItemTypes.UsageMeter, "API calls", 100m, 1m);

        Assert.Equal(0m, PricingCalculator.ItemAmount(meter, Plan("flat_fee"), []));
    }

    [Theory]
    [InlineData("monthly", 1, "120", "120.00")]
    [InlineData("quarterly", 1, "120", "40.00")]
    [InlineData("annual", 1, "100", "8.33")]
    [InlineData("monthly", 2, "100", "50.00")]
    public void Monthly_DividesThePeriodAmountByItsMonths(string interval, int count, string amount, string expected) =>
        Assert.Equal(
            decimal.Parse(expected, CultureInfo.InvariantCulture),
            PricingCalculator.Monthly(decimal.Parse(amount, CultureInfo.InvariantCulture), interval, count));

    [Fact]
    public void TierLadderError_AcceptsAnEmptyLadder_AndAValidOne()
    {
        Assert.Null(PricingCalculator.TierLadderError([]));
        Assert.Null(PricingCalculator.TierLadderError([(10m, null), (0m, 10m)]));
    }

    [Theory]
    [InlineData(1, "The pricing tiers must start at 0")]
    [InlineData(2, "The pricing tiers must start at 0")]
    [InlineData(3, "Only the last pricing tier may be open-ended.")]
    [InlineData(4, "Each pricing tier must end above its start.")]
    public void TierLadderError_NamesTheFirstProblem(int scenario, string expected)
    {
        IReadOnlyList<(decimal From, decimal? To)> ladder = scenario switch
        {
            1 => [(5m, null)],
            2 => [(0m, 10m), (15m, null)],
            3 => [(0m, null), (10m, null)],
            _ => [(0m, 0m)],
        };

        Assert.StartsWith(expected, PricingCalculator.TierLadderError(ladder), StringComparison.Ordinal);
    }

    private static SubscriptionPlan Plan(string model, decimal basePrice = 10m, string interval = BillingIntervals.Monthly, int count = 1) =>
        new("P", "Plan", new SubscriptionPlanTerms { PricingModel = model, BasePrice = basePrice, BillingInterval = interval, IntervalCount = count });

    private static PricingTier[] Ladder(Guid planId) =>
    [
        new(planId, 1, 0m, 10m, 2m, 5m),
        new(planId, 2, 10m, 20m, 1m, 3m),
        new(planId, 3, 20m, null, 0.5m, 0m),
    ];
}
