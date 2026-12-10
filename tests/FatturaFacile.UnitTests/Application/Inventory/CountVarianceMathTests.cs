// <copyright file="CountVarianceMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.CountPlans;
using FatturaFacile.Application.Inventory.Counts;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class CountVarianceMathTests
{
    [Fact]
    public void Percentage_IsTheGapOverTheSystemQuantity()
    {
        Assert.Equal(20m, CountVarianceMath.Percentage(10m, 8m));
        Assert.Equal(50m, CountVarianceMath.Percentage(-4m, -6m));
        Assert.Equal(33.33m, CountVarianceMath.Percentage(3m, 4m));
    }

    [Fact]
    public void Percentage_OfNothingExpected_IsZeroOrUndefined()
    {
        Assert.Equal(0m, CountVarianceMath.Percentage(0m, 0m));
        Assert.Null(CountVarianceMath.Percentage(0m, 5m));
    }

    [Fact]
    public void RecountDue_FollowsTheThresholdsAndTheRoundsLeft()
    {
        Assert.False(CountVarianceMath.RecountDue(Policy(), 100m, 50m, nothingExpected: false, recountsDone: 0));
        Assert.True(CountVarianceMath.RecountDue(Policy(recountPercent: 10m), 1m, 20m, nothingExpected: false, recountsDone: 0));
        Assert.False(CountVarianceMath.RecountDue(Policy(recountPercent: 10m), 1m, 5m, nothingExpected: false, recountsDone: 0));
        Assert.True(CountVarianceMath.RecountDue(Policy(recountValue: 50m), -60m, 1m, nothingExpected: false, recountsDone: 1));
        Assert.False(CountVarianceMath.RecountDue(Policy(recountValue: 50m), -60m, 1m, nothingExpected: false, recountsDone: 2));
        Assert.True(CountVarianceMath.RecountDue(Policy(recountPercent: 10m), 0m, null, nothingExpected: true, recountsDone: 0));
        Assert.Throws<ArgumentNullException>(() => CountVarianceMath.RecountDue(null!, 0m, null, nothingExpected: false, recountsDone: 0));
    }

    [Fact]
    public void ApprovalLevel_IsZeroWithoutDifferencesOrThresholds()
    {
        Assert.Equal(0, CountVarianceMath.ApprovalLevel(Levels(1m, 10m, 5m, 100m), []));
        Assert.Equal(0, CountVarianceMath.ApprovalLevel(Levels(null, null, null, null), [(1000m, 90m)]));
        Assert.Throws<ArgumentNullException>(() => CountVarianceMath.ApprovalLevel(null!, []));
        Assert.Throws<ArgumentNullException>(() => CountVarianceMath.ApprovalLevel(Levels(null, null, null, null), null!));
    }

    [Fact]
    public void ApprovalLevel_UsesTheGrossValueAndTheWorstPercentage()
    {
        var policy = Levels(level1Percent: 5m, level1Value: 100m, level2Percent: 20m, level2Value: 1000m);

        Assert.Equal(0, CountVarianceMath.ApprovalLevel(policy, [(10m, 1m), (-20m, 2m)]));
        Assert.Equal(1, CountVarianceMath.ApprovalLevel(policy, [(10m, 6m)]));
        Assert.Equal(1, CountVarianceMath.ApprovalLevel(policy, [(60m, 1m), (-60m, 1m)]));
        Assert.Equal(2, CountVarianceMath.ApprovalLevel(policy, [(10m, 25m)]));
        Assert.Equal(2, CountVarianceMath.ApprovalLevel(policy, [(600m, 1m), (-600m, 1m)]));
    }

    [Fact]
    public void ApprovalLevel_TreatsAnUndefinedPercentageAsExceeding()
    {
        var policy = Levels(level1Percent: 5m, level1Value: null, level2Percent: null, level2Value: null);

        Assert.Equal(1, CountVarianceMath.ApprovalLevel(policy, [(1m, null)]));
    }

    [Theory]
    [InlineData(30, "monthly")]
    [InlineData(90, "quarterly")]
    [InlineData(180, "semi_annual")]
    [InlineData(365, "annual")]
    [InlineData(7, "custom")]
    public void CadenceOf_NamesTheConventionalIntervals(int days, string expected) =>
        Assert.Equal(expected, CycleCountPlanDto.CadenceOf(days));

    private static InventoryCountPolicy Policy(decimal? recountPercent = null, decimal? recountValue = null, int rounds = 2)
    {
        var policy = new InventoryCountPolicy();
        policy.SetRecount(blindByDefault: true, revealFirstCountOnRecount: false, recountPercent, recountValue, rounds);
        return policy;
    }

    private static InventoryCountPolicy Levels(decimal? level1Percent, decimal? level1Value, decimal? level2Percent, decimal? level2Value)
    {
        var policy = new InventoryCountPolicy();
        policy.SetApproval(InventoryCountPolicy.ModeMultiLevel, autoApproveWithinTolerance: true, level1Percent, level1Value, level2Percent, level2Value, segregationOfDuties: true);
        return policy;
    }
}
