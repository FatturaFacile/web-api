// <copyright file="ShelfLifeCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.ShelfLife;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ShelfLifeCalculatorTests
{
    private static readonly DateOnly Today = new(2026, 6, 15);

    [Theory]
    [InlineData(-1, "black")]
    [InlineData(0, "red")]
    [InlineData(29, "red")]
    [InlineData(30, "yellow")]
    [InlineData(90, "yellow")]
    [InlineData(91, "green")]
    public void TrafficLight_ClassifiesTheRemainingDays(int days, string expected) =>
        Assert.Equal(expected, ShelfLifeTrafficLight.FromRemainingDays(days));

    [Fact]
    public void GoverningDate_FollowsTheExpiryBasis_AndFallsBackToTheOtherDate()
    {
        var expiry = new DateOnly(2026, 8, 1);
        var bestBefore = new DateOnly(2026, 7, 1);

        Assert.Equal(expiry, ShelfLifeCalculator.GoverningDate(expiry, bestBefore, "expiration_date"));
        Assert.Equal(expiry, ShelfLifeCalculator.GoverningDate(expiry, bestBefore, expiryBasis: null));
        Assert.Equal(bestBefore, ShelfLifeCalculator.GoverningDate(expiry, bestBefore, ShelfLifeCalculator.BestBeforeBasis));
        Assert.Equal(expiry, ShelfLifeCalculator.GoverningDate(expiry, bestBeforeDate: null, ShelfLifeCalculator.BestBeforeBasis));
        Assert.Equal(bestBefore, ShelfLifeCalculator.GoverningDate(expirationDate: null, bestBefore, "expiration_date"));
        Assert.Null(ShelfLifeCalculator.GoverningDate(expirationDate: null, bestBeforeDate: null, ShelfLifeCalculator.BestBeforeBasis));
    }

    [Fact]
    public void Assess_WithoutAGoverningDate_HasNothingToSay()
    {
        var assessment = ShelfLifeCalculator.Assess(governingDate: null, productionDate: null, fallbackTotalDays: 10, Today);

        Assert.Equal(new ShelfLifeAssessment(GoverningDate: null, RemainingDays: null, TotalDays: null, ResidualPercent: null, TrafficLight: null), assessment);
    }

    [Fact]
    public void Assess_MeasuresTheShareLeftFromTheProductionDate()
    {
        var assessment = ShelfLifeCalculator.Assess(new DateOnly(2026, 7, 15), new DateOnly(2026, 5, 16), fallbackTotalDays: 999, Today);

        Assert.Equal((30, 60, 50m, "yellow"), (assessment.RemainingDays, assessment.TotalDays, assessment.ResidualPercent, assessment.TrafficLight));
        Assert.Equal(new DateOnly(2026, 7, 15), assessment.GoverningDate);
    }

    [Fact]
    public void Assess_UsesTheShelfLifeOfTheItem_WhenTheProductionDateGivesNoTotal()
    {
        var withoutProduction = ShelfLifeCalculator.Assess(new DateOnly(2026, 6, 25), productionDate: null, fallbackTotalDays: 100, Today);
        var afterGoverning = ShelfLifeCalculator.Assess(new DateOnly(2026, 6, 25), new DateOnly(2026, 7, 1), fallbackTotalDays: 50, Today);

        Assert.Equal((10, 100, 10m, "red"), (withoutProduction.RemainingDays, withoutProduction.TotalDays, withoutProduction.ResidualPercent, withoutProduction.TrafficLight));
        Assert.Equal((50, 20m), (afterGoverning.TotalDays, afterGoverning.ResidualPercent));
    }

    [Fact]
    public void Assess_LeavesTheShareUnknown_WithoutAnyTotal_AndMarksExpiredLotsBlack()
    {
        var unknown = ShelfLifeCalculator.Assess(new DateOnly(2026, 6, 10), productionDate: null, fallbackTotalDays: null, Today);
        var zeroTotal = ShelfLifeCalculator.Assess(new DateOnly(2026, 6, 10), productionDate: null, fallbackTotalDays: 0, Today);

        Assert.Equal((-5, "black"), (unknown.RemainingDays, unknown.TrafficLight));
        Assert.Null(unknown.TotalDays);
        Assert.Null(unknown.ResidualPercent);
        Assert.Null(zeroTotal.TotalDays);
    }
}
