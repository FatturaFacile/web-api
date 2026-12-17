// <copyright file="CmmsPlanRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Domain.Cmms;

namespace FatturaFacile.UnitTests.Application.Cmms;

/// <summary>The schedule and stock rules of the CMMS plans and spare parts.</summary>
public sealed class CmmsPlanRulesTests
{
    private static readonly DateOnly Today = new(2028, 3, 15);

    /// <summary>Calendar cycles keep the end of month.</summary>
    /// <param name="unit">The unit.</param>
    /// <param name="expected">The next date.</param>
    /// <param name="days">The approximate days.</param>
    [Theory]
    [InlineData("days", "2028-02-01", 1)]
    [InlineData("weeks", "2028-02-07", 7)]
    [InlineData("months", "2028-02-29", 30)]
    [InlineData("years", "2029-01-31", 365)]
    public void NextDate_FollowsTheUnit(string unit, string expected, int days)
    {
        Assert.Equal(DateOnly.Parse(expected, System.Globalization.CultureInfo.InvariantCulture), CmmsPlanVocabulary.NextDate(new DateOnly(2028, 1, 31), 1, unit));
        Assert.Equal(days, CmmsPlanVocabulary.IntervalDays(1, unit));
    }

    /// <summary>Triggers and priorities map to the shared records.</summary>
    /// <param name="trigger">The CMMS trigger.</param>
    /// <param name="stored">The shared trigger.</param>
    [Theory]
    [InlineData("time", "time")]
    [InlineData("usage", "meter")]
    [InlineData("hybrid", "time_or_meter")]
    public void Triggers_RoundTrip(string trigger, string stored)
    {
        Assert.Equal(stored, CmmsPlanVocabulary.ToPlanTrigger(trigger));
        Assert.Equal(trigger, CmmsPlanVocabulary.ToTrigger(stored));
        Assert.Equal("medium", CmmsPlanVocabulary.ToOrderPriority("normal"));
        Assert.Equal("critical", CmmsPlanVocabulary.ToOrderPriority("emergency"));
        Assert.Equal("low", CmmsPlanVocabulary.ToOrderPriority("low"));
    }

    /// <summary>A plan is due with the advance notice and overdue after the tolerance.</summary>
    [Fact]
    public void DueState_ConsidersNoticeToleranceAndMeter()
    {
        var notice = CmmsDueState.Of("time", Today.AddDays(5), null, 0m, Today, 5, 0);
        var late = CmmsDueState.Of("time", Today.AddDays(-3), null, 0m, Today, 0, 2);
        var usage = CmmsDueState.Of("usage", Today, 100m, 100m, Today, 0, 0);
        var hybrid = CmmsDueState.Of("hybrid", Today.AddDays(30), 100m, 10m, Today, 0, 0);

        Assert.True(notice is { Due: true, Overdue: false });
        Assert.True(late.Overdue);
        Assert.True(usage is { ByTime: false, ByUsage: true, Overdue: true });
        Assert.False(hybrid.Due);
    }

    /// <summary>Stock is classified against the thresholds.</summary>
    /// <param name="onHand">The stock.</param>
    /// <param name="expected">The state.</param>
    [Theory]
    [InlineData(0, "critical")]
    [InlineData(2, "critical")]
    [InlineData(5, "low")]
    [InlineData(7, "low")]
    [InlineData(9, "ok")]
    public void StockHealth_FollowsTheThresholds(int onHand, string expected) =>
        Assert.Equal(expected, CmmsPlanVocabulary.StockHealth(onHand, reorderPoint: 5m, minStock: 8m, safetyStock: 2m));
}
